# NPC_AI.md — El sistema de IA de RimWorld Alpha 6, verificado en C#

> **Fuente**: 1.465 `.cs` decompilados (ILSpy, Assembly-CSharp.dll Mono sin ofuscar) en `csharp/`. Lectura completa, estándar de los análisis previos (WorldBox `NPC_DESIGN_GUIDE.md`, Bonfire). Cada afirmación con `archivo:línea` relativos a `csharp/`.
> Audiencia: Luis, para NPCs de juegos vanilla JS/Canvas y Godot. Traducción a patrones robables en `LECCIONES.md`.

---

## 0. La idea en 10 líneas

RimWorld NO usa utility scoring, ni FSM de estados, ni GOAP. Usa una **cascada de prioridades en árbol, evaluada de arriba a abajo, que devuelve el PRIMER job disponible**:

1. Cada pawn tiene un **ThinkTree** (árbol de decisión) definido en XML por su raza (`RaceProperties.thinkTree`, `Verse/RaceProperties.cs:12`).
2. El árbol se evalúa **solo cuando el pawn no tiene job** (`Verse/AI/Pawn_JobTracker.cs:46-49`) — pensar es gratis mientras trabajas.
3. `ThinkNode_Priority` recorre sus hijos **en orden** y devuelve el primer `JobPackage` no nulo (`Verse/AI/ThinkNode_Priority.cs:5-17`). **El orden ES la prioridad** — no hay números, no hay scoring.
4. Las hojas son `JobGiver_*`: cada uno intenta fabricar UN `Job` ("ve a por esa comida", "tumba ese árbol").
5. Los colonos trabajan vía `JobGiver_WorkRoot`: recorre los tipos de trabajo **por prioridad del jugador (1-4)** y dentro de cada tipo los `WorkGiver_*` **escanean el mundo** (listas globales de cosas / celdas de zonas) buscando el objetivo más cercano convertible en job (`RimWorld/JobGiver_WorkRoot.cs:27-104`).
6. Un `Job` (44 tipos, `RimWorld/JobDefOf.cs`) es datos: objetivo A/B/C + parámetros (`Verse/AI/Job.cs:7-63`).
7. Cada Job tiene un `JobDriver` que lo ejecuta como **secuencia de Toils** (pasos atómicos: goto→coger→goto→soltar), con jump-conditions para bucles (`Verse/AI/JobDriver.cs:93, 188-240`).
8. Un **ReservationManager** global evita que dos pawns elijan el mismo objetivo: cada job reserva sus targets al empezar y **libera TODAS sus reservas al terminar** (`Verse/AI/Pawn_JobTracker.cs:138`, `Verse/AI/ReservationManager.cs:111-114`).
9. Las **interrupciones de emergencia** matan el job actual (`EndCurrentJob(ForcedInterrupt)`) — daño recibido, colapso mental, cambio de orden del escuadrón — y el árbol se re-evalúa en el MISMO tick.
10. Las necesidades (hambre/descanso) son nodos ALTO en el árbol: cuando cruzan umbral, su JobGiver devuelve job y le gana al trabajo. Si el mood cae bajo el umbral de break, el pawn **colapsa** (5 estados de locura) y su subárbol entero se sustituye (`RimWorld/PsychologyUtility.cs:33-66`).

Resultado: pawns que parecen tener voluntad propia ("tenía hambre y dejó de minar"), cero trabajo repetido entre colonos, y drama emergente (breaks) — todo con listas ordenadas y nulos.

---

## 1. La cadena COMPLETA de decisión de un colono

```
Pawn.Tick()  (cada tick)                              Verse/Pawn.cs:290
  └─ jobs.JobTrackerTick()                            Verse/AI/Pawn_JobTracker.cs:34
       ├─ ¿job vencido (maxDuration)? → Succeeded     :39-43
       ├─ curDriver.DriverTick()  (ejecuta el TOIL)   :44
       └─ si curJob == null:
            TryFindAndStartJob()                       :46-49 → :66
              ├─ thinker.ThinkNodeRoot.TryIssueJobPackage(pawn)   :82
              │    = RACE.thinkTree.thinkRoot          Verse/AI/Pawn_Thinker.cs:9
              │
              │  ▼ el árbol (XML; orden = prioridad):
              │  [cola del jugador]   JobGiver_JobQueue          Verse/AI/JobGiver_JobQueue.cs:7-12
              │  [emergencias]        ThinkNode_ConditionalBurning → JobGiver_ExtinguishSelf
              │  [satisfacer needs]   ThinkNode_SatisfyNeeds     RimWorld/ThinkNode_SatisfyNeeds.cs:23
              │       └─ JobGiver_GetFood / JobGiver_GetRest
              │  [trabajo EMERGENCIA] JobGiver_WorkRoot(onlyEmergencyWork=true)
              │  [trabajo normal]     JobGiver_WorkRoot(onlyEmergencyWork=false)  RimWorld/JobGiver_WorkRoot.cs:11
              │       └─ WorkGivers escanean mundo...
              │  [wander]             JobGiver_Wander*            Verse/AI/JobGiver_Wander.cs:19
              │
              └─ StartJob(job) → job.MakeDriver(pawn) → driver.StartJob()   :97 → Job.cs:168-171
```

