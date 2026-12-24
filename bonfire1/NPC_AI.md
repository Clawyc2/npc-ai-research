# Bonfire 1 — IA de NPCs (aldeanos y monstruos)

> Evidencia: `bonfire1/decompiled/dump.cs` (líneas citadas), RVAs del binario ARM64 `thebonfire-arm64.bin` desensamblado con capstone. Reconstrucciones pseudo-C# verificadas instrucción a instrucción. Binario LIMPIO (iOS 2.2, sin mod).

## TL;DR — el diseño en 8 líneas

1. **FSM de patrón State pura**: cada `AI` tiene `IAction[] actions` (41 slots) **indexado por el enum `CharacterState`**; `ChangeState(nuevo)` hace `actions[actual].OnExit()` → `actions[nuevo].OnStart(...)`. No hay transiciones declarativas: cada acción decide a qué saltar al terminar (corutina).
2. **El jugador asigna OFICIOS, la FSM hace el resto**: `Job` (18 valores) define QUÉ estado de trabajo es el "default" (`JobData.defaultAction`), pero la selección real es "trabaja si `JobData.canWork[fase]`", si no duerme. Cero utility scoring, cero planificación: prioridad fija (comer/dormir > trabajar).
3. **El día/noche manda**: `OnDayPhaseChange` es el gran reloj de la IA — hambre++ al anochecer, energía ±1 por fase, `mIsSleepTime = !CanWorkNow(job, fase)` y re-decisión inmediata.
4. **El combate es literal**: `effective = max(daño - armadura, 0)`; daño del atacante = `Random.Range(minBaseDamage, maxBaseDamage) + arma`; solo Guard(5)/Warrior(7) responden a los enemigos (bitmask `(myType|2)==7`).
5. **El evento narrativo nace de stats**: ladrones (trait != Honest + trigger nocturno), alquimistas (StudyingTexts), insanos — `turnIntoThiefCheck`/`turnIntoAlchemistCheck` son corutinas lanzadas al anochecer.
6. **Exploración = dados puros**: `Random.Range(1,100) > 39` → nueva ciudad (60%), si no el explorador MUERE (40%), salvo la primera expedición (éxito garantizado). Vuelta en `gameDays + 2`.
7. **Pool + corutinas**: managers no piensan; ~1 spawn-loop con `WaitForSeconds(Random.Range(min,max))` entre cada aldeano.
8. **Performance**: la IA no corre en Update — es dirigida por eventos (fase, trigger de colisión, fin de acción). Solo `Character::Update` anima el movimiento.

---

## 1. La FSM: AI + CharacterState + IAction

**La clase `AI`** (dump.cs L136497-136727, MonoBehaviour, AIInterface). Campos clave (offsets):

```
0x18 mName, 0x20 mHungerState (Hunger), 0x24 mEnergyLevel (Energy), 0x28 characterTrait (Traits)
0x2C myType (Job), 0x30 hasAttemptedToEatTonight, 0x38 mCharacter, 0x40 mCharacterResources
0x48 mCharacterItems, 0x50 mAudio, 0x58 mOutfits, 0x60 mIsSleepTime, 0x61 mIsScared
0x68 myManager (ICharacterManager), 0x70 currentState (CharacterState), 0x78 actions (IAction[])
0x80 target (GameObject), 0x90 CanBeKnockedBack
```

`CharacterState` (dump.cs L139732, 41 valores): `Idle=0, GotoPoint=1, SayHello=2, Talking=3, GatherWood=4, WorkInFarm=5, Guard=6, TakeDamage=7, Attack=8, Steal=9, Sleep=10, DepositResources=11, ConstructBuilding=12, Carfting=13, Escape=14, Wakeup=15, Dead=16, SendExplorers=17, WorkInIronMine=18, WorkInCoalMine=19, Celebrate=20, WorkInPasture=21, WorkInTannery=22, SkinBeast=23, WorkInSmelter=24, ClearPath=25, Exploration=26, SendScouts=27, Raid=28, OpenSack=29, SearchPile=30, AreaAttack=31, ScaredRun=32, Heal=33, Revive=34, ReadAncientScript=35...`

