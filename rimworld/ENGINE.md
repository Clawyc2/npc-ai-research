# ENGINE.md — Arquitectura del engine de RimWorld Alpha 6 (0.6.532)

> **Fuente de verdad**: 1.465 archivos `.cs` decompilados con ILSpy de `Assembly-CSharp.dll` (Mono, sin ofuscar) en `rimworld-alpha6/csharp/`. Todo verificado leyendo el C# completo; cada afirmación lleva `archivo:línea`. Rutas relativas a `csharp/`.
> Contexto: Alpha 6 (2014). El RimWorld moderno (1.x) conserva esta misma base arquitectural (ThinkTree/Job/Toil/Reservas); lo que evolucionó es contenido y optimizaciones, no el esqueleto.

---

## 1. Mapa del código

```
csharp/
├── Verse/          (571 archivos) — EL ENGINE. Genérico, sin contenido de juego.
│   ├── AI/         (88 archivos) — Pensar (ThinkTree), actuar (Job/JobDriver/Toil),
│   │                              reservas, pathfinding A*, wander.
│   ├── Noise/      — ruido Perlin procedural (gen de mundo).
│   └── Sound/      — sistema de audio.
├── VerseBase/      (18 archivos) — IntVec3, Mathf, Rand, archivos RAW.
├── RimWorld/       (632 archivos) — EL JUEGO sobre Verse.
│   ├── Planet/     — gen de mundo.
│   └── SquadAI/    (35 archivos) — IA de GRUPO de enemigos (Brain/StateGraph/Triggers).
└── Properties/     — AssemblyInfo.
```

- **1.486 declaraciones** class/struct/enum en total (869 `public class|struct`) — `grep -c` sobre los 4 namespaces.
- Namespace raíz del motor: `Verse` (todo el AI es `Verse.AI`). El juego: `RimWorld` (WorkGivers, JobGivers de colonos, incidents, edificios). IA de escuadras: `RimWorld.SquadAI`.
- **Conteo del sistema de IA** (para dimensionar un clon):
  - 18 clases `ThinkNode*` (nodos del árbol de decisión; 11 en `Verse/AI/` + 7 en `RimWorld/`) — `find . -name "ThinkNode*.cs" | wc -l`.
  - 32 `JobGiver_*` (18 en `RimWorld/` + 14 en `Verse/AI/`).
  - 26 `WorkGiver_*` (escáneres de trabajo) — `ls RimWorld/ | grep -c WorkGiver`.
  - 41 `JobDriver_*` (11 en `Verse/AI/` + 30 en `RimWorld/`) — cada tipo de Job su driver.
  - 10 clases helper `Toils_*` (Goto, Haul, Reserve, Recipe, Jump, Combat, Interact, Effects, JobTransforms, General).
  - 44 `JobDef` referenciados en `RimWorld/JobDefOf.cs` (`grep -c "public static.*JobDef"`) — 44 verbos de acción distintos.
  - 7 tipos de reserva (`Verse/AI/ReservationType.cs:3-11`: Total, Store, Use, Sow, Interpersonal, Feed, Heal).
  - 10 estados mentales/job-condition: `JobCondition.cs:3-12` (Ongoing, Succeeded, Incompletable, PatherFailed, Errored, OptionalInterrupt, ForcedInterrupt) y `SanityState.cs:3-11` (Normal, DazedWander, GiveUpExit, Psychotic, PanicFlee).

## 2. El tick: qué corre cada frame y cada cuánto

Toda la simulación es **tick-based a 60 tps**. Un pawn ejecuta `Pawn.Tick()` CADA tick — `Verse/Pawn.cs:270-332` — y dentro llama en orden:

| Sistema | Frecuencia | Evidencia |
|---|---|---|
| `pather.PatherTick()` (movimiento) | cada tick | `Pawn.cs:279` |
| `jobs.JobTrackerTick()` (driver + re-think) | cada tick | `Pawn.cs:290` |
| `psychology.PsychologyTick()` | **cada 150 ticks**, con offset aleatorio por pawn | `RimWorld/Pawn_PsychologyTracker.cs:87` (`tickCount % 150 == tickOffset`), offset en `:17` |
| `food.FoodTick()` / `rest.RestTick()` (decay de necesidades) | cada tick (el decay ES per-tick: `0.004f/tick`) | `Pawn.cs:306,310`; `RimWorld/Pawn_FoodTracker.cs:33-36`; `RimWorld/StatusLevel_Food.cs:8` |
| `thinker.MindTick()` | **vacío en Alpha 6** | `Verse/AI/Pawn_Thinker.cs:22-24` |

El dato clave: `MindTick` está **vacío** (`Pawn_Thinker.cs:22-24`). El árbol de decisión NO se corre cada N ticks: se corre **solo cuando el job actual termina** (`Pawn_JobTracker.cs:46-49`: `if (curJob == null) TryFindAndStartJob()`). "Pensar" es un evento ligado al fin de acción, no un bucle. Ver `NPC_AI.md §7`.

Reparto de carga: el offset aleatorio de psychology (`Pawn_PsychologyTracker.cs:17`) y el `% 150` reparten los cálculos caros entre ticks — mismo patrón "staggering" que conviene copiar.

## 3. El mundo: grid plano + regiones + listas indexadas

