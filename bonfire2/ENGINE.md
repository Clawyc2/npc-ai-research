# Bonfire 2 — ENGINE y arquitectura (The Bonfire 2: Uncharted Shores, Android v1.64.0.8)

> Fuente: `bonfire2/decompiled/dump.cs` (11.6MB, Il2CppDumper sobre APK v1.64.0.8), `script.json` (73.179 métodos), `stringliteral.json` (9.220 literales) y desensamblado ARM32 (armeabi-v7a, modo ARM) con capstone sobre `decompiled/libil2cpp.so` (ELF, RVA == vaddr LOAD).
>
> ⚠️ **CAVEAT MOD**: este APK es un MENU MOD de zigmods. La estructura de clases/nombres/código es del juego original (el mod parchea menú/valores puntuales), pero **cualquier cifra de balance puede estar sesgada** (vida, daño, costes). Las cifras marcadas [MOD?] abajo son especialmente sensibles. La arquitectura (GOAP, flow fields, jobs, sistemas) es fiable al 100% porque un menú mod no reestructura código.

## 1. Inventario

| Métrica | Valor |
|---|---|
| TypeDefs | 6.942 |
| Clases | 3.113 (1.305 en namespace global) |
| Namespaces de terceros | UnityEngine.Purchasing 170, FMOD 177, Newtonsoft.Json, DG.Tweening |
| Motor | Unity IL2CPP ARM32 + **Unity.Jobs** (JobHandle en FlowField) + DOTween + Newtonsoft |

**Assembly-CSharp global**: `AIAgent`, `WorkerManager`, `MonsterManager`, `AnimalManager`, `GameController`, `DayNightController`, `FlowField`, `AStar`, `ShipController`, `TradeManager`, `DungeonController`, `DungeonPatternGenerator`, `DungeonNavigator`, ~35 clases de acciones GoapAction, ~40 de UI.

## 2. Arquitectura general

```
GameController::Update()  ← BUCLE MAESTRO (RVA 0x466054)
   ├── DayNightController.Tick(dt, blend)        → fases + sol/cielo
   ├── WorkerManager.CalculatePositions()  MonsterManager.CalculatePositions()
   │   AnimalManager.CalculatePositions()  WorkerManager.GenerateThiefCost()
   ├── round-robin de 3 frames (contador [0xCC] % 3):
   │     frame 0: WorkerManager.CheckActions(time, phase)  ← PLANIFICADOR
   │               JobHandle.ScheduleBatchedJobs()          ← flow fields en Jobs
   │               WorkerManager.ExecuteActions()           ← EJECUTOR
   │               WorkerManager.UpdateActiveAgentsList()
   │     frame 1: AnimalManager.  frame 2: MonsterManager.  (mismo patrón)
   └── OnDawn/OnDay/OnDusk:  UpdateEnergy() ×3/día, UpdateHunger() ×1/día (Dusk)
```
**Cada sistema de IA (workers/animales/monstruos) se planifica+ejecuta cada 3.er frame** — balance de carga en móvil. Los tres managers implementan `ICharacterManager` (18 slots, dump.cs L303099: IsWorker, OnAgentKilled, OnAgentAttacked, GetEnemies, RemoveCorpse, UpdateActiveAgentsList, AddNewAgent, OnActionFinish, **FlockSeparation**, AllEnemiesKilled, CalculatePositions, GetResourceToPillage, GetMaxPillageQuantity, GetTotalPillagedResources, CheckActions, GetDayPhase, UpdateBuffs, ScreenShake, IsJob).

## 3. Reloj: constantes HARDCODED en el dump

`DayNightController` (dump.cs L307092):
```csharp
private const float dayCycleLength = 300;   // 5 minutos reales = 1 día completo
private const int hoursPerDay = 24;         // 300s/24 = 12.5s por "hora" del mundo
```
Y en `MonsterManager` (dump.cs L303165):
```csharp
public const int monsterAttackWarningTime = 19;   // 19:00 → aviso/sonido
public const int monsterAttackStartTime  = 21;    // 21:00 → comienza el asalto
public const int monsterAttackOverTime   = 2;     // 02:00 → se retiran
```
Con 12.5s/hora: aviso a los 237s del ciclo, ataque 262s, retirada 25s del día siguiente. **La ventana nocturna de peligro dura ~2.2 min reales.**

## 4. Pathfinding: FLOW FIELDS + Unity Jobs (el salto técnico sobre BF1)

`FlowField` (dump.cs L302961) — un singleton con caché de campos de flujo:
```csharp
List<bool> isDirty;  List<Key> keys;  List<Result> flowFields;  List<JobHandle> jobHandles;
Recalculate(index, groundTiles, buildingsOnTile, costField,
            visibleWorkerPositions, thiefPositions, attackingMonsterPositions,
            animalPositions, corpsePositions)      // ← TODAS las posiciones alimentan el coste
GetFlowField(FlowFieldType, groundTiles, buildingsOnTile, buildingInstance, ...)
RecalculateNext(...)  // uno por frame (dirty flags)
```
- **Un flow field por tipo de destino** (cada edificio de producción, la hoguera, cada storage) — los agentes solo consultan `flowFieldNextStep(direction, multiplier)` (`AIAgent` RVA 0x5B7A30) y siguen el gradiente.
- El **coste dinámico incluye las posiciones de TODOS los agentes** (separación/flocking implícita) — de ahí el slot `FlockSeparation(agent)` del manager.
- El `costField` se recalcula en hilos worker (JobHandle + `ScheduleBatchedJobs` en GameController::Update 0x4661DC).