**El núcleo — `AI::ChangeState(CharacterState, GameObject)` @ RVA 0xB0CE8 (0x180 bytes), reconstruido:**
```csharp
void ChangeState(CharacterState newState, GameObject target) {
    Debug.Log(stateName);                                   // 0xB0D84: Concat + Debug.Log
    IAction old = actions[currentState];                    // 0xB0DBC: bounds-check + ldr
    if (old != null) old.OnExit();                          // 0xB0DF8: thunk slot 2 de IAction
    currentState = newState;                                // 0xB0DFC
    IAction next = actions[newState];                       // 0xB0E20
    if (next != null)
        next.OnStart(target, mCharacter, mCharacterItems,
                     mCharacterResources, mAudio, this);    // 0xB0E44: thunk slot 1 con 6 args
}
```
Cada `Action*` (dump.cs L136855-139371, ~40 clases: ActionAttack, ActionSleep, ActionWorkInFarm, ActionIdle, ActionCollectWood, ActionSteal, ActionPatrol, ActionEscape...) implementa `IAction` con slots: `0=CheckConditions, 1=OnStart, 2=OnExit, 3=OnDayPhaseChange`. El cuerpo real de cada acción es una **corutina** (`IEnumerator execute/attackTarget/...`).

`AI::OnIdle()` @ RVA 0xB2260 (0x58 bytes) — el fallback cuando una acción termina sin decidir:
```csharp
void OnIdle() {
    if (currentState == Dead) return;
    if (mIsSleepTime) {
        if (myType == Wanderer) return;          // el wanderer ronda de noche (0xB2278)
        if (myType == Thief) ChangeState(Escape, null);   // 0xB2288: w1=0xE
        else ChangeState(Sleep, null);                    // 0xB2290: w1=0xA
    } else {
        if (mEnergyLevel == Exhausted) return;   // 0xB2298: cmp #4
        ChangeState(Wakeup, null);               // 0xB22A0: w1=0xF
    }
}
```

## 2. Día/noche: el tick central de la IA

**`AI::OnDayPhaseChange(DayPhase newPhase)` @ RVA 0xB1F60 (0x220 bytes), reconstruido:**
```csharp
void OnDayPhaseChange(DayPhase newPhase) {
    if (currentState == Dead) return;                        // 0xB1F9C
    if (myType == Wanderer || myType == Exploeer) return;    // 0xB1FA8: ccmp (0, 0xC)
    // 1) ENERGÍA por fase:
    if (currentState == Sleep) { if (mEnergyLevel > 0) mEnergyLevel--; }   // dormir recupera 1 (0xB2028)
    else if (currentState == Escape) { /* se mantiene */ }
    else if (currentState != ReadAncientScript) {            // 0xB1FD8: cmp #0x23
        mEnergyLevel++;                                       // 0xB1FE4
        if (mEnergyLevel == 4 /*Exhausted*/) {                // 0xB1FEC
            ChangeState(Sleep, null);
            myManager.ShowMessage(TiredVillagerWentToSleep);  // 0xB201C: w3=0x4A=74
        }
    }
    // 2) AL ANLOCHECER (Dusk=3) — el día rueda:
    if (newPhase == Dusk) {                                   // 0xB2038
        if (myType != Exploeer) mHungerState++;               // 0xB204C: +1 hambre
        hasAttemptedToEatTonight = false;                     // 0xB2058
        if (characterTrait != Honest)                         // 0xB205C: [0x28]
            StartCoroutine(turnIntoThiefCheck());             // 0xB2094
        if (myType == StudyingTexts)
            StartCoroutine(turnIntoAlchemistCheck());         // 0xB20D4
    }
    // 3) Permiso de trabajo y re-decisión inmediata:
    mIsSleepTime = !JobManager.GetInstance().CanWorkNow(myType,
                     DayNightController.GetInstance().GetCurrentDayPhase());  // 0xB2158
    OnIdle();                                                 // 0xB2174: tail branch
}
```

