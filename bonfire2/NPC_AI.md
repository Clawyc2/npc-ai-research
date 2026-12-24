# Bonfire 2 — IA de NPCs (GOAP de acciones, barco, mazmorras)

> Evidencia: `bonfire2/decompiled/dump.cs` (líneas citadas) + desensamblado ARM32 de `libil2cpp.so` (RVA == vaddr). Reconstrucciones pseudo-C# verificadas instrucción a instrucción.
> ⚠️ **APK con MENU MOD (zigmods)**: estructura fiable; cifras de balance marcadas [MOD?] cuando son valores de vida/daño/coste susceptibles de parcheo. Las fórmulas ESTRUCTURALES (XP, armadura, ciclo 300s) son código, no datos, y el menú mod no reescribe código.

## TL;DR — el diseño en 9 líneas

1. **"GOAP" de cascada, no de planificación**: `GoapPlanner` está VACÍO (solo `.ctor`, dump.cs L303090). El plan real es **`JobDetails` con hasta 6 acciones ordenadas** (`primaryAction...senaryAction`) y el planificador es un bucle de prioridad en `WorkerManager::CheckActions`: prueba la 1ª, si su `CheckConditionAndUpdateCost` falla prueba la 2ª... hasta la 6ª. Coste = elegir el destino (flow field) más barato DENTRO de la acción.
2. **Un array de 35 acciones indexado por enum**: cada `AIAgent` tiene `GoapAction[] availableActions` **indexado por `GoapActions`** (35 valores); `CheckActionCondition(action, job)` = `availableActions[action].CheckConditionAndUpdateCost(job)`, `ExecuteAction()` = `availableActions[currentActionType].Do()`.
3. **Planificar ≠ ejecutar, en frames distintos**: `GameController::Update` hace round-robin de 3 frames (workers/animales/monstruos): frame A `CheckActions` (marcar `canExecuteAction`), luego `ExecuteActions` (llamar `Do()` a los marcados que no estén `isExecutingAction`).
4. **Movimiento = flow fields + Jobs**: los agentes siguen gradientes (`flowFieldNextStep`); el coste incluye la posición de todos los agentes; se recalcula en hilos (JobHandle).
5. **Hambre/energía son INTs con ticks de fase**: stomach −1 en Dusk; energía +2 si duermes, −1 en Dawn/Day/Dusk (3 cargas/día). Agotado (energy==0) → solo puede comer/dormir.
6. **Combate con RPG**: `efectivo = daño − armaduraBase − armaduraObjeto`; los **TowerGuard tienen 50% de esquiva** (`Random.Range(0,1) > 0.5 && IsJob(TowerGuard)`); XP = acciones completadas; nivel = str/agi/int del jugador.
7. **Barco = segundo juego**: mapa mundial 50×50 tiles con A*, islas de 4 tipos (trade/dungeon/quest/home), `TradeRoute` con contador de intercambios, tripulación (`Jobs.ShipCrew`).
8. **Mazmorra = tercer juego**: agente con DOS managers (`myManager` + `myDungeonManager`), acciones dungeon de 3 valores (`WaitForInput/MoveToTapPos/attack`) y control por tap con su propio flow field.
9. **El saving restaura la acción a mitad** (`WorkerData.isExecutingAction + currentActionType`): pausa/continúa exacta.

---

## 1. Los 35 GoapActions (dump.cs L303038)

```
GatherWood=0, Graze=1, AddResourceToBuilding=2, AddResourceForCrafting=3, DepositResourceInBuilding=4,
ConstructBuilding=5, SleepInHut=6, EatFood=7, PickResourceFromStorage=8, WorkInResourceProductionBuilding=9,
AddResourceForProductionBuilding=10, SleepByBonfire=11, GetRequiredItem=12, AttackFromTower=13, Pillage=14,
Rest=15, Retreat=16, WorkInWorkshop=17, WaitForShip=18, LootCorpse=19, GetItemFromWorkshop=20,
HideInTheWoods=21, Patrol=22, GuardInTower=23, ChaseAndAttack=24, Cheer=25, Flee=26, AttackBuilding=27,
WalkToBonfire=28, Steal=29, GetDroppedItem=30, GetDroppedResource=31, TrainInBuilding=32,
AddResourceToTrainingBuilding=33, TrainInAcademy=34
```
`GoapActionsDungeon {WaitForInput=0, MoveToTapPos=1, attack=2}` (L303080).