- La estructura exacta del árbol del colono vive en XML de datos (no está en el DLL), pero el C# la revela: `JobGiver_WorkRoot` tiene el flag `onlyEmergencyWork` (`RimWorld/JobGiver_WorkRoot.cs:11`) que filtra `WorkTypeDef.emergency` (`:31, 45-53`) — el árbol instancia el nodo de trabajo dos veces: primero solo emergencias, luego el resto. Las clases `ThinkNode_ConditionalSanityState` (`Verse/AI/ThinkNode_ConditionalSanityState.cs:3-15`), `ThinkNode_Duty` (`RimWorld/ThinkNode_Duty.cs:8-29`) y `ThinkNode_ConditionalColonist/Prisoner/NotDrafted/Burning` (`ls RimWorld/ | grep ThinkNode`) son los gates del resto del árbol.
- `MindState` (`Verse/AI/MindState.cs:5-133`) es la pizarra del cerebro: `duty`, `enemyTarget`, `closeThreat`, `lastCloseThreatHarmTime`, `sanityState`, `lastJobGiver`, `lastGivenWorkType`, `lastJobTag`.

### Los nodos del árbol (los 18, todos leídos)

| Nodo | Qué hace | Evidencia |
|---|---|---|
| `ThinkNode` (abstracto) | `subNodes` + `TryIssueJobPackage(Pawn)→JobPackage` | `Verse/AI/ThinkNode.cs:5-24` |
| `ThinkNode_Priority` | primer hijo que devuelva algo gana | `ThinkNode_Priority.cs:5-17` |
| `ThinkNode_JobGiver` | hoja terminal: `TryGiveTerminalJob→Job` | `ThinkNode_JobGiver.cs:3-16` |
| `ThinkNode_Random` | elige un hijo al azar | `Verse/AI/ThinkNode_Random.cs` |
| `ThinkNode_Conditional*` (9 variantes) | gate: SanityState / Burning / Colonist / Prisoner / HasSquadBrain / NotDrafted / NoTarget / HasFallbackLocation / ConditionalFunc | `ls Verse/AI/ RimWorld/ \| grep ThinkNode_Conditional` |
| `ThinkNode_Subtree` | invoca otro árbol inline (`treeDef.thinkRoot`) | `ThinkNode_Subtree.cs:7-11` |
| `ThinkNode_SubtreesByTag` | **inyección por tag**: recopila TODOS los ThinkTreeDefs con `insertTag == tag`, los ordena por `insertPriority` DESC y los prueba en ese orden | `ThinkNode_SubtreesByTag.cs:13-36` |
| `ThinkNode_Tagger` | marca `MindState.lastJobTag` (p.ej. `Idle`) — es lo que hace que el juego SEPA quién está idle | `ThinkNode_Tagger.cs:7-15` |
| `ThinkNode_Duty` | despacha al subárbol del duty actual del escuadrón | `RimWorld/ThinkNode_Duty.cs:12-29` |

**El truco `insertTag`** es el sistema de mods de RimWorld: un árbol puede declarar "inserta aquí árboles con tag X" y cualquier XML nuevo (mod) se cuela por prioridad (`ThinkNode_SubtreesByTag.cs:15-26`). Separación total código/datos.

### JobGivers (hojas) — catálogo por rol