- **Mapa = array plano de celdas**. Los índices se calculan `(z << log2gridSize) + x` (`Verse/AI/PathFinder.cs:179-180, 239`); el tamaño se redondea a potencia de 2 (`PowerOfTwoOverMapSize`, `PathFinder.cs:132`).
- **PathGrid**: coste por celda precalculado (`pathGrid` array, `PathFinder.cs:121, 163`) — caminar sobre arbustos/mobiliario cuesta más sin consultas en runtime.
- **Regiones** (`Verse/Region.cs`, `RegionGrid.cs`, `RegionTraverser.cs`): celdas contiguas caminables agrupadas (~12 celdas de lado; `JobGiver_Wander.cs:47-49` advierte que `wanderRadius > Region.GridSize (12)` rompe). La búsqueda de objetivos NO escanea el mapa: hace **BFS por regiones** (`RegionTraverser.BreadthFirstTraverse`, `RegionTraverser.cs:210-218`) y `GenClosest.ClosestThingReachable` la limita a **30 regiones** (`Verse/GenClosest.cs:31`).
- **ListerThings**: listas globales indexadas por `ThingRequestGroup` (comida, haulable, pawns...) — los WorkGivers iteran la lista del grupo, no el mapa (`RimWorld/WorkGiver_HaulGeneral.cs:14`, `RimWorld/FoodUtility.cs:41-47`).
- **ReachabilityCache** (`Verse/ReachabilityCache.cs`) + chequeo `CanReach` ANTES de lanzar el A* (`PathFinder.cs:156-159`) — las rutas imposibles se descartan baratas.

## 4. Pathfinding: A* puro con truco de estado

`Verse/AI/PathFinder.cs` — 438 líneas, un único método `FindPath`:

1. **Coste de arista** = ticks de movimiento (13 cardinal / 18 diagonal, `:45-47`) + `pathGrid[newLocIdx]` (`:357`) + coste de puertas (`:358-377`: puerta enemiga cerrada suma `pathParams.cost_lockedHostileDoor`; puerta amiga suma `PathCostToOpenNow`). El A* optimiza TIEMPO, no distancia.
2. **Heurística Manhattan ×10** (`:51, 386`) — admissible frente a coste mínimo 13/tick.
3. **Grid de nodos aplanado y SIN reallocación**: `PathFinderNodeFast` (struct con g/f/parentX/parentZ/status, `:9-20`) en array persistente (`calcGrid`, `:55`). Truco: `statusOpenValue += 2` por búsqueda (`:175-177`) — en vez de limpiar 250k celdas, "envejece" los estados. Cero GC por path.
4. **FastPriorityQueue** de ints indexados al grid (`:53, 141`).
5. **Límite de 100.000 nodos cerrados** (`:49, 231`) — corta y devuelve `NotFound`.
6. **Sin cortar esquinas en diagonales**: cada diagonal exige las dos ortogonales caminables (`:262-348`).
7. **PathMode.Touch**: la búsqueda termina al ser ADYACENTE al objetivo (`:217-230`) — no hay que pisar la celda del árbol que tumbas.

El pawn **sigue** el path con `Pawn_PathFollower`: avanza celda a celda con `ticksUntilMove` por celda (`Pawn_PathFollower.cs:137-147, 278-319`), recalcula solo si el destino se movió más de un umbral dependiente de distancia (0,5–10 celdas, `:376-384`) o si alguna de las **próximas 20 celdas** dejó de ser caminable (`:11, 385-391`), y abre/cierra puertas manualmente con stances de 50 ticks (`:240-258`).

## 5. Serialización y defs

- Todo el contenido (WorkGivers, ThinkTrees, Jobs, razas) son **Defs cargados de XML** (`DefDatabase`, `ThinkTreeDef` con `thinkRoot` + `insertTag`/`insertPriority`, `Verse/ThinkTreeDef.cs:5-23`). El árbol de decisión de cada raza es un **asset de datos**, no código: `RaceProperties.thinkTree` (`Verse/RaceProperties.cs:12`).
- Sistema de guardado: `Saveable` + `Scribe_*` (deep/values/collections) — todo pawn guarda `curJob` y `curDriver` con `curToilIndex` (`Verse/AI/JobDriver.cs:95-104`): los jobs **sobreviven al save/load en el paso exacto del toil**.

## 6. IA de grupo enemiga: RimWorld.SquadAI (capa aparte)

Los atacantes en grupo tienen un segundo cerebro POR ESCUADRA encima del think tree individual: `Brain` (`RimWorld/SquadAI/Brain.cs:11-241`) con `StateGraph` de estados (AssaultColony, Siege, Kidnap, Stage, Travel, PanicFlee, DefendSelf...), transiciones disparamdas por **Triggers** (`Trigger_TicksPassed`, `Trigger_FractionPawnsLost`, `Trigger_PawnHarmed`, `Trigger_ColonyDamageTaken`, `Trigger_Memo`...). El Brain asigna **deberes** (`MindState.duty`) a cada pawn y los redistribuye; cuando cambia de estado fuerza `EndCurrentJob(ForcedInterrupt)` en TODOS sus pawns (`Brain.cs:114-117`). El pawn individual consulta su duty vía `ThinkNode_Duty` (`RimWorld/ThinkNode_Duty.cs:12-29`). Detalle en `NPC_AI.md §8`.

## 7. Relación con el RimWorld moderno

Lo que ya está aquí y sigue idéntico en 1.x: ThinkTree por XML con insertTag, ThinkNode_Priority como primer-gana, JobGiver_WorkRoot→WorkGivers, Job con targets A/B/C + colas, JobDriver de Toils, ReservationManager, designaciones, mental breaks por mood, A* con grid de estado. Lo que NO existe aún en A6: **recreación/Joy** (no hay ningún `JoyGiver*`; llega en alphas posteriores), reservas por stack-count, ThinkNode caching (el `MindTick` vacío), WorkGivers en batches por región. La arquitectura es la misma base; A6 es la versión mínima y legible.