**La interfaz `GoapAction`** (dump.cs L299368-299381):
```csharp
interface GoapAction {
    GoapActions GetActionType();                          // slot 0
    bool CheckConditionAndUpdateCost(Jobs agentJob);       // slot 1  ← precondiciones + coste
    void Do();                                             // slot 2  ← ejecuta (corutina interna)
    void OnExit();                                         // slot 3
}
```
Cada acción es una clase aparte (~35: `GatherWood`, `EatFood`, `GoToSleepAction`, `ChaseAndAttack`, `Flee`, `Pillage`, `Steal`, `HideInTheWoods`, `LootCorpse`, `Retreat`, `GuardInTower`, `WaitForShip`, `WorkInWorkshopAction`, `Rest`, `SleepByBonfire`, `WaitAndAttack`...) con campos `{myType, mAgent, mJob, flowFieldKey, ...}`.

**Se instancian en `AIAgent::Awake`** (RVA 0x5AFC14, 0x172C bytes — constructores confirmados por BL-xref): GatherWood(0x46B718), Graze(0x68B78C), DepositInBuilding(0x4E3D90), ConstructBuildingAction(0x4D7F30), GoToSleepAction(0x471118), EatFood(0x450964), PickResourceFromStorage(0x656350), WorkInResourceProductionBuilding(0x7D2554), SleepByBonfire(0x49C3A8), GetRequiredItem(0x46EDCC), WaitAndAttack(0x7CFB14), Pillage(0x658214), Rest(0x673E08), Retreat(0x6752D8), WorkInWorkshopAction(0x7D35E0), WaitForShip(0x7D0FFC), LootCorpse(0x5D72B8)... cada uno con `.ctor(AIAgent, GoapActions)`.

## 2. AIAgent — el agente (dump.cs L302340)

Campos: `myManager, myDungeonManager, mDirection, mCurrentSpeed, flip, myName, myType (AgentType), mySound, myStats (WorkerStats), myInventory, myOutfit, assignedHome, assignedBuilding, canExecuteAction[0x64], isExecutingAction[0x65], currentActionType[0x68], desireToGatherResource (List<Resource>), availableActions[0x74], availableDungeonActions[0x78], waitingToRemove, currentX/currentY (grid)...`

`AgentType` (L307987): `Human=0, Orc=1, Wolf=2, Spiderling=3, Boar=4, TribalOrc=5, Deer=6, Chupacabra=7, MegaOrc=8, SnowWolf=9...` — **villanos y animales usan la MISMA clase AIAgent** (cambia myType y el manager dueño: MonsterManager/AnimalManager/WorkerManager).

## 3. EL PLANIFICADOR — `WorkerManager::CheckActions(float, DayPhase)` @ RVA 0x1528744 (0x6F4 bytes)