- **Necesidades**: `JobGiver_GetFood` (`RimWorld/JobGiver_GetFood.cs:8-41` — si el dispensador no tiene tolva, devuelve job de LLENAR la tolva en vez de comer: `:26-32`), `JobGiver_GetRest` (`RimWorld/JobGiver_GetRest.cs:8-25` — busca cama, la reclama, o duerme en el suelo si Exhausted).
- **Emergencias**: `JobGiver_ExtinguishSelf` (10% de probabilidad por think si arde: `RimWorld/JobGiver_ExtinguishSelf.cs:12-18`), `JobGiver_FightFiresNearPoint`, `JobGiver_EmergencyHeal` (vía WorkGiver), `JobGiver_SelfDefense` (§6).
- **Combate IA**: `JobGiver_AIFightBase` y familia (`AIAttackTarget/AIBuffAllies/AIDefendPoint/AITrashBuildings`), `JobGiver_Kidnap`, `JobGiver_PrisonerEscape`, `JobGiver_PanicFlee`.
- **Locura**: `JobGiver_Psychotic` (§5).
- **Ocio/patrón**: `JobGiver_Wander` + 5 variantes (Anywhere/CurrentRoom/Herd/NearDutyLocation/NearFallbackLocation/Colony).
- **Órdenes**: `JobGiver_Orders`, `JobGiver_JobQueue` (cola del jugador).

## 2. JobGiver_WorkRoot: cómo decide QUÉ trabajo hacer

`RimWorld/JobGiver_WorkRoot.cs:27-104` — el corazón económico del juego, línea a línea:

1. **Construye su lista de WorkGivers una vez** al cargar (`ResolveReferences`, `:17-25`): instancia cada `WorkGiverDef.giverClass` ordenada por `priorityInType` DESC.
2. `TryGiveTerminalJob`: recorre `pawn.workSettings.ActiveWorkTypesByPriority` (`:29`) — los WorkTypeDefs ordenados por **prioridad del jugador (1-4)** y desempate por `naturalPriority` del def (`RimWorld/Pawn_WorkSettings.cs:21-33`).
3. Filtro de emergencia: en el nodo `onlyEmergencyWork=true` solo pasan los tipos `emergency` (y los `mixedEmergency`); en el normal, al revés (`:31`, `Verse/WorkTypeDef.cs:24-43`).
4. Por cada tipo, recorre sus WorkGivers en orden de `priorityInType`:
   - `scanThings`: **búsqueda espacial acotada** — `GenClosest.ClosestThingReachable(pawn.Position, PotentialWorkThingRequest, PathMode, RegionTraverseParameters.For(pawn), 9999f, validator)` (`:60-70`) que internamente hace BFS por regiones con **máximo 30 regiones** (`Verse/GenClosest.cs:31`). El validator ejecuta la creación real del job como test: `giver.StartingJobForOn(pawn, t) != null` (`:62`).
   - `scanCells`: itera `PotentialWorkLocsGlobal` (celdas de zonas/edificios) y se queda la MÁS CERCANA por distancia² (`:71-85`).
   - **Early-exit por categoría**: si ya hay target válido y el siguiente giver es de `priorityInType` distinto (más bajo), corta (`:54-57`). Ahorra escaneos.
   - Cada giver va envuelto en try/catch que loguea y sigue (`:58, 88-91`) — un WorkGiver con bug no tumba la IA.
5. Si encontró target: `StartingJobForOn(pawn, thing)` y el job sale con `MindState.lastGivenWorkType = item` (`:93-101`).

**WorkGiver base** (`RimWorld/WorkGiver.cs:7-39`): dos modos de escaneo (`PotentialWorkThingsGlobal` + `PotentialWorkThingRequest` para cosas; `PotentialWorkLocsGlobal` para celdas) y dos constructores de job (`StartingJobForOn(pawn, Thing)` / `StartingJobOn(pawn, IntVec3)`). `WorkGiverDef` (`Verse/WorkGiverDef.cs:6-24`) define: `workType`, `priorityInType`, `scanThings`, `scanCells`, `forceNoEmergency`.

Ejemplos canónicos:

- `WorkGiver_HaulGeneral` (`RimWorld/WorkGiver_HaulGeneral.cs:10-36`): candidatos = grupo global `HaulableAlways` + cosas con designación `Haul` + cosas mal ubicadas en stockpiles. El job real se valida en `GenHaulAI.PawnCanAutomaticallyHaul` (`Verse/AI/GenHaulAI.cs:7-37`): haulable → no prohibida → designada o fuera de sitio → **`CanReserveAndReach`** → no en celda de prisioneros → no ardiendo.
- `WorkGiver_GrowerSow` (`RimWorld/WorkGiver_GrowerSow.cs:9-32`): `scanCells` — celdas de zonas de cultivo y macetas; en cada celda (`:41-86`): si hay planta equivocada → job `CutPlant`; si hay bloqueador haulable → job de apartarlo (`GenHaulAI.cs:88-111`); si está libre y `pawn.CanReserve(sq, Sow)` → job `Sow` con `plantDefToSow`.