`AStar` (dump.cs L302743) existe aparte — se usa en el MAPA MUNDIAL del barco (`ShipController.pathfinder`, 0x74) y no en la aldea.

## 5. Mundo: grid + islas + barco

- La aldea vive en un grid (workerPositions/thiefPositions/monsterPositions son `int[,]` en cada manager).
- **`ShipController`** (dump.cs L316694) — el mapa mundial de exploración:
```csharp
public const int unitSize = 5;  public const int mapSize = 250;
public const int tileSize = 50; public const int tileByTiny = 10;
int[,] costField;  WorldMapTile[,] tinyTiles;  WorldTileSaveData[] worldIslandStatus;
AStar pathfinder;   // navegación del barco tile a tile
ShipOnExpedition shipData;  // estado de la expedición actual
```
El mapa mundial es 50×50 tiles (250×250 unidades), cada tile 10 subtiles. El barco navega con A* sobre `costField` y visita islas: `TradeIslandUI`, `DungeonIslandUI`, `HomeIslandUI`, `QuestIslandUI` (los 4 tipos de isla).
- **`TradeRoute`** (dump.cs L315759): `{tile, city, buy, sell, buyQuantity, sellQuantity, givesMythicalStone, numberOfTrades}` — el comercio ahora tiene rutas persistentes con contador de intercambios, no ciudades estáticas como BF1.
- **`TradeManager`** (L308865): rutas + sistema de **Strangers** (`StrangerSpawn/StrangerLeaves/GiveResource/DenyResource/StrangerThankMessage`) — eventos de NPC errante con decisión moral.

## 6. Mazmorras: dungeon roguelike embebido

`DungeonController` (dump.cs L305094) + `DungeonPatternGenerator` (L305809) + `DungeonNavigator` (L305715):
- **Generación procedural de patrón** (`DunegonPatternData` [sic], `hasExistingPattern`, `themesString/themesBool` — temas por sala).
- `DungeonInfantryManager` + `DungeonMonsterManager` (¡sus propios `ExecuteActions`!) — la squad del jugador y los monstruos usan la MISMA arquitectura GoapAction pero con `GoapActionsDungeon {WaitForInput=0, MoveToTapPos=1, attack=2}` (dump.cs L303080).
- **Control por tap**: `DungeonNavigator` convierte el tap de pantalla en `tappedGrid` (Vector2Int) y mueve al jugador; `DungeonController.moveToTapKey / chaseAndAttackWorkersKey` — flow fields dedicados para la mazmorra.
- La mazmorra es un ICharacterManagerDungeons separado: `AIAgent` tiene `myDungeonManager` (0x10) Y `myManager` (0xC) — el mismo agente funciona en los dos mundos.

## 7. Stats RPG de agente — WorkerStats (dump.cs L303720)

```
walkSpeed, maxLevel, strength, agility, intelligence, expereience [sic], level,
maxStomachFill, currentStomachFill, maxEnergy, myEnergy, maxHealth, myHealth,
bleeding, pinned, poisoned, maxBuffDuration, immuneToSlow,
skillsLearned (List<Skills>), scared, happy
```
- **XP por acción completada**: `AIAgent::OnFinishAction(action, xpGain=1)` → `GainXP(xpGain)` (RVA 0x5B6D50). Trabajar = subir de nivel.
- `GetRequiredExperienceAtLevel(level)` @ RVA 0x1532708 = `(level*16 - level)*2` = **level × 30 XP**.
- `ApplyLevelUp(str, agi, int)` — el jugador reparte puntos (RPG).
- Buffs con duración (`bleeding/pinned/poisoned` floats + `UpdateBuffs()` del manager) y `ShowCrippled` (RVA 0x5B6284) — estados visibles de herida.
- `Skills`: `WorkerStats::HasSkill(Skills)` — comer habilidad 17 cambia el recurso que busca `EatFood` (RVA 0x450A50).

## 8. Guardado — WorkerData (dump.cs L315796)

Serializa TODO el agente: posición (prev/current X,Y), job, **isExecutingAction y currentActionType** (la partida se guarda a mitad de acción y se restaura), apariencia (isMale, hasHair, body/hair/upper/facialHair), stats (str/agi/int/xp), `learnedSkills`, stomach/energy/health, walkSpeed, buffs (bleeding/burning/poisoned), inventario (`carriedType, carryQuantity, hasItemInSlot[], itemInSlot[]`) y `assignedHomeId/assignedWorkshopId`.

## 9. Cómo se hizo este análisis
Igual que BF1 pero: ELF ARM32, capstone en modo ARM (no Thumb: los RVAs de script.json son pares), saltando lit pools con el desensamblador (`.word` marcados), y `interface-thunks` de il2cpp resueltos manualmente (slots según el orden de métodos de la interfaz en dump.cs).