Reconstrucción completa (verificada):
```csharp
void CheckActions(float time, DayPhase phase) {
    mCurrentPhase = phase;                                   // 0x15287B0
    for (int j = 0; j < mWorkers.Length; j++) {              // mWorkers: List<AIAgent>[25] ¡indexado por Jobs!
        JobDetails details = jobDetails[j];                  // static 0x5C → array
        bool canWorkNow = details.canWork[(int)phase];        // bool[4] — MISMO gate que BF1 (0x15289B8)
        foreach (AIAgent agent in mWorkers[j]) {
            bool exhausted = (agent.myStats.myEnergy == 0);   // 0x15289E8: [stats+0x34]
            agent.canExecuteAction = false;                    // 0x1528A10
            if (!agent.isExecutingAction) {                    // 0x1528A14
                agent.RemoveAllDesire();                       // 0x1528AB4
                if (agent.CheckActionCondition(EatFood, j))            // ¡EL HAMBRE SIEMPRE GANA!
                    agent.canExecuteAction = true;
                else if (exhausted) {                                   // agotado: solo dormir
                    if (agent.CheckActionCondition(SleepInHut, j))  canWorkNow... 
                    else if (agent.CheckActionCondition(SleepByBonfire, j)) → true;
                    else → false;
                } else if (canWorkNow) {
                    // CASCADA DEL OFICIO (hasta 6 acciones, en orden):
                    if (details.JobActions >= 1 && CheckActionCondition(details.primaryAction, j))   → true;
                    else if (details.JobActions >= 2 && CheckActionCondition(details.secondaryAction, j)) → true;
                    else if (>= 3 && ...tertiaryAction...)   → true;
                    else if (>= 4 && ...quaternaryAction...) → true;
                    else if (>= 5 && ...quinaryAction...)    → true;
                    else if (>= 6 && ...senaryAction...)     → true;
                    else → false;                              // nada elegible: se queda parado
                }
            } else { // está ejecutando una acción:
                if (!exhausted) continue;                      // la deja terminar (0x1528A20)
                // agotado a mitad de acción:
                if (agent.currentActionType <= 26 &&
                    ((0x042008C0 >> currentActionType) & 1) != 0) continue;   // acciones "persistentes"
                agent.CancelCurrentAction();                   // 0x1528A50
                if (CheckActionCondition(EatFood, j))  → true;
                else if (CheckActionCondition(SleepInHut, j)) → true;
                else if (CheckActionCondition(SleepByBonfire, j)) → true;
                else → false;
            }
        }
    }
}
```
Máscara 0x042008C0 (bits 6,7,11,21,26) = **{SleepInHut, EatFood, SleepByBonfire, HideInTheWoods, Flee}** — las únicas acciones que sobreviven a quedar sin energía / cambio de fase.

**JobDetails** (dump.cs L308576): `{requiredBuilding, requiresItem, requiredItem, JobActions (1..6), primaryAction, secondaryAction, tertiaryAction, quaternaryAction, quinaryAction, senaryAction, hasRightHandItem/..., canWork[4]}` — el "plan" de cada oficio es una LISTA FIJA de 1-6 acciones con fallback.

### El ejecutor — `WorkerManager::ExecuteActions()` @ RVA 0x1528E38
```csharp
foreach (List<AIAgent> list in mWorkers)
    foreach (AIAgent agent in list) {
        if (!agent.canExecuteAction) continue;
        if (agent.isExecutingAction) continue;
        if (agent.waitingToRemove) continue;
        agent.ExecuteAction();
    }
// + caso especial del titan (this.[0x28]) si isSummonned (0x152900C)
```
**`AIAgent::ExecuteAction()`** @ RVA 0x5B32B0:
```csharp
void ExecuteAction() {
    isExecutingAction = true;                       // 0x5B32FC
    availableActions[(int)currentActionType].Do();  // 0x5B332C: array[enum] + tail-call slot 2
}
```
**`AIAgent::CheckActionCondition(action, job)`** @ RVA 0x5B30B0:
```csharp
bool CheckActionCondition(GoapActions action, Jobs job) {
    var go = availableActions[(int)action];
    if (go == null) { Debug.Log("no action"); return false; }
    return go.CheckConditionAndUpdateCost(job);     // slot 1
}
```

### El cierre del bucle — `AIAgent::OnFinishAction` @ RVA 0x5B6D50
```csharp
void OnFinishAction(GoapActions executed, int xpGain = 1) {
    if (currentActionType == executed) {
        GainXP(xpGain);                    // ¡cada acción completada da XP!
        isExecutingAction = false;          // libre para el próximo CheckActions
    } else Debug.Log("finished " + executed);   // mismatch = warning
    Show(true);
    myManager.OnActionFinish(this, executed);    // slot 7 del manager
}
```

## 4. El tick biológico (energía/hambre) — cifras del código

**`WorkerManager::UpdateEnergy()`** @ RVA 0x1529580 — llamado en Dawn/Day/Dusk por GameController:
```csharp
foreach (agent in allWorkers) {
    if (agent.isExecutingAction &&
        (agent.currentActionType == SleepByBonfire(11) || == SleepInHut(6)))   // 0x15296D0
        stats.myEnergy = min(stats.myEnergy + 2, stats.maxEnergy);             // +2 dormido
    else if (stats.myEnergy >= 1) stats.myEnergy -= 1;                        // −1 despierto
}
```
**`WorkerManager::UpdateHunger()`** @ RVA 0x1529840 (en Dusk): `stomach = max(stomach − 1, 0)` para todos (0x152997C).