## 3. Job → JobDriver → Toils: la ejecución

### Job (los datos)

`Verse/AI/Job.cs:7-211`. Un Job es **puramente datos**: `def`, `targetA/B/C` (con colas `targetQueueA/B` para multi-objetivo), `maxDuration` (deadline absoluto: `TimeLimit` setter suma `tickCount`, `:57-63`), `maxNumMeleeAttacks`, `moveSpeed`, `maxNumToCarry`, `haulMode`, `bill`, `playerForced`, `plantDefToSow`, `verbToUse`. Se instancia con `MakeDriver` (`:168-171`, `Activator.CreateInstance(def.driverClass)`) y se compara con `JobIsSameAs` (`:173-184`). Guarda `InterruptOnDamage` (`:186-205`): interrumpe solo si `harmsHealth && !playerForced && def.canInterruptOnDamage && dinfo.Def.interruptJobs`.

### JobDriver (el intérprete)

`Verse/AI/JobDriver.cs:7-281`. El driver es un **intérprete de una lista de toils** con índice:

- `MakeNewToils()` (abstracto, `:93`) — cada driver es un `IEnumerable<Toil>` con `yield return`.
- `DriverTick()` (`:135-186`), cada tick: **evalúa TODAS las fail-conditions del toil actual + las globales del driver** (`:141-149`); según `curToilCompleteMode` avanza por Delay (contador `ticksLeftThisToil`), `FinishedBusy` (espera a que el pawn no esté en animación), `Instant` (avanza al instante en cascada, `:208-211`) o `PatherArrival` (lo empuja `Notify_PatherArrived`, `:242-248`); luego ejecuta `preTickActions` y `tickAction`.
- `BeginNextToil` (`:188-212`): cleanup del anterior, índice++, corre `initAction`; si termina el último toil → `EndJobWith(Succeeded)` (`:196-199`).
- **Saltos**: `SetNextToil(to)` / `JumpToToil(to)` (`:226-240`) — los toils forman un grafo, no solo lista.
- Guardas anti-congelamiento: un toil `Instant` que lleva >300 ticks se rompe a la fuerza (`:163-168`); excepciones en tick → `JobCondition.Errored` (`:181-185`).

### Toil (el paso atómico)

`Verse/AI/Toil.cs:6-70`: `initAction`, `tickAction`, `endConditions` (Func<JobCondition>), `preTickActions`, `finishActions` (cleanup SIEMPRE, incluso al fallar — `:26-36`), `damageTakenAction`, `defaultCompleteMode`, `defaultDuration`. Extensiones fluent en `ToilFailConditions.cs`: `FailOnDestroyed` (`:20`), `FailOnDespawned` (`:26`), `FailOnForbidden` (`:52`), `FailOnThingMissingDesignation` (`:80`), `FailOnBurningImmobile` (`:86`).

Librería de toils reutilizables (10 helpers `Toils_*`): `Toils_Goto.GotoThing(ind, pathMode)` (`Toils_Goto.cs:9-20`, completa al llegar), `Toils_Reserve.Reserve/ReserveQueue/Unreserve` (`Toils_Reserve.cs:5-46`), `Toils_Haul` (StartCarryThing, DepositHauledThingInContainer, jumps de cola), `Toils_Recipe.DoRecipeWork`, `Toils_Jump`, `Toils_General.Wait(ticks)` (`Toils_General.cs:5-15`)...

### Ejemplo completo: "llevar piedra al blueprint" (12 toils)

`Verse/AI/JobDriver_HaulToContainer.cs:20-39` — léase como receta:

```csharp
this.FailOnDestroyed(TargetIndex.A);        // falla si la cosa se destruye
this.FailOnForbidden(TargetIndex.A);        // falla si la prohibes a mitad
this.FailOnDestroyed(TargetIndex.B);
Toils_Reserve.Reserve(TargetIndex.A, Total);         // reserva el recurso
Toils_Reserve.ReserveQueue(TargetIndex.A, Total);    // y toda su cola
Toils_Reserve.Reserve(TargetIndex.B, Total);         // y el contenedor
Toils_Goto.GotoThing(A, ClosestTouch);       // ve a por él
Toils_Haul.StartCarryThing(A);               // cógelo
Toils_Haul.JumpWithNextTargetInQueue(...)    // ¿hay más del mismo tipo? bucle
Toils_Haul.CarryHauledThingToContainer();    // llévalo
Toils_Goto.GetOutOfBlueprint(...)            // no te quedes dentro del frame
Toils_Construct.MakeFrameFromBlueprintIfNecessary(B);
Toils_Haul.DepositHauledThingInContainer(B); // suéltalo
Toils_Haul.JumpToCarryToNextContainerIfPossible(...); // ¿otro contenedor? bucle
```