Enums (dump.cs): `Hunger {WellFed=0, LittleHungry=1, HasNotEatenInDays=2, Starving=3, Dead=4}`, `Energy {WellRested=0 ... Exhausted=4}`, `Traits {Honest=0, Wise=1, Brave=2, Strong=3, QuickFooted=4, Hardworking=5}`.

**`AI::eat()` @ RVA 0xB2900 (0x188 bytes)** — el villano nocturno come:
```csharp
void eat() {
    if (hasAttemptedToEatTonight) return;                    // 0xB290C: ldrb [0x30]
    if (myType == SteelWorker) return;                       // 0xB2910: cmp 0xC
    if (mHungerState != WellFed) {
        int removed = ResourceManager.GetInstance().RemoveResource(Food);  // 0xE5734
        mHungerState -= removed;                              // come 1 nivel por comida
        switch (mHungerState) {  // jump table 0xB2A74, 5 entradas
            case 0: mCharacter.ResetHealth(); break;          // 0xB29F8 → Character$$ResetHealth 0xC2FCC
            case 1..3: <sonido/anim 0xB27AC con w0∈{0,2}, w3∈{1,2}>; break;
            case 4: gameObject + <helper>; break;
        }
    }
    hasAttemptedToEatTonight = true;                          // 0xB2A54
}
```
*Nota: no hay BL directo a `eat` en el binario (xref vacío) — el disparador es externo al binario (probablemente evento de animación en el prefab, activo de noche). El flag `hasAttemptedToEatTonight` (reset en Dusk, 0xB2058) demuestra que se llama una vez por noche.*

## 3. Oficios: Job, JobData y JobManager (todo data-driven)

`Job` (dump.cs L143361, 18): `Wanderer=0, WoodGatherer=1, Farmer=2, Herdsman=3, Tanner=4, Guard=5, SteelWorker=6, Warrior=7, Scout=8, TowerGuard=9, CoalMiner=10, IronMiner=11, Exploeer=12, Trader=13, Alchemist=14, Thief=15, StudyingTexts=16, Insane=17`.

`JobData` (dump.cs L143387): `upgradeFrom, requiredBuilding, defaultAction (CharacterState), requiresItem (JobRequirement), requiredItem, requiredResource, hasRightHandItem/rightHandItem, hasLeftHandItem/leftHandItem, hasCarryItem/carryItem, hasArmorItem/armorItem, canWork (bool[])`.

**`JobManager::CanWorkNow(Job, DayPhase)` @ RVA 0xE7938** — 3 líneas reales:
```csharp
bool CanWorkNow(Job type, DayPhase phase) => mJobData[(int)type].canWork[(int)phase];
```
`bool[4]` — una bandera por fase (Night/Dawn/Day/Dusk). Es TODO el gate de "¿trabaja ahora?": el minero no sale de noche, el guardia sí.

**`JobManager::CanAssignJob(Job current, Job nuevo)` @ RVA 0xE7404** — el árbol de progresión:
```csharp
bool CanAssignJob(Job current, Job nuevo) {
    if (current == nuevo) return false;
    var nd = mJobData[(int)nuevo];
    if (!save.isBuilt[(int)nd.requiredBuilding]) return false;       // edificio necesario
    if (nd.requiresItem == Resource &&
        !ResourceManager.GetResourceAccess(nd.requiredResource)) return false;  // 0xE7518: cmp #2
    return (nd.upgradeFrom == current)                               // upgrade exacto
        || (nd.upgradeFrom == Wanderer && nuevo != Wanderer);        // job raíz: cualquiera puede cogerlo
}
```
Nota de diseño: **árbol de oficios de profundidad 1** (cada job declara su padre; los "root" salen de Wanderer). No hay árbol de tecnologías de jobs, es una tabla de 18 filas.

## 4. Combate

**`AI::TakeDamage(int)` @ RVA 0xB0B2C** — pipeline de daño:
```csharp
void TakeDamage(int damage) {
    if (currentState == Dead) return;
    mAudio.PlayHitSound();
    int armor = mCharacter.GetBaseArmor();
    int effective = Mathf.Max(damage - armor, 0);      // 0xB0BBC: sub + Mathf$$Max
    mCharacter.ReduceHealth(effective);
    if (mCharacter.GetHealth() <= 0) ChangeState(Dead, null);
    else if (CanBeKnockedBack) ChangeState(TakeDamage, null);   // anim de golpe
}
```