**`WorkerStats::CanEat()`** @ RVA 0x15333DC = `currentStomachFill < maxStomachFill`. `GetRequiredExperienceAtLevel(L)` @ 0x1532708 = **L × 30**.

## 5. Acciones concretas (condiciones decodificadas)

**`EatFood::CheckConditionAndUpdateCost`** @ RVA 0x450998 (0xAA0 bytes):
```csharp
bool CheckConditionAndUpdateCost(Jobs myJob) {
    if (!mAgent.myStats.CanEat()) return false;                          // 0x450A18
    bool skill = mAgent.myStats.HasSkill(17);                            // 0x450A58
    requiredResource = skill ? (Resource)12 /*Wine?*/ : Resource.Food;   // 0x450A6C: movwne #0xC
    hasResource = mAgent.myInventory.HasResource(requiredResource, ...); // 0x450AA8
    if (hasResource) return true;
    // si no: busca el storage del poblado con ≥1 unidad:
    foreach (ResourceStorageBuilding rsb in <manager storage list>)
        if (rsb.GetQuantityOfResouce(requiredResource) >= 1) <añadir a candidatos>;   // 0x450C24
    // ... y fija flowFieldKey al candidato más cercano (el "coste" de la acción)
}
```
**`GoToSleepAction`** (dump.cs L300813): `{myType, mAgent, mJob, flowFieldKey}` — duerme en `assignedHome` (hut) o bonfire; su corutina `execute` (IteratorStateMachine L300845).

Las demás acciones siguen el mismo molde: `CheckConditionAndUpdateCost` valida precondiciones + elige destino (flowFieldKey), `Do()` arranca `execute()` (corutina con máquina de estados `<execute>d__N`, dump.cs p.ej. L300394 GatherWood, L299771 ChaseAndAttack).

## 6. Combate — `AIAgent::TakeDamage(int, Buff, AIAgent)` @ RVA 0x5B559C

```csharp
bool TakeDamage(int damage, Buff type, AIAgent attacker) {
    if (Random.Range(0f, 1f) > 0.5f && myManager.IsJob(this, Jobs.TowerGuard(9))) {   // 0x5B5600..6AC
        Debug.Log(name + " dodged..."); return false;    // ¡TowerGuard esquiva el 50%! [MOD?] prob. de 0.5
    }
    int armor = myStats.GetBaseArmor();                  // 0x5B5780 (CharacterDetails[0xC])
    int itemArmor = myInventory.GetArmorValue();          // 0x5B5A0
    int effective = damage - armor - itemArmor;           // 0x5B5A4
    if (effective < 1) return false;                      // 0x5B5AC: cmp #1 — armadura puede anular
    myStats.ReduceHealth(effective, type, attacker);      // 0x5B57D8
    if (type == 1 /*Buff 1*/) ShowCrippled(true);         // 0x5B57DC
    // → floating text, manager.OnAgentAttacked(this, attacker), knockback...
}
```
- `GetBaseArmor/GetAttackTime/GetBaseRange` leen `CharacterDetails` (data por AgentType, offsets 0xC/0x24/0x20 — RVA 0x1532908/0x1532714/0x1532738).
- `Buff` enum (dump.cs L303710) con `UpdateBuffs()` y floats `bleeding/pinned/poisoned` de duración `maxBuffDuration`.
- Al morir: `AIAgent::Die(showMessage)` (RVA 0x5B652C) → `OnAgentKilled` (slot 1) → `RemoveCorpse` (slot 4) + `LootCorpse` action de otros agentes.

## 7. La noche: MonsterManager + reacción del poblado