Y el más complejo, `JobDriver_DoBill` (cocinar en mesa, `Verse/AI/JobDriver_DoBill.cs:24-73`): fail-conditions globales (bill borrado, mesa no usable `:28-42`), reserva de mesa (Use) + cola de ingredientes (Total), bucle extract-queue→goto→carry (`:45-51`), goto mesa, soltar ingredientes en la celda libre (`:53-54`), **jump de vuelta** mientras queden ingredientes (`:55`), `DoRecipeWork` (ticks de cocción), terminar receta, reservar celda de salida y llevar el producto a almacén (`:56-61`).

**La clave de diseño**: los drivers son RECETAS declarativas de pasos reutilizables; el mundo cambia (destruyen la cosa, prohibes la celda, se borra la designación) y las fail-conditions matan el job en ≤1 tick. La IA no re-planifica: falla rápido y vuelve a pensar.

## 4. Reservas: cómo dos pawns no hacen lo mismo

`Verse/AI/ReservationManager.cs` — brutal en su simplicidad:

- Estado: **una lista plana** de `ThingReservation { reserver, type, target }` (`:11`, `Verse/AI/ThingReservation.cs`).
- `CanReserve(pawn, target, type)` (`:42-58`): lineal; si existe reserva del mismo target+type y **facción compatible** (`:48`) → solo `true` si el reserver es él mismo (`:50-53`).
- `TryReserve` (`:60-78`): si ya es tuya, idempotente `true` (`:62-65`); si conflicto → `Log.Error` + `false` (los bugs de reservas son RUIDOSOS a propósito: `:71-75`).
- `Release` / `ReleaseAllForTarget(thing)` / **`ReleaseAllClaimedBy(pawn)`** (`:80-114`).
- 7 tipos de reserva (`ReservationType.cs:3-11`): `Total` (exclusivo), `Store` (celda de soltar), `Use` (mesa/cama), `Sow` (celda de siembra), `Interpersonal`, `Feed`, `Heal`. Una misma cosa puede estar reservada para USO por uno y para ALIMENTACIÓN por otro — el tipo desambigua.

**El contrato que lo hace robusto**: `Pawn_JobTracker.EndCurrentJob` SIEMPRE llama `Find.Reservations.ReleaseAllClaimedBy(pawn)` (`Pawn_JobTracker.cs:138`) pase lo que pase (éxito, fallo, interrupción, excepción). Reservas sin dueño = imposible salvo bug, y el bug se loguea como error. Adquisición: en el job-issuing (`GenHaulAI.cs:22 CanReserveAndReach`, `RimWorld/FoodUtility.cs:36`) y en el primer toil (`Toils_Reserve.cs:10-13`, que aborta el job si no pudo).

Extra: `PawnDestinationManager` reserva hasta las **celdas de wander** para que dos pawns no vayan a la misma (`Verse/AI/JobGiver_Wander.cs:37, 138`).

## 5. Needs y el colapso mental

### Hambre — `RimWorld/StatusLevel_Food.cs`

- Nivel 0-100 (`StatusLevel.cs:11-31`); humanoides nacen a 80 (`StatusLevel_Food.cs:61-64`).
- Caída **por tick**: `0.004 × hungerRate`, con freno progresivo — Hungry ×0.5, UrgentlyHungry ×0.25, Starving ×0.15 (`:47-54`). El hambre se ralentiza sola: emergencia sin espiral.
- Umbrales (`:26-45`): `FoodLevelWantEat` = 30 (humano) / 70 (animal) (`Verse/RaceProperties.cs:86-96`); Urgently por debajo de ×0.667.
- `ShouldTrySatisfy` = `CurHungerLevel >= Hungry` (`:18`) — **así entra en el árbol**.
- Inanición: 2 de daño cada 1.000 ticks (`:10-12, 80-89`).

### Descanso — `RimWorld/StatusLevel_Rest.cs`