**`AI::GetPower()` @ RVA 0xB3CEC** — rating escalar de poder (para elegir target/preview):
```csharp
float GetPower() =>
    (mCharacter.GetBaseDamage() + mCharacterItems.GetWeaponDamage())
  + mCharacterItems.GetWeaponRange()
  + (mCharacter.GetBaseArmor() + mCharacterItems.GetDamageBlock());
```

**`Character::GetBaseDamage()` @ RVA 0xC310C** = `Random.Range(minBaseDamage[0x34], maxBaseDamage[0x38])` — **el daño base es una tirada aleatoria por golpe**. `GetBaseArmor()` @ 0xC311C = `armor[0x30]` fijo.

**`Character::SetStats(Traits)` @ RVA 0xC292C** — rasgos modificadores:
```csharp
void SetStats(Traits trait) {
    float walk = Random.Range(0f, 1f);                 // velocidad base ALEATORIA 0..1
    runSpeed = walk * (trait == QuickFooted ? 1.25f : 1.0f);   // 0xC294C: 1.25 solo QuickFooted
    if (RainFX.GetIsRaining()) {                       // 0xC297C
        walkSpeed *= 0.5f; runSpeed *= 0.5f;           // 0xC2988: movi v1.2s, #0x3F, lsl 24 = 0.5
        walkSlow = true;
    }
    armor = (trait == Strong) ? 4 : 2;                 // 0xC2998: csel 2/4
}
```
Consecuencia medible: **con lluvia el pueblo entero va a media velocidad** (evento global de mundo que el designer usa para ritmo).

**`ActionAttack.attackTarget` coroutine @ RVA 0xA1A44 (0x648 bytes)** — el bucle de combate completo:
```csharp
// PC0 (init):
FlipToLookAtPoint(target.x);
damage = GetBaseDamage() + items.GetWeaponDamage();         // 0xA1B0C..24
attackDuration = mCharacter.GetAttackDuration(); attackRecovery = ...;
range = items.GetWeaponRange() + mCharacter.GetMyExtantsX()
      + target.GetComponent<Collider>().bounds.<x-extent>;  // 0xA1B94..BEC: alcance efectivo
// PC1 (perseguir):
while (Vector3.Distance(me, target) > range) {              // 0xA1C8C
    audio.StartWalkSound(); SetAnimation("walk");           // primera vez
    mCharacter.RunTowards(target.transform.position);       // 0xA1F68: cada frame
    yield return null;
}
// PC2 (golpear — bucle):
audio.StopWalkSound();
caller.ProcessStarted(Attack, attackDuration + attackRecovery);   // 0xA1DB0: slot 4, w3=8
if (items.GetHasWeapon() && (int)weapon ∈ [3..12])          // 0xA1E28: jump table 10 armas
    SetAnimation(<anim específica del arma>);               // 0xE00..0xE18 lit pool
else SetAnimation(<default>);
audio.PlayAttackSound();
var enemy = target.GetComponent<AIInterface>();
enemy?.TakeDamage(damage);                                  // 0xA1EA0: slot 1, w3=damage
yield return new WaitForSeconds(attackRecovery);            // 0xA1EB4..C4
// → repite PC2 hasta que el target muera (IsAlive en el loop) o me maten
// salida: SetAnimation("idle"); caller.OnStateExit();       // 0xA1F14
```

**Reacción a enemigos — `AI::OnEnemyListUpdate(List<GameObject>)` @ RVA 0xB2F0C:**
```csharp
void OnEnemyListUpdate(List<GameObject> enemies) {
    if (((1 << currentState) & 0x14400) != 0) return;   // Dead(16)|Escape(14)|Sleep(10) no reaccionan
    if (enemies != null && enemies.Count > 0) {
        if ((myType | 2) == 7) {                        // 0xB2FE0: Guard(5) o Warrior(7) SOLO
            target = enemies[0];                        // 0xB3004
            ChangeState(Attack, target);
        } // civiles: nada — no hay moral ni pánico automático aquí
    } else {                                            // amenaza despejada:
        target = null; mIsScared = false;
        if (((1 << currentState) & mask{Idle, Guard, Attack, ScaredRun}) != 0)
            ChangeState(Celebrate, null);               // 0xB31B8: w1=0x14=20 — ¡celebran!
    }
}
```