- Constantes: aviso 19:00, ataque 21:00, fin 02:00 (dump.cs L303165). Los monstruos **llegan EN BARCO** (`BoatCarryingAgents boatPrefab` 0xC) — el asalto llega por mar.
- `OnMonsterWarning()` → `WorkerManager` (los aldeanos ven el barco y se preparan).
- **`WorkerManager::OnMonstersAppear(List<AIAgent> enemies, bool cancelAction)`** @ RVA 0x152BBEC:
```csharp
if (cancelAction) {
    if (mCurrentPhase ∈ {Dawn, Day})                       // 0x152BC50: phase-1 ≤ 1
        foreach (hunter in mWorkers[Jobs.Hunter(16)]) hunter.CancelCurrentAction();   // cazadores de día
    foreach (guard in mWorkers[Jobs.Guard(5)]) guard.CancelCurrentAction();           // guardias siempre
}
mEnemies = enemies;
// → el próximo CheckActions elegirá ChaseAndAttack/GuardInTower/AttackFromTower/Flee...
```
- Pillage: los monstruos ROBAN recursos (`GetResourceToPillage`, `GetMaxPillageQuantity`, `totalPillagedResources` — slots 11-13 del manager, y la acción `Pillage=14`). Defender de noche = proteger el stock.

## 8. Barco, comercio y tripulación (lo NUEVO de BF2)

- `Jobs.ShipCrew=12, ShipBuilder=17` (dump.cs L308514) — la tripulación es un oficio más.
- `WaitForShip=18` GoapAction — el agente espera en el puerto.
- `ShipController` (L316694): mundo 50×50 tiles (250×250 unidades, consts 5/250/50/10), `AStar pathfinder` propio, `costField`, `tinyTiles`, islas con estado persistente (`worldIslandStatus: WorldTileSaveData[]`).
- `TradeRoute` (L315759): buy/sell + **numberOfTrades** (rutas que se agotan) + `givesMythicalStone`.
- `TradeManager` (L308865): `StrangerSpawn/StrangerLeaves/GiveResource/DenyResource/StrangerThankMessage` — NPC errante con evento moral (ayudar o no).
- `ShipOnExpedition shipData` (ShipController 0x5C) — la expedición es un objeto con estado, no una corutina con dado como en BF1.

## 9. Mazmorras (el tercer modo de juego)

- `DungeonController` (L305094): `numberOfDungeons`, `DungeonPatternGenerator` (procedural, `themesString/themesBool`), `RoomInstanceDataManager`, `infantryCount/enemyCount`, `moveToTapKey/chaseAndAttackWorkersKey` (flow fields de mazmorra).
- Los agentes en mazmorra: `OnSpawnDungeons(WorkerData, building, home, ICharacterManagerDungeons, ...)` (AIAgent RVA 0x5B33C8) — mismo AIAgent, manager distinto.
- `GoapActionsDungeon {WaitForInput, MoveToTapPos, attack}` — la "IA" del jugador en mazmorra es dirigida por TAP (DungeonNavigator: camera→tappedGrid→flow field), y los monstruos de mazmorra usan `chaseAndAttackWorkersKey`.
- `DungeonInfantryManager::ExecuteActions` (RVA 0x4EC3F4) y `DungeonMonsterManager::ExecuteActions` (0x4ECA94) — mismo patrón planificador/ejecutor que el pueblo.

## 10. Comparación con BF1 (misma franquicia, 3 saltos)

| Aspecto | Bonfire 1 | Bonfire 2 |
|---|---|---|
| Decisión | FSM State + enum 41 estados | Cascada JobDetails (1-6 GoapActions) + 35 acciones |
| Gate temporal | `canWork[4]` por fase | `canWork[4]` por fase (igual) + energy/stomach INT |
| Movimiento | WalkTowards clamped | Flow fields con Unity Jobs + coste dinámico |
| Hambre/energía | Enums (5/5 niveles) | INTs con ticks de fase (+2/−1, −1/día) |
| RPG | Traits cosméticos (2 con efecto) | XP por acción (L×30), str/agi/int, skills, buffs |
| Combate | max(d−armor,0) | d−armorBase−armorItem + 50% dodge TowerGuard |
| Exploración | Dado 60/40 en corutina | Mapa mundial A* + islas + tripulación + rutas |
| Monstruos | 3 tipos pool, huyen al alba | Barcos de asalto, pillage de recursos, 19h/21h/2h |
| Mundo | Carril 2.5D | Grid + mundo islas + mazmorra procedural |