- Caída 0.0026/tick descansado, ×0.5/×0.25/×0.15 por cansancio (`:51-58`).
- Umbrales: Tired <30, VeryTired <20, Exhausted <0.01 (`:31-48`).
- `ShouldTrySatisfy` (`:19-29`) es **dual**: de noche (luz <0.1) duerme si está por debajo de 70 — aunque no esté cansado; de día solo si VeryTired. **El ciclo día/noche modula el umbral, no un timer.**
- Recupera 0.0125 × efectividad de la cama por tick dormido (`:9, 97-104`).

### Cómo interrumpen el trabajo — `RimWorld/ThinkNode_SatisfyNeeds.cs:23-67`

No hay "interrupt de hambre": el nodo SatisfyNeeds está **encima** del nodo de trabajo en el árbol, así que solo puede ganarle cuando devuelve job. Y devuelve job solo si `ShouldTrySatisfy`. Además **ordena las necesidades por nivel real**: si el descanso está peor que el hambre, lo prueba primero (`:30-40`). Veto de escuadrón: `maxDistToSquadFlag` — un soldado en formación no abandona la formación por comida más allá de X (`:56-63`).

### Mood → mental break (el "colapso")

- `StatusLevel_Mood` (`RimWorld/StatusLevel_Mood.cs`): target = 50 + Σ pensamientos (`:21-32`), el mood persigue el target a 0.00025/tick (`:34, 42-45`) — los pensamientos tardan en "asentarse".
- Umbral de break: **10 + traits**, clamp 0-50 (`RimWorld/Pawn_PsychologyTracker.cs:33-41`). `MentalBreakImminent` = mood < umbral con cordura normal (`:47`); "approaching" = umbral+10 (`:43`).
- La tirada: cada 150 ticks (con offset por pawn, `:87`), si Imminent → **12,5% de probabilidad** de break (`:95-98`). No es determinista: tensión con aviso previo (la alerta UI `Alert_MentalBreakImminent.cs:24-37` es `AlertPriority.Critical`, `:39-43`).
- Break (`RimWorld/PsychologyUtility.cs:33-66`): sortea 1 de 3 — **Psychotic** (rampage), **GiveUpExit** (abandona el mapa), **DazedWander** (deambula aturdido; prisioneros siempre GiveUpExit, `:14-17`). Efectos: undraft (`:59-62`), `MindState.Sanity = state`, `EndCurrentJob(ForcedInterrupt)` (`:63-64`), notifica al squad brain (`:65`).
- La cordura reenvía el ÁRBOL entero: `ThinkNode_ConditionalSanityState` (`Verse/AI/ThinkNode_ConditionalSanityState.cs:7-14`) solo deja pasar el subárbol si `Sanity == sanityState`. Un Psychotic ejecuta `JobGiver_Psychotic`: 50% Wait(90) / 50% melee contra el pawn válido más cercano (≤15 celdas, 1 ataque, chase 420-900 ticks, `RimWorld/JobGiver_Psychotic.cs:19-54`). `MindState.IsAggressive` incluye `Sanity==Psychotic` (`MindState.cs:27-45`).
- Sanity adicional: `PanicFlee` por daño (§6), recuperable vía `MindState.Reset()` (`MindState.cs:92-102`).

> Nota honesta: **no hay recreación (Joy) en Alpha 6** — ni `JoyGiver*` ni `StatusLevel_Joy` existen (`ls RimWorld/ | grep -i joy` → vacío). El mood solo baja por pensamientos negativos. El sistema de recreación llega en alphas posteriores; la arquitectura (otro StatusLevel con su JobGiver) ya está preparada para él.

## 6. Interrupciones de emergencia (las 危急)

Cinco vías verificadas, todas terminan en `EndCurrentJob(...)` y re-think en el mismo tick (`Pawn_JobTracker.cs:126-151` → `Notify_JobEnded:153-163`):

1. **Daño cuerpo a cuerpo** — `RimWorld/Verb_MeleeAttack.cs:148-158`: al golpear, la VÍCTIMA recibe `MindState.closeThreat = atacante` + `lastCloseThreatHarmTime`, y si `curJob.InterruptOnDamage(dinfo)` y no está drafted → `EndCurrentJob(ForcedInterrupt)` **en el golpe**. El siguiente think encuentra arriba `JobGiver_SelfDefense` (`RimWorld/JobGiver_SelfDefense.cs:14-34`): ataca al closeThreat si está a ≤3 celdas, con LOS, y le dañaron hace <400 ticks (`:21`); job de 1 solo ataque con TimeLimit 200 (`:30-33`).
2. **Daño genérico** — `Verse/Pawn.cs:341-345` `ApplyDamage` → `jobs.Notify_DamageTaken` → `JobDriver.Notify_DamageTaken` (`JobDriver.cs:250-260`): `damageTakenAction` del toil + `InterruptOnDamage` → `JobCondition.OptionalInterrupt`.
3. **Break mental** — §5: `ForcedInterrupt` + cambio de subárbol.
4. **Prioridad de trabajo a 0 / deshabilitada** — el jugador baja la prioridad del trabajo que un pawn está haciendo → `Pawn_WorkSettings.SetPriority:96` → `MindState.Notify_WorkPriorityDisabled` (`MindState.cs:121-127`) → `ForcedInterrupt` si ese era su trabajo actual.
5. **Squad brain cambia de estado** — `Brain.GotoState` (`RimWorld/SquadAI/Brain.cs:95-118`): recalcula deberies y fuerza `EndCurrentJob(ForcedInterrupt)` en TODOS sus pawns (`:114-117`).

