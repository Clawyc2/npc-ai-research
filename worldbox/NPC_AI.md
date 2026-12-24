# WorldBox — IA de NPCs (el análisis principal)

> Objetivo de Luis: cómo implementan la IA de los NPCs de WorldBox para inspirar juegos propios (NEM y futuros).
> Todo lo citado abajo proviene de ficheros extraídos reales: `decompiled/il2cpp/dump.cs` (Android 0.22.21), `scripts/pseudo/*.cs` (IL decodificada de PC v0.51.2) y `stringliteral.json`.

## TL;DR — el diseño en 8 líneas

1. **No hay FSM ni árboles de decisión "puros": es un motor genérico jerárquico `Job → Task → Action` con condiciones por tarea**, instanciado a 3 niveles de la simulación (Actor, City, Kingdom) con la MISMA clase genérica.
2. Las **acciones (~194 clases `Beh*` en Android 0.22.21; 228 en PC 0.51.2) son atómicas y reutilizables** (encuentra tile, ve a tile, ataca target, espera, reproduce, construye...). Un task = secuencia ordenada de acciones. Un job = lista de tasks candidatos + condiciones por task.
3. **Es utility-flavored, no BT clásico**: el motor selecciona la siguiente tarea chequeando condiciones (`Cond*` → bool) y avanzando secuencialmente (o aleatorio si `job.random`), con `BehResult` de 8 valores controlando el flujo.
4. **Data-driven en los extremos**: qué jobs puede tener cada criatura vive en el asset de la criatura (`ActorAsset.job[]`, `job_citizen[]`, `job_baby[]`...); el contenido de cada task se construye EN CÓDIGO en `initTasks*()` (no son ScriptableObjects).
5. **El "cerebro" por actor es un objeto plano de ~13 campos** (`ai`, tipo `AiSystem`5`): job actual, task actual, action actual, índices, timer, delegados. Sin planner, sin mundo interno del NPC.
6. **Aggro/memoria**: HashSet<long> `_aggression_targets` (quiénes me atacaron) + `attackedBy` + target actual. Escaneo de enemigos con **timeout aleatorio** (`_timeout_targets = rand(0,1)*0.1s`) y checks "same island" + "isAllowedToLookForEnemies".
7. **Performance = jobs por lotes + random tick skips**: actores en `BatchActors` con 17 contenedores por categoría; pipeline `pre → PARALELO → post` (`Parallel.ForEach` si `Config.parallel_jobs_updater`), y cada job **salta ticks aleatoriamente** (`random_tick_skips = randomInt(...)`).
8. **Pathfinding A\* en grid de tiles + path jerárquico por regiones** (`current_path` local + `current_path_global` de `MapRegion`, `regionPathFinder`, "split path").

---

## 1. El motor genérico: `AiSystem<TSimObject, TJob, TTask, TAction, TCondition>`

Fuente: `dump.cs` líneas 51745-52434 (Android, ofuscado como `dcbbbeddbbdeecbeddeceed`); en PC v0.51.2 se llama `AiSystem`5` (IL completa decodificada en `scripts/pseudo/AiSystem_engine.cs`).

**Estado por agente** (campos, nombres limpios de PC):
```
jobs_library, task_library       // librerías globales compartidas (AssetLibrary<T>)
_single_actions                  // tareas de fondo con timer propio (updateSingleTasks)
job, task, action                // posición actual en la jerarquía
task_index, action_index, restarts
_random_tasks[]                  // índices barajados cuando job.random
_timestamp_task_start            // cuánto lleva en la task actual
ai_object                        // referencia al Actor/City/Kingdom dueño
next_job_delegate                // GetNextJobID: cómo se elige el siguiente job
clear_action_delegate, _task_switch_action   // hooks de eventos
_scheduled_task_id               // task forzada externamente (scheduleTask)
```

**Tres instancias del mismo motor** (una por nivel de simulación):
- `AiSystemActor : AiSystem`5<Actor, ActorJob, BehaviourTaskActor, BehaviourActionActor, BehaviourActorCondition>` (dump.cs L51260)
- `AiSystemCity : AiSystem`5<City, JobCityAsset, BehaviourTaskCity, BehaviourActionCity, BehaviourCityCondition>`
- `AiSystemKingdom : AiSystem`5<Kingdom, KingdomJob, BehaviourTaskKingdom, BehaviourActionKingdom, BehaviourKingdomCondition>`

Cada agente tiene el suyo: `ActorBase.ai` (offset 0x2C8, dump.cs L21480+92: `internal ddbecdedcedddbddbebcceb ai`).

### El tick: `run()` (IL 118 instrs, `scripts/pseudo/AiSystem_engine.cs`)
```
run():
  si no hay task → updateNewBehJob()          // elegir job+task
  si task vacía/terminada → setTaskBehFinished()
  action = task.list[action_index]
  result = action.startExecute(ai_object)     // con perf counters si Bench.bench_ai_enabled
  switch (result):                            // BehResult
    Continue  → action_index++ (siguiente acción)
    ...
  al terminar la task → action_index = -1, task = null → siguiente run() re-decide
```

### Selección de job+task: `updateNewBehJob()` + `getNextTask()` (IL 71 instrs)
```
si _scheduled_task_id → setTask(scheduled) y limpiar
si no hay job → job = next_job_delegate()     // definido por el ASSET de la criatura
task_index = 0
task = getNextTask(job):
    si job.random → _random_tasks = índices barajados (Shuffle) → recorrer en orden aleatorio
    si no → secuencial: task_index++, wrap-around
para cada task candidata:
    si task.has_conditions → checkConditionsForTask(): TODAS las condiciones
        (Dictionary<Cond, bool>) deben cumplir cond.check(actor) == flag esperado
    si pasa → setTask(id) ; si ninguna pasa → setTask("nothing")
```
**Esto es la "decisión"**: una lista ordenada de tareas con guards booleanos + preferencia secuencial o aleatoria. Sin scoring, sin utility numérica (la "utility" está implícita en el ORDEN de la lista y en las condiciones).

### BehResult — el contrato de las acciones (enum, `scripts/pseudo/base_classes.cs`)
```
Continue(0), Stop(1), RepeatStep(2), Skip(3), StepBack(4),
RestartTask(5), ActiveTaskReturn(6), ImmediateRun(7)
```
8 valores — más rico que el típico BT success/failure/running: `StepBack` retrocede una acción, `ActiveTaskReturn` interrumpe y devuelve control al job, `ImmediateRun` re-ejecuta sin esperar tick.

### Hooks de ejecución de una acción: `startExecute()` (BehaviourActionBase, IL 22 instrs)
```
si _has_error_check:
   si shouldRetry(actor) → retry más tarde       // si un sistema que uso está LOCKED
   si errorsFound(actor) → abortar
prepare(actor)  // 1 vez
execute(actor)  // cada tick → BehResult
```
**`shouldRetry`** chequea locks de los sistemas de datos (cities, kingdoms, religions, languages, cultures, clans, plots, families) según los flags `uses_*` de la acción — **mecanismo anti data-race del pipeline paralelo**: si el mundo está siendo modificado por otro hilo, la acción se pospone.

---

## 2. El inventario de comportamiento (qué hay)

### Nivel ACTOR — jobs (fuente: `scripts/pseudo/ActorJobLibrary_jobs.cs`, IL real de initJobsCivs/initJobsMobs)
```
unit_citizen : [make_decision, check_city_destroyed]
hunter       : [random_move, do_hunting, end_job]
builder      : [try_build_building, end_job]
cleaner / manure_cleaner / road_builder / woodcutter / miner / miner_deposit
gatherer_bushes/herbs/honey, farmer : [farmer_make_field, farmer_plant_crops,
                         farmer_harvest, farmer_fertilize_crops, farmer_random_move,
                         check_end_job, check_city_destroyed]
attacker     : [make_decision]
crab         : [swim_to_island, crab_danger_check, random_move, crab_eat, ...]  (con danger check entre cada paso)
egg          : [wait10, end_job]
dragon_job (random=1): [dragon_slide, dragon_fly, dragon_land, dragon_sleep,
                        dragon_wakeup, dragon_land_attack, dragon_idle, dragon_up]
              // cada una con condiciones: CondActorFlying, CondNoPeace,
              // CondDragonHasTargets, CondDragonCanSlide/CanLand/Sleepy/Sleeping...
ufo_job      : [ufo_idle, ufo_fly, ufo_explore]
worm_job, sandspider_job, ant_black/red/blue/green, skeleton_job, tornado_job,
godfinger_job (random=1), printer_job, boat jobs...
```

### Nivel ACTOR — tasks (fuente: `scripts/pseudo/BehaviourTaskActorLibrary_tasks.cs`, 2.379 líneas de IL decodificada, 20 métodos initTasks*)
Ejemplo literal `initTasksSleep`:
```csharp
lib.t = new BehaviourTaskActor{ id="decide_where_to_sleep" };  setIcon("ui/Icons/iconSleep");
lib.t.addBeh(new BehDecideWhereToSleep());
lib.t = new BehaviourTaskActor{ id="sleep_inside" };           setIcon("ui/Icons/iconHoused");
lib.t.addBeh(new BehBuildingTargetHome());
lib.t.addBeh(new BehGetTargetBuildingMainTile());
lib.t.addBeh(new BehGoToTileTarget());
lib.t.addBeh(new BehStayInBuildingTarget(0f, 1f));
lib.t.addBeh(new BehTrySleep(0));
lib.t = new BehaviourTaskActor{ id="sleep_outside" };          setIcon("ui/Icons/iconHomeless");
lib.t.addBeh(new BehFindTile(...)); new BehGoToTileTarget(); new BehRandomWait(0,2);
lib.t.addBeh(new BehActorReverseFlip()); ... new BehTrySleep(1);
```
Categorías de initTasks* en PC 0.51.2: Mobs, Dragons, UFOs, Boats, Kings, Warriors, Leaders, Children, Sleep, Poop, Socializing, StatusRelated, ReproductionSexual, ReproductionAsexual, SubspeciesTraits, ThinkingReflectionHappiness, ClanLeader, Fingers. (Android 0.22.21 tiene 4: Mobs/Dragons/UFOs/Boats — las demás llegaron después; cross-check de task-ids en `stringliteral.json`: `random_move`, `dragon_fly`, `worm_move`, `babymaking`, `chop_trees`... existen en ambos; `make_decision`, `fighting`, `run_away`, `sleep_inside` sólo en 0.51.2).

### Acciones (228 en PC / 194 en Android), familias:
- **Localización**: BehFindTile (+TileFinderType enum: beach/farm/city/water...), BehFindRandomTile4/8Directions, BehFindTileNearbyGroupLeader, BehFindTileBeach, BehFindRandomNeighbourTile, BehFindTileWhenOnFire, BehSkeletonFindTile...
- **Movimiento**: BehGoToTileTarget (flags walkOnWater/walkOnBlocks), BehGoOrSwimToTileTarget, BehGoToActorTarget, BehGoToBuildingTarget, BehShortRandomMove, BehRandomSwim, BehMoveAwayFromBlock, BehRandomTeleport, BehTeleportHome.
- **Combate**: BehAttackActorTarget, BehFightCheckEnemyIsOk, BehVerifierAttackZone, BehLookAtTarget, BehAttackActorHuntingTarget.
- **Vida básica**: BehAnimalCheckHungry, BehCheckHunger, BehReplenishHunger/Nutrition/Energy, BehConsumeGrass/MeatSource/TargetTile, BehTrySleep, BehKillHimself, BehCheckCure, BehHeal.
- **Reproducción** (8 estrategias en 0.51.2): sexual, budding, divine, fission, parthenogenesis, soul-borne, spore, vegetative → `BehCheck*Reproduction`, `BehSexualReproductionTry`, `BehCheckForBabiesFromSexualReproduction`.
- **Sociedad**: BehJoinCity, BehCheckBuildCity, BehFindNearbyPotentialCivCityToJoin, BehMakeFarm, BehPlantCrops, BehUnloadResources, BehThrowResources, BehMakeItem, BehTaxi* (taxis en barco), BehBoatTransport*.
- **Control de flujo**: BehSetNextTask(task_id, clean), BehRepeatTaskChance(chance=0.5), BehRestartTask, BehEndJob, BehWait, BehRandomWait(min,max), Beh0Empty.
- **Especiales**: BehDragon* (12), BehUFO* (7), BehTornado* (9), BehFinger* (9), BehWorm* (4), BehBee* (7), BehAnt* (6), BehCrab* (2).

### Nivel CITY — tasks (`scripts/pseudo/BehaviourTaskCityLibrary_tasks.cs`)
```
nothing, wait1, wait5, do_checks [CheckLeader→wait→CheckAttackZone→wait→CheckCitizenTasks],
do_initial_load_check, check_farms, check_loyalty (single_interval=2s),
check_destruction (2s), produce_boat, border_shrink, build (single_interval=0),
supply_kingdom_cities, produce_resources, check_army, ...
```
Nota `single_interval`/`single_interval_random`: las tasks de ciudad/kingdom se ejecutan **cada N segundos** (tick lento), no cada frame — el " LOD temporal" de la simulación.

### Nivel KINGDOM — tasks (`scripts/pseudo/BehaviourTaskKingdomLibrary_tasks.cs`)
```
nothing, wait1, wait_random, do_checks [KingdomBehCheckCapital, KingdomBehCheckKing, wait]
```
+ `KingdomCheckAttackTarget` (declaración de guerra) y jobs de reino desde `AssetManager.job_kingdom` / `BehaviourTaskKingdomLibrary`.

---

## 3. El pipeline de update de un actor (quién llama a qué)

`Actor` (dump.cs 48499-48901) expone métodos numerados — el orden de ejecución por tick:
```
u1_checkInside        u6_checkFrozen          b1_checkUnderForce
u2_updateChildren     u7_checkTraitEffects    b2_checkCurrentEnemyTarget   ← ¿sigo peleando?
u3_spriteAnimation    u8_checkItemEffects     b3_findEnemyTarget           ← buscar nuevo enemigo
u4_deadCheck          u9_checkUpdateTimers    b4_checkTaskVerifier         ← la task sigue válida?
u5_curTileAction      u10_checkSmoothMovement b5_checkPathMovement         ← avanzar por el path
                                              b6_updateAI                 ← ai.update() (motor)
```
(cada uno con guards: `_update_done`, `_beh_skip`, `is_unconscious`, `_has_status_possessed`, `asset.has_ai_system` — ver `scripts/pseudo/Actor_pipeline.cs`)

Semántica clave del combate (IL decodificada, `scripts/pseudo/Actor_targeting.cs`):
```
checkEnemyTargets():
   si !isAllowedToLookForEnemies() return     // peaceful / bebé / dentro de algo /
                                              // kingdom.units_always_looking_for_enemies
   si has_attack_target y ai.task.in_combat → setTask("fighting")
   _timeout_targets = rand(0,1) * 0.1          // no escanear cada frame
   target = findEnemyObjectTarget(can_attack_buildings)
   si null → iterar _aggression_targets (HashSet<long>) → checkObjectList(..., max 30)
   → startFightingWith(target) { setAttackTarget; setTask("fighting"); beh_actor_target = target }
```
```
isTargetOkToAttack(): canAttackTarget(t) && isSameIslandAs(t)     // LOS sustituida por misma-isla
shouldContinueToAttackTarget(): areFoes(t) || t.hasStatusTantrum() || isInAggroList(t)
```

**El sistema de opiniones** (relaciones entre unidades): `AssetManager.opinion_library` + strings `opinion_same_race`, `opinion_different_race`, `opinion_loyalty_traits`, `opinion_peace_time`, `opinion_in_war`, `opinion_same_wars`, `opinion_far_lands`, `opinion_baby_king` — las opiniones son ASSETS combinables (raza+guerra+lealtad+geografía) que alimentan `canAttackTarget`/`areFoes`. En 0.51.2 además: `lover`, `family`, `clan`, `culture`, `language`, `religion`, `plot`, `subspecies` como campos del Actor.

**Personalidad**: `ActorBase.s_personality` (dump.cs 0x288) → `PersonalityAsset` (PC: base_stats + Sprite) — stats base que modulan comportamiento. Y `ActorTrait` (dump.cs 9017-9149) con `ActorTraitLibrary` + `trait_group_body/mind/spirit/fun/special/miscellaneous` + `traits` HashSet en el actor + `_traits_cache` Dictionary<string,bool> (cache de consulta — los traits se preguntan MUCHO).

---

## 4. Guerra y diplomacia

- `MapBox.diplomacy` (DiplomacyManager) — **tick cada 2 segundos** (`diplomacyTick`, IL `scripts/pseudo/war_reproduction.cs`), pausado si el mundo está pausado, salta si cities está locked.
- `WarManager.newWar/endWar`, `WarData`, `DiplomacyRelationData` (dump.cs 35508).
- **Causas de guerra como assets**: `war_conquest`, `war_inspire`, `war_rebellion`, `war_spite`, `war_whisper` (en `assets/Resources/wars/*.asset` extraídos por AssetRipper + strings `war_started_by_king/kingdom`).
- `DiplomacyManager.startTotalWar`: sale de alianzas, crea guerra total, cierra las demás guerras (`endWar`, `lostWar`).
- Superpotencias: `kingdom_supreme`, `kingdom_second`, `superpowers` list.
- `CondNoPeace` (condición de task) conecta el estado de guerra con el comportamiento de unidades (dragones atacan ciudades sólo si !peace).
- World laws (toggles de simulación, 27 en Android): `world_law_diplomacy`, `world_law_rebellions`, `world_law_civ_army`, `world_law_kingdom_expansion`, `world_law_hunger`, `world_law_old_age`, `world_law_civ_babies`, `world_law_animals_babies`... — el jugador configura qué subsistemas de IA corren.

---

## 5. Reproducción / spreading

IL de `BehCheckReproductionBasics` y `BehCheckSexualReproductionCiv` (`scripts/pseudo/war_reproduction.cs`):
```
gates: isSapient → world_law_civ_babies / world_law_animals_babies (ON/OFF global)
       canBreed() → canMakeBabies() → isMetaLimitsReached(actor)   // CAP de población
       isImportantPerson() / isPlacePrivateForBreeding()
civ : isKingdomCiv && hasHouse && hasLover && lover.canCurrentTaskBeCancelledByReproduction
      → lover.setTask("sexual_reproduction_civ_go")
sexual try: hasHouseCityInBordersAndSameIsland → subspecies.counter_reproduction_sexual_try (stat)
```
- 8 estrategias de reproducción como clases separadas (budding/divine/fission/parthenogenesis/soul_borne/spore/vegetative/sexual) — **el "spreading" es un catálogo de estrategias conmutables por especie**, no un único sistema.
- Population caps por world_law (`civ_limit_population_100`) y `isMetaLimitsReached`.

---

## 6. Pathfinding

- **A\* clásico en grid**: `AStarFinder` (dump.cs 108295: `FindPath`, `backTracePath`, `getNext`), `AStarParam : ParamBase` con flags `roads, boat, swamp, ocean, lava, block, ground, maxOpenList, endToStartPath, useGlobalPathLock, Weight` — la base `ParamBase/GridPos/BaseGrid/Node` es la del asset de Unity "PathFinding" (grid A*).
- **Jerárquico**: `ActorBase.current_path` (List<WorldTile>) + `current_path_global` (List<MapRegion>) + `split_path` (SplitPathStatus) + `regionPathFinder` + `AStarFinder.lastGlobalRegionID` — path global por regiones + path local dentro de la región, cosido con "split path".
- Movimiento: `goTo(tile, pathOnWater, walkOnBlocks)` → `updatePathMovement()` (b5), `SmoothMovement`, `nextStepTile`, timeout (`asset.path_movement_timeout`).
- El debug visual existe: `PathFindingVisualiser` (MapLayer).

---

## 7. Performance: cómo simulan miles de agentes

1. **Batching por categorías** (`BatchActors : Batch`1<Actor>`, PC: 17 contenedores `c_*` + `l_parallel_update_sprites`; Android 0.22.21 tiene el mismo BatchActors OFUSCADO — `cddbccccbcedecdcebdcccd : edbecccdcedededbbebbebb<Actor>`, dump.cs L38160 — con **16** contenedores `bcdcbdecbecebecdbebbbbe<Actor>` (0x78–0xE8) + `List<Actor>` + `Random`): un actor se mete en el contenedor del job que le toca; los jobs iteran SU contenedor. El contenedor 17 que tiene PC y Android no: `c_make_decision` (la capa de decisiones, sección 8).
2. **Pipeline de jobs**: `JobManagerBase.updateBase`: `clearJobBenchmarks → updateBaseJobsPre → updateBaseJobsParallel → updateBaseJobsPost → saveJobBenchmarks`. Parallel usa `Parallel.ForEach` sobre batches si `Config.parallel_jobs_updater` (string Android: `parallel_jobs_updater_on`), luego `applyParallelResults()` aplica resultados en main thread.
3. **Random tick skips**: `Batch`1.runUpdater`: `job.random_tick_skips = randomInt(0, N)` — cada job SALTA ticks aleatoriamente (estilo Minecraft random ticks). Los updates caros (enemy scan, decisiones) no corren a full rate.
4. **Throttling por sistema**: diplomacia cada 2 s; tasks de ciudad con `single_interval` 0-5 s; escaneo de enemigos con `_timeout_targets` aleatorio ≤0.1 s; `checkSleepingUnits` cachea dormidos cada 10 s.
5. **Render separado de sim**: `calculateVisibleActors → fillVisibleObjects → precalculateRenderDataParallel` — 9 listas de "visibles" (visible_units, _alive, _avatars, _with_status, _with_banner, _socialize...), `ActorVisibleDataArray` con `prepare(count)`/`count` — los sprites se pre-calculan por batches de 256 en paralelo.
6. **LOD de IA por asset**: `ActorAsset.split_ai_update`, `has_ai_system`, `skip_fight_logic`, `aggression` (int — nivel de agresividad como dato), `path_movement_timeout`.
7. **Sin GC por frame**: ListPool/HashSet long IDs, `dict` Dictionary<long, TObject> en SystemManager, containers con arrays reciclados (`getFastSimpleArray`).
8. **Benchmarks integrados**: `Bench.bench_ai_enabled`, `_dict_benchmark_time/counter` por job — el dev mide cada job en producción. Strings: "Benchmark AI Tasks", `ai_system.log`.

**Escala**: mundo hasta ~hundreds de tiles por lado (MapBox.width/height estáticos); la comunidad reporta miles de unidades simultáneas; el límite blando es configurable (world law población 100% / `isMetaLimitsReached`).

---

## 8. Cómo decide un ciudadano (BehMakeDecision)

> **¿Existe BehMakeDecision en Android 0.22.21? NO.** `grep -c "BehMakeDecision\|MakeDecision\|DecisionAsset\|DecisionsLibrary\|DecisionHelper\|UtilityBasedDecisionSystem" decompiled/il2cpp/dump.cs` → **0**. También 0 para `c_make_decision`, `b6_0_`, `_decision_cooldowns`, `_last_decision_id`. La capa de decisions se añadió después (PC 0.51.2). El mecanismo que usa Android en su lugar está decodificado en §8.7.
> Todo el detalle (IL crudo con polaridad de ramas, las 127 decisiones y las 93 lambdas de condición) está en **`scripts/pseudo/BehMakeDecision_decisions.cs`** (nuevo, 1.137 líneas).

### 8.0 VERIFICADO contra el C# puro (ILSpy 0.51.2) — y 3 correcciones

**Nueva fuente definitiva**: `csharp-0.51.2/` (2.440 .cs, decompilado con ILSpy+PDB). §8.1-§8.6
re-verificados línea a línea: **la cadena, el softmax, las capas y los cooldowns son correctos**.
Diferencias encontradas (cita C# real):

1. **§8.5, inicialización de cooldowns** — el C# real es
   `now - Randy.randomFloat(0f, cooldown * 0.5f)` (Actor.cs:4934), NO `randomFloat(0.5*cd, cd)`.
   Cada cooldown nace con 0–50% ya consumido (quedan 50–100%), al revés de lo escrito.
2. **"93 lambdas de condición"** — desglose exacto del C#: **84** `action_check_launch` +
   **9** `weight_calculate_custom` = 93 lambdas totales (DecisionsLibrary.cs, contadas:
   `scripts/decisions_catalog.json` → counts). Las de *condición* son 84.
3. **Firma** — `makeDecisionFor(Actor, out string)` (DecisionHelper.cs:5), el doc decía `ref`.
   Trivial, citado por completitud.

Verificaciones nuevas con línea exacta (antes solo IL): enqueue BehMakeDecision.cs:5-13 ·
orden de fases BatchActors.cs:45-78 (b6_0 en :68) · guards Actor.cs:9661-9667 ·
stats-dirty guard DecisionHelper.cs:8-12 · listas base UtilityBasedDecisionSystem.cs:78-102
(`list_only_city` vacía CONFIRMADA: DecisionsLibrary.cs:2103/2112-2131/2134, listPool5 jamás
se llena) · filtro :120-152 · critical fuerza capas :140-143 · weight/custom :171-187 ·
softmax e^w :229-240 · ruleta :242-263 · cooldown sólo gameplay :71-74 · capas/80-20
:44-51 + Actor.cs:4368-4375 · personalidad=assets Actor.cs:5073-5193 (+ statuses:
Actor.cs:1818-1821, `StatusAsset.decision_id`) · decisiones OFF por jugador:
NeuronElement.cs:175 / NeuronsOverview.cs:667 · guard de stats recalcula ANTES de decidir
(BatchActors.cs:50 vs :68) · `DecisionChecks` cachea isHungry/isFighting/… UNA vez por pasada
para todas las decisiones (DecisionChecks.cs:31-41).

Catálogo machine-readable con línea de evidencia por decisión:
**`scripts/decisions_catalog.json`** (+ `scripts/build_decisions_catalog.py` para regenerarlo,
+ tabla `docs/NPC_DECISIONS_CATALOG.md`). Conteos exactos: 127 decisiones (4/21/47/49/6 por
capa 0-4), 111 `unique`, 16 en listas base (4 `list_civ`, 3 `list_baby`, 1 `list_animal`,
8 `list_others`), 15 dietas, cooldowns 1–300 s. Guía de replicación para juegos propios:
**`docs/NPC_DESIGN_GUIDE.md`**.

### 8.1 La cadena completa (PC 0.51.2)

El dato clave: **BehMakeDecision no decide nada** — es un *enqueue*. La decisión ocurre en una fase de batch (`b6_0`) desacoplada del tick de IA:

```
Job "unit_citizen" (tasks: [make_decision, check_city_destroyed])   ← ActorJobLibrary::initJobsCivs
  └─ Task "make_decision" (icon "iconStupid", 1 acción)             ← BehaviourTaskActorLibrary::init IL_1006-1043
       └─ BehMakeDecision.execute(actor):                            ← 12 instrs IL [PC L1071]
            if (actor.isEgg()) return Stop;
            actor.batch.c_make_decision.Add(actor);   // ← SOLO encola
            return Stop;                              // corta la task → el job vuelve a empezar
... en el SIGUIENTE update del batch, la fase b6_0_updateDecision (BatchActors, 36 IL [PC L866])
     drena c_make_decision → por cada actor: Actor.b6_0_updateDecision(elapsed) (27 IL [PC L579])
        guards: _update_done / _beh_skip / unconscious / possessed / asset.has_ai_system
        → DecisionHelper.makeDecisionFor(this, ref _last_decision_id)  (45 IL [PC L264])
            stats sucios → setTask("wait") y salir (no decide con stats a medio recalcular)
            d = UtilityBasedDecisionSystem.useOn(this, gameplay=true)  (67 IL [PC L1150])
            si d != null → setTask(d.task_id ?? d.id, true, false, false)   ← LA DECISIÓN EJECUTADA
... a continuación corre b55_updateNaturalDeaths y b6_updateAI (ai.update) en ESE tick:
     el motor Job→Task→Action ejecuta la task que la decisión acaba de inyectar.
```

Detalle de pipelining: el enqueue (paso 3) ocurre DENTRO de la fase b6 (el motor ejecuta la task "make_decision" que corre BehMakeDecision), y b6_0 corre ANTES que b6 en el orden de jobs → la decisión se materializa en el update siguiente. Latencia de 1 tick, no coste en el tick del enqueue.

Orden de fases verificado en `BatchActors::createJobs` (IL_0264-0x2e1): `… b5_checkPathMovement → b6_0_updateDecision → b55_updateNaturalDeaths → b6_updateAI → u10_checkSmoothMovement …`.

Dos detalles de diseño finos:
- **"Tomar una decisión" = elegir un task del `BehaviourTaskActorLibrary` y hacer `setTask()`**. Si la decisión no define `task_id`, se usa su propio `id` como task id (decisión y task son casi 1:1). El motor sigue siendo el ejecutor; la capa de decisions es el *selector*.
- **Desacoplamiento enqueue→batch**: el coste de decidir no está dentro del tick de IA del actor, sino en un job de batch que se puede saltar ticks aleatoriamente (random_tick_skips, §7.3).

### 8.2 Con qué probabilidades: softmax + ruleta (no argmax, no BT)

`UtilityBasedDecisionSystem` (campos: `_actions[]`, `_factors[]`, `_chances[]`, `_priority_array[NeuroLayer][]`, `_do_priority_levels`):

1. **Registro** (`useOn`): listas base por tipo de actor (`registerBasicDecisionLists`, 56 IL) — un ciudadano recibe `list_only_civ + list_others` (+ `list_only_children` si bebé; barcos no participan; `list_only_city` está declarada pero NINGÚN flag la llena → vacía en 0.51.2, `linkAssets` IL_00ac-00b0). Después `asset.decision_ids` (del ActorAsset) y `actor.decisions[]` (dinámicas).
2. **Filtro por decisión** (`registerDecisionArrayGameplay`, 119 IL — polaridad verificada):
   `prioridad < máxima` (si hay capas) → fuera; `isDecisionOnCooldown` → fuera; `!isDecisionEnabled` (el jugador las apaga desde la pestaña Mind/Neurons) → fuera; `!isPossible(checks)` → fuera; si tiene lambda `action_check_launch` y devuelve false → fuera (y si `cooldown_on_launch_failure`, se le pone cooldown para no re-intentar cada tick).
3. **Peso** (`calculateFactorsFrom`, 48 IL): `factor = weight` fijo o `weight_calculate_custom(actor)` (peso dinámico por lambda).
4. **Softmax** (`calculateChances`, 36 IL): `chance[i] = e^(factor[i] * T)` con T = 1f. (La constante `2.718281828459045` es literal en el IL.)
5. **Muestreo por ruleta** (`chooseBestAction`, 55 IL): `roll = Randy.random() * Σchances`; se recorre la acumulación y gana la primera que supera `roll` (fallback: la última). **Estocástico**: la de mayor peso es la más probable pero cualquiera puede salir — así un ciudadano con hambre a veces lee un libro.
6. **Cooldown solo en gameplay** (`useOn` IL_009a-009f): `useOn(actor, true)` (decisión real) pone cooldown a la elegida; `useOn(actor, false)` (simulación para la pestaña Mind / `runSimulationForMindTab`) no toca nada.

### 8.3 Capas de prioridad — el "Maslow" (NeuroLayer)

```
Layer_0_Minimal  p0   #B0E0E6   random_move, wait5, bored_sleep…
Layer_1_Low      p1   #87CEEB   chance_to_go_to_next_layer 0.3  (city_idle_walking, polyphasic_sleep…)
Layer_2_Moderate p2   #FFD700   chance 0.2                    (find_house, try_to_read, socialize…)
Layer_3_High     p3   #FF4500   chance 0.1                    (comer, reproducirse, store_resources…)
Layer_4_Critical p4   #FF0000   critical=true                 (swim_to_island, move_to_water, run_to_water_when_on_fire,
                                                              do_tantrum, possessed_following, status_confused)
```
(`NeuralLayerLibrary::init`, 80 IL. Los colores se pintan en la UI de "neuronas".)

- Si `_do_priority_levels` está activo, `calculateFactors` puntúa **solo** la capa de máxima prioridad (`_priority_array[_highest_priority]`).
- Si aparece una decisión **critical** posible, se fuerza `_do_priority_levels = true` (IL_00b6-00c7): con fuego en el cuerpo, el sorteo ya no mezcla capas.
- ¿Quién puede saltarse las capas? `Actor.isAbleToSkipPriorityLevels` (14 IL): `!(isWarrior() && hasCity() && city.hasAttackZoneOrder())` — **un guerrero con orden de ataque NUNCA salta capas** (conducta militar determinista). Los demás: `Randy.randomChance(0.8f)` → 80% prioridad estricta, 20% "todo al sorteo" (comportamiento ocasionalmente irracional a propósito).

### 8.4 Qué decisiones puede tomar un ciudadano (catálogo)

Un ciudadano adulto en ciudad típico tiene al sorteo (catálogo completo con las 127 y sus 93 lambdas de condición en `scripts/pseudo/BehMakeDecision_decisions.cs` §H/§I):

| Necesidad | Decisión (id) | p | w | cd (s) | Condicciones (flags + lambda) |
|---|---|---|---|---|---|
| **Comer** | `try_to_eat_city_food` | 3 | 2.6 | 10 | `only_hungry unique` |
| | `diet_crops/fruits/fish/…` (15 dietas) | 3 | 1 | 10 | `only_hungry only_safe unique` (según dieta de la subspecie) |
| **Dormir** | `bored_sleep` | 0 | 0.05 | 90 | `only_safe city_must_be_safe` → task `decide_where_to_sleep` |
| | `polyphasic_sleep` / `monophasic_sleep` | 1 | 0.8/0.75 | 90/200 | `unique only_safe city_must_be_safe` (concedidas por rasgos: son `unique`, fuera de las listas base — "personalidad de sueño") |
| | `sleep_at_winter_age` / `sleep_at_dark_age` / … | 2 | 1 | 30 | según era/edad del mundo |
| **Trabajar** | `find_city_job` | 3 | custom | 50 | `unique`; lambda: `hasCity && isInCityIsland && city.jobs.hasAnyTask() && canWork()`; **peso dinámico**: 2 base → 0.3 si `isStarving` (no busca trabajo muriéndose de hambre) |
| | `store_resources` | 3 | 3.1 | 5 | `unique` (llevar recursos a la ciudad) |
| | `make_items` | 2 | 0.4 | 90 | `unique only_adult` |
| | `repair_equipment` | 2 | 0.3 | 300 | `unique` |
| **Casa** | `find_house` | 2 | 0.5 | 10 | `unique` |
| | `random_move_near_house` | 0 | 0.3 | 30 | (pasear cerca de casa) |
| | `try_to_return_to_home_city` | 2 | 3 | 15 | `unique only_adult` |
| **Reproducirse** | `sexual_reproduction_try` | 3 | — | 20 | `unique only_adult only_safe city_must_be_safe cooldown_on_launch_failure` + lambda (concede la subspecie con reproducción sexual) |
| | `asexual_*` (6 variantes: fission/budding/…) | 3 | — | 20-60 | según subspecie, `only_adult` |
| **Social** | `socialize_initial_check` | 2 | 0.5 | 30 | `unique cooldown_on_launch_failure` (gossip) |
| | `check_lover_city` / `find_lover` | 3 | 1.5 | 30/50 | `unique only_adult` |
| **Impuestos/deberes** | `give_tax` | 3 | 2.55 | 90 | `unique cooldown_on_launch_failure` |
| | `claim_land` | 2 | — | 60 | `unique cooldown_on_launch_failure` |
| | `put_out_fire` | 3 | 4 | 1 | `unique` (¡apagar fuegos!) |
| **Guerra** | `warrior_*` (11) | 1-3 | 0.7-5 | 1-100 | guerreros con `hasCity` + órdenes (ej. `warrior_army_follow_leader` p3 w5 cd1) |
| **Huida/crítico** | `swim_to_island` / `move_to_water` | 4 | 4 | 1 | crítico (salvar la vida) |
| | `run_to_water_when_on_fire` | 4 | 5 | 1 | `unique` + lambda `asset.run_to_water_when_on_fire` |
| **Vida diaria** | `city_idle_walking` | 1 | 0.5 | 5 | `unique` |
| | `random_move` / `wait5` / `random_fun_move` | 0-1 | 0.1-0.2 | 1-10 | (general) |
| | `try_to_read`, `try_affect_dreams`, `try_to_poop`, `reflection`, `madness_random_emotion`, `try_to_steal_money`, `generate_loot`, `check_heal`, `random_teleport`… | 1-3 | 0.1-2.5 | 5-300 | rasgos/estados únicos |
| **Bebés** | `child_random_flips/jump`, `child_play_at_one_spot`, `child_follow_parent` | 1-2 | 0.1-0.2 | 5-10 | `list_baby` |
| **Status** | `do_tantrum`, `possessed_following`, `status_confused`, `check_swearing`(→task `swearing`), `status_soul_harvested` | 3-4 | 0.1-3.5 | 1-60 | concedidas por el status activo (p.ej. berrinche p4) |
| **Nómada** | `try_to_start_new_civilization`, `check_join_city`, `build_civ_city_here` | 2-3 | 1 | 10-60 | `only_adult only_safe only_sapient` |

(w = weight del softmax; cd = cooldown en segundos de mundo; p = capa NeuroLayer.)

**De dónde salen** (composición de `actor.decisions[]` — `registerDecisions`, 529 IL, llamado al final de `updateStats`):
status activos (cada `StatusAsset.decision_id`), traits, clan, culture, language, religion, subspecie, profesión, spells, arma equipada, family/city/plot/clan (meta-types), + `ActorAsset.decision_ids` + las listas base por tipo. Es decir: **la personalidad de un ciudadano = intersección de assets** (su raza + su cultura + su clan + su profesión + sus statuses…), no un árbol hardcodeado.

### 8.5 Cooldowns por decisión

- `Actor._decision_cooldowns : double[]` guarda el **timestamp de mundo** en que se tomó (o falló) la decisión; `isDecisionOnCooldown(idx, cd)` → `world.getWorldTimeElapsedSince(t) <= cd`, y se auto-limpia al expirar (25 IL).
- `setupRandomDecisionCooldowns` (45 IL, al crear el actor): arranca cada cooldown **a medio camino** (`now - randomFloat(0, cd*0.5)` — C# verificado Actor.cs:4934; queda 50–100% por expirar) y `timer_action = randomFloat(1,5)` → desincroniza a la población (no hay "ola de decisiones" en el tick 0).
- `cooldown_on_launch_failure`: si la lambda de condición falla, también entra en cooldown (evita re-chequear cada tick algo imposible ahora).
- `getFiringRate()` = `1/cooldown` en Hz (UI de diagnóstico).

### 8.6 El bucle del ciudadano, resumido

```
cada tick de batch (con skips aleatorios):
  b6_0: drena c_make_decision (lo encolado en el tick anterior) → makeDecisionFor(actor)
        → softmax sobre las decisiones posibles del ciudadano (pesos + capas + cooldowns)
        → setTask("store_resources" / "decide_where_to_sleep" / …)
  b6:   ai.update() → run() → ejecuta la task elegida (Beh* atómicas)
        si la task corriente es "make_decision" → BehMakeDecision encola para el próximo b6_0
        al terminar la task → el job vuelve a "make_decision"…
```
Un ciudadano PC sin oficio concreto vive en ese bucle; cuando `find_city_job` le asigna profesión, los jobs específicos (farmer, builder…) conviven con las decisiones (el job cambia vía `next_job_delegate`/asset).

### 8.7 Android 0.22.21: el mecanismo real (desensamblado)

Sin capa de decisions, la "decisión" Android es el propio motor: **lista de tasks del job + guards `Cond*`** (§1, `updateNewBehJob`/`getNextTask`). Cadena desensamblada de `apk/lib/arm64-v8a/libil2cpp.so` (objdump aarch64; RVA→file offset = −0x1000):

- **`Actor.b6_updateAI(float)`** — dump.cs L48729, **RVA 0x1B1FDC0** (0x7C bytes). ASM: `[x19,#944]`=`_update_done`(0x3B0), `[x19,#921]`=`_beh_skip`, `[x19,#344]`=`asset` (0x158, dump.cs L21486), `[x8,#29]`=`has_ai_system`, `[x19,#712]`=`ai` (0x2C8), tail-call virtual → `ai.update()`. En C#: guards → `ai.update()`. (En PC 0.51.2 añade unconscious/possessed.)
- **`ai.update()`** = `dcbbbeddbbdeecbeddeceed<…>::ccdccdddcebbbeedeecdccd` @ **RVA 0x29FCC80**: wrapper de benchmarks (`Bench.bench_ai_enabled` → timestamps alrededor de `run()`), idéntico al IL PC de `AiSystem.update` (38 instrs).
- **`run()`** @ **RVA 0x29FC094** (0x1E0): `ai.task`@[64] null → `updateNewBehJob` (bl 0x29FBDDC); `action = task.list[action_index]` ([72], con write-barrier); `action_index >= list.Count` → `setTaskBehFinished`; llamada virtual `action.startExecute(ai_object)` + switch BehResult — coincide 1:1 con el IL PC (118 instrs).
- **`updateNewBehJob()`** @ **RVA 0x29FBDDC** (0x10C): `ai.job`@[56] null → `next_job_delegate.Invoke()` (delegate@[88], `blr x9`) → `setJob`; `task_index >= job.tasks.Count` → reset a 0 (wrap); `getNextTask(job)`; si `task.has_conditions` → `checkConditionsForTask` → false ⇒ `setTask("nothing")`, si no `setTask(task.id, true, false, false)`. Idéntico al IL PC (71 instrs).

**Conclusión**: en Android la selección de conducta es *secuencial sobre la lista del job (o aleatoria si `job.random`)* con guards booleanos — la "utility" está implícita en el ORDEN de la lista y en las condiciones. PC 0.51.2 añadió encima la capa BehMakeDecision→UtilityBasedDecisionSystem (softmax estocástico + capas Maslow + cooldowns), convirtiendo el job del ciudadano en un mero bucle "decide y ejecuta". Los moods/emojis (`_has_emotions`, `moods`, `HappinessHistory`) también son de versiones nuevas.


## 9. Fuentes y versiones (cuidado al citar)

| Fuente | Versión | Dónde |
|---|---|---|
| APK Android (todo el pipeline, dump.cs, strings) | **0.22.21** (2024) | `apk/`, `decompiled/il2cpp/`, `decompiled/raw/` |
| AssetRipper export (assets YAML + stubs C# con campos reales) | 0.22.21 | `decompiled/assetripper_out/ExportedProject/` |
| IL completa decodificada (nombres limpios + cuerpos) | **PC 0.51.2 build 719** (Unity 2022.3.60f1) | `decompiled/worldbox-distillation/原包/api/raw_game_api.types.jsonl` (repo público de la comunidad, MIT) → pseudocódigo en `scripts/pseudo/` |

La IL de PC se usó para **lógica/semántica** (los cuerpos no existen en dump.cs); la estructura y los conteos se verificaron contra el dump Android. Donde difieren (conteo de Beh, initTasks*, Decision system) está indicado.