**Comandos del jugador — `AI::RecieveCommand(CharacterState, GameObject)` @ RVA 0xB3DE8:**
```csharp
void RecieveCommand(CharacterState action, GameObject go) {
    if (currentState == Dead) return;
    if (action == Revive && myType != Alchemist) return;   // solo alquimistas reviven (0xB3E34)
    ChangeState(action, go != null ? go : target);
}
```
Y `AI::GoOnHunt()` @ 0xB3588 = `ChangeState(Raid=28, null)` — la cacería es un estado más.

## 5. Monstruos: EnemyAI = espejo sin decisiones

`EnemyAI` (dump.cs L141004) MISMA estructura que AI (currentState + actions + AIInterface) pero:
- `OnIdle()` @ 0xD4660 = **`ret`** (vacío) — el monstruo nunca decide solo.
- `OnDayPhaseChange(phase)` @ 0xD27BC:
```csharp
if (phase == Dawn && currentState != Dead) ChangeState(Escape, null);   // huyen al amanecer
```
- Con `CanUseAreaAttack` (chupacabra/spider) tienen AreaAttack; `GetLoot()` devuelve `commonLoot`/`rareLoot` al morir.
- El "cerebro" de la noche es `EnemyManager`: `generateMonsters()` (corutina) + `OnEnemiesListUpdate` broadcast → todos los aldeanos reciben la lista (los guardias atacan, el resto ignora). Al amanecer `StopSpawning` + escape.

## 6. Dormir, explorar y el loop de supervivencia

**`ActionSleep::OnStart` @ 0xAA3C8**: `mBuilding = ResourceManager.GetShelter(transform)` — duermen en el refugio asignado. `execute()` @ 0xAA638:
```csharp
while (Distance(me, shelter) > 1.0f) { WalkTowards(shelter); yield return null; }
caller.ProcessStarted(Sleep, 1.0f);
mBuilding.StartUsingBuilding();
// deposita TODO lo que lleva antes de dormir:
ResourceManager.GetInstance().AddResource(resources.GetResourceType(),
                                          resources.GetResourceQuantity(), myTransform, false);
resources.RemoveResouces();
mCharacter.Hide();                 // desaparece dentro del refugio
caller.OnStateExit();
```
**`ActionWakeUp::execute` @ 0xAC83C**: espera `Random.Range(0.1f, 1.0f)` (constante 0.1 leída en 0x12FCE10 — **despertares escalonados**), luego `Show()` + idle.

**Exploración — `WorkerManager::TaskStarted` @ 0x10FA1C** (explorar es un estado del villano):
```csharp
if (action == Exploration) {                    // 0x10FA6C: cmp #0x1A
    ai.gameObject.SetActive(false);             // el explorador se sube al barco (desaparece)
    MessagesUI.ShowMessage(ExplorerLeftOnExpedition);
    workersList.Remove(ai); RecycleActor(ai.gameObject);
    sd.dayExplorerReturnsList.Add(sd.gameDays + 2);      // 0x10FC00: +2 días
    Instantiate(shipPrefab, shipSpawnPoint.position, identity);   // barco DOTween
} else if (action == Raid) {                    // cacería: 0x10FA74: cmp #0x1C
    workersList.Remove(ai); huntersOnHuntList.Add(ai);
}
```
**`WorkerManager::OnDayPhaseChange`** @ 0x10DCD4 comprueba `dayExplorerReturnsList[i] == gameDays` → `StartCoroutine(explorationResult())` y en Dawn recicla huesos, en Dusk recicla cadáveres.