Además, **hard timeouts**: todo job tiene `maxDuration` (por defecto `int.MaxValue`, `Job.cs:27`); `JobTrackerTick` lo comprueba cada tick y lo cierra como Succeeded (`Pawn_JobTracker.cs:39-43`). Los givers de emergencia se auto-limitan: `JobGiver_Psychotic.TimeLimit = Rand.Range(420,900)` (`:50`), `JobGiver_SelfDefense.TimeLimit = 200` (`:32`).

## 7. Pathfinding y desempeño

(Completo en `ENGINE.md §3-4`; aquí lo que afecta a la IA.)

- **A\* por pawn, on-demand**: `Pawn_PathFollower.StartPath` → `PathFinder.FindPath` (`Verse/AI/Pawn_PathFollower.cs:92-128, 333-345`). Costes en ticks de movimiento + coste de celda + puertas (`PathFinder.cs:349-377`); heurística Manhattan×10 (`:386`); límite 100.000 nodos (`:231`); grid aplanado persistente con el truco `statusOpenValue += 2` para no limpiar (`:175-177`); PathMode.Touch termina adyacente (`:217-230`).
- **Re-path condicional**: solo si el destino se movió > umbral (0,5–10 celdas según distancia) o si las próximas 20 celdas del path dejaron de ser caminables (`Pawn_PathFollower.cs:370-393`). Moverse cuesta `ticksUntilMove` por celda con cap 450 (`:278-319`).
- **Buscar objetivos NO es escanear el mapa**: BFS por regiones con máximo 30 (`GenClosest.cs:31` → `RegionTraverser.cs:127-170`), sobre listas globales indexadas (`WorkGiver_HaulGeneral.cs:14`, `FoodUtility.cs:41-47`). Chequeo `CanReach` previo barato (`PathFinder.cs:156-159`).
- **El pawn piensa solo al quedarse sin job** (`Pawn_JobTracker.cs:46-49`); `MindTick` vacío (`Pawn_Thinker.cs:22-24`). Tras un éxito se inyecta un `Wait(1)` (`:153-158`) para no pensar dos veces en el mismo tick. Anti-thrash: 10 jobs en un tick o 10 en 10 ticks → job de recuperación Wait(300) con log de error (`:50-63, 91-94, 102-107`); `PatherFailed/Errored` → Wait(250) de backoff (`:143-146`).
- **Psicología cada 150 ticks con offset** (`Pawn_PsychologyTracker.cs:87`); comida/descanso per-tick pero es una resta y un compare (`StatusLevel_Food.cs:79`).
- **Wander barato**: 50 intentos aleatorios en radio + 50 en radio×0.4 + fallback a las celdas de la región actual (`JobGiver_Wander.cs:61-108`), con vetos: celda reservada, coste percibido >20, misma región (≤21 regiones), terreno `avoidWander` (`:111-180`). Alternando Wait/GoTo (`:19-41`).
- **ThinkNode caching: NO existe en A6** (ningún campo de caché en `ThinkNode.cs`; no hay `ThinkNode_Priority` con `minEvalInterval`). Es la optimización más famosa del RimWorld moderno y aquí se demuestra que NO hace falta para decenas de pawns: basta pensar-solo-al-terminar.

## 8. SquadAI: el segundo cerebro (enemigos en grupo)

Los atacantes no usan el árbol del colono: `BrainMaker` crea un `Brain` POR ESCUADRA con un `StateGraph` (`RimWorld/SquadAI/Brain.cs:11-24`, `GraphMaker.cs`, `StateGraph.cs`). Estados: `State_Stage` (esperar), `State_AssaultColony`, `State_Siege` (¡montan morteros: `SiegeBlueprintPlacer.cs`!), `State_Kidnap`, `State_Travel`, `State_PanicFlee`, `State_DefendSelf/DefendPoint`, `State_HuntEnemies`, `State_ExitMap*`.

- Tick: `Brain.SquadBrainTick()` → `StateTick` + chequeo de transiciones con señal `ForTick` (`Brain.cs:120-125`).
- Señales asíncronas: `Notify_PawnLost` (`:191-211`, cuenta `numPawnsLostViolently`), `Notify_PawnTookDamage` (`:213-220`), `ReceiveMemo` (`:186-189`). Transiciones = `Trigger_*` (p.ej. `Trigger_FractionPawnsLost`, `Trigger_TicksPassed`, `Trigger_ColonyDamageTaken`, `Trigger_KidnapVictimsPresent`).
- El Brain **no micro-gestiona**: asigna un `PawnDuty` a cada pawn (`curState.UpdateAllDuties`, `:91, 113`) y el pawn individual lo interpreta en su propio árbol vía `ThinkNode_Duty` (`RimWorld/ThinkNode_Duty.cs:12-29`), que despacha al subárbol del tipo de duty (Defend, Assault, Travel, Wander...). Dos capas limpias: táctica individual (ThinkTree) / estrategia de grupo (Brain).

## 9. Designaciones: la intención del jugador como jobs

`Verse/DesignationManager.cs` — lista planas de `Designation {def, target}` (`:7`), API `DesignationOn(thing, def)` / `DesignationAt(cell, def)` (`:38-70`), deduplicación al añadir (`:22-36`), `RemoveAllDesignationsOn` (`:113-116`).

Flujo verificado: el jugador marca "Tumbar" → designación `Deconstruct` sobre la pared → `WorkGiver_Deconstruct` la encuentra en su escaneo → job `Deconstruct` → el driver la ejecuta con `FailOnThingMissingDesignation` (`ToilFailConditions.cs:80-84`) → `Toils_General.RemoveDesignationsOnThing` al terminar (`Toils_General.cs:17-25`). Si el jugador CANCELA la designación, el job muere en el siguiente tick. **El mismo mecanismo vale para Haul, Mine, CutPlant, Hunt** (`WorkGiver_HaulGeneral.cs:18-24`). "Zona de cultivo" funciona igual pero como celdas escaneadas (`WorkGiver_GrowerSow.cs:24-30`).

## 10. Qué CREÍA la gente vs lo que hay

| Mito | Realidad (evidencia) |
|---|---|
| "RimWorld usa utility AI" | No. ThinkNode_Priority = primer-gana en orden (`ThinkNode_Priority.cs:5-17`). Cero scoring, cero pesos. |
| "El pawn piensa cada X ticks" | Piensa SOLO al terminar job (`Pawn_JobTracker.cs:46-49`); MindTick vacío (`Pawn_Thinker.cs:22-24`). |
| "Las prioridades del WorkTab son números mágicos" | Son 1-4, orden estable del `Dictionary` + `naturalPriority` de desempate (`Pawn_WorkSettings.cs:21-33`). Si el jugador desactiva el modo manual, todo pasa a prioridad 1 (`:107-111`). |
| "Las reservas son complejas" | Una lista y tres bucles lineales (`ReservationManager.cs:11, 42-58`), con el contrato release-all-on-job-end (`Pawn_JobTracker.cs:138`). |
| "Los colonos se coordinan entre sí" | No se coordinan: se EXCLUYEN (reservas) y compiten por prioridad. La única coordinación real es del enemigo (SquadAI Brain). |
| "El mental break es por hambre" | Es por MOOD (pensamientos), no por needs; hambre/descanso solo aportan pensamientos negativos que bajan mood (`StatusLevel_Mood.cs:21-32`). |

## 11. Coste de replicar (JS vanilla / Godot)

- Núcleo (ThinkTree + JobGivers + Job + Toils + reservas + needs): **~2-3 semanas**. Es todo listas, nulos y funciones cortas; el código A6 lo demuestra (JobGiver_WorkRoot: 113 líneas; ReservationManager: 176; JobDriver_HaulToContainer: 40).
- A* con grid de estado + regiones: **~1 semana** más (o BFS por región y te sobra para mapas 200×200 con <100 pawns).
- SquadAI (Brain/Triggers): **~3-4 días** encima — es un mini-FSM de grupo.
- NO copiar de momento: threading (A6 ni lo usa), Joy (no existe aún), ThinkNode caching (innecesario hasta cientos de pawns).