**Resultado de la expedición — corutina `explorationResult` @ RVA 0x110050, la fórmula completa:**
```csharp
// 1) delay de llegada: Random.Range(minSpawnDelay, maxSpawnDelay) → WaitForSeconds
// 2) la tirada:
int roll = Random.Range(1, 100);                 // 0x1101B4: Range(1, 100) INT
if (roll > 39 || sd.discoveredCities.Count < 1) {         // 0x1101CC: cmp #0x27 + b.gt
    GameCenter.PostAchievement(...);
    TradeManager.GenerateNewCity();              // 0x1102F0
    HudUI.OnNewCityDiscovered();
    MessagesUI.ShowMessage(ExplorerDiscoveredTradeRoute); // 0x1E = 30
} else {
    sd.workersDied++;                            // 0x11022C
    MessagesUI.ShowMessage(ExplorerDied);        // 0x1D = 29
}
```
**≈60% éxito / 40% muerte**, pero la PRIMERA expedición nunca falla (chequeo `Count < 1`). Riesgo/recompensa puro de dado, sin stats del explorador.

## 7. Economía y población

- `Resource` (12): `Wood=0, Food=1, Iron=2, Steel=3, SunStone=4, MeteorShards=5, Gems=6, Herbs=7, Skin=8, Leather=9, Coal=10, AncientText=11`.
- **Techo de población — `WorkerManager::GetMaxWorkers()` @ RVA 0x10DB58** (índices sobre `Building` enum, dump.cs L139984):
```csharp
int max = isBuilt[HutByTheWoods(14)] ? 20 : 10;
if (isBuilt[HutByTheRiver(15)])  max += 10;
if (isBuilt[HutByTheTemple(12)]) max += 10;
return max;    // 10 → 40 aldeanos con las 3 cabañas
```
- Llegada de wanderers — corutina `generateWorkers(maxAllowed)` @ 0x1103EC:
```csharp
if (!sd.isBuilt[Bonfire]) yield return null;          // sin hoguera no llega nadie
yield return new WaitForSeconds(Random.Range(minSpawnDelay, maxSpawnDelay));
int n = (maxAllowed >= 4) ? Random.Range(1, 3) : 1;   // 0x1105D0: 1-2 si hay hueco, 1 si está lleno
Hunger status = (Hunger)Random.Range(0, 3);           // llegan bien comidos o medio hambrientos
showMessageOnWandererEnter = true;
mWandererMessage = (n == 1) ? WandererArrived : FamilyArrived;   // 0x110674: csel 0/0x12
for (i = 0; i < n; i++) { yield return WaitForSeconds(Random.Range(min, max)); spawn(status); }
```

## 8. Mapa mental del loop diario (reconstruido)

```
DAWN   (0.0-0.25): enemigos huyen (Escape) · monstruos dejan de spawnear · huesos se reciclan
                  · UpdateEnergy (dormir recupera) · wanderers llegan si hay hueco
DAY    (0.25-0.5): CanWorkNow(job, Day) → cada aldeano ejecuta su JobData.defaultAction
                  (GatherWood/WorkInFarm/... en corutina) · UpdateEnergy -1
DUSK   (0.5-0.75): HUNGER++ (todos) · hasAttemptedToEatTonight=false · turnIntoThief/AlchemistCheck
                  · cadáveres se reciclan · exploradores vuelven (gameDays+2) · UpdateEnergy -1
NIGHT  (0.75-1.0): mIsSleepTime → Sleep/Escape · eat() una vez · EnemyManager spawnea oleadas
                  → OnEnemiesListUpdate → Guard/Warrior atacan · lluvia = ½ velocidad
```

## 9. Qué NO tiene (y por qué importa para el género)

- Sin utility scoring, sin planners, sinBT: FSM + corutinas + gates de fase. Es la arquitectura MÁS BARATA que sostiene el género.
- Sin pathfinding real: `WalkTowards/RunTowards` con clamps `maxLeftX/maxRightX` (el mundo es un carril 2.5D).
- Sin moral/estrés: civiles no reaccionan a enemigos (solo `ScaredRun` reactivo al daño).
- La IA social (`SayHello`, `Talking`) son estados decorativos del mismo FSM.
