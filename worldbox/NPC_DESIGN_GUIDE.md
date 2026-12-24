# NPC Design Guide — replicar la IA de WorldBox 0.51.2 en tus juegos

> **Fuente de verdad**: C# puro decompilado con ILSpy (PDB) en `csharp-0.51.2/` — 2.440 archivos
> de WorldBox 0.51.2 PC (Mono). Todo lo de aquí se verificó leyendo el código completo, no
> interpretando IL. Cada afirmación lleva `archivo:línea`. Catálogo machine-readable:
> `scripts/decisions_catalog.json` (127 decisiones). Tabla humana: `docs/NPC_DECISIONS_CATALOG.md`.
> Audiencia: NEM (HTML5/Canvas vanilla JS) y Godot futuros.

---

## 0. La idea en 10 líneas

WorldBox NO usa árboles de conducta ni GOAP. Usa **tres capas apiladas**:

1. **Motor secuencial** `Job → Task → Action` (`AiSystem.cs:7`): un job es una lista de tasks
   (el "rol de vida"); una task es una **lista lineal de acciones atómicas** (`Beh*`) que se
   ejecutan de una en una por tick; cada acción devuelve un `BehResult` de 8 valores que controla
   el flujo (avanzar/parar/repitir/retroceder). Es un BT aplanado a lista.
2. **Selector estocástico de tasks**: cuando el job llega a la task `make_decision`, el actor se
   encola y una fase de batch ejecuta `UtilityBasedDecisionSystem`: reúne todas las decisiones
   *posibles* (flags + lambda), las filtra por **capas de prioridad tipo Maslow** (NeuroLayer),
   **cooldowns** y decisiones desactivadas, y hace un **sorteo softmax ponderado** (`e^weight`,
   ruleta). La ganadora se convierte en la task actual con `setTask()`.
3. **Composición de personalidad por assets**: qué decisiones tiene cada criatura = suma de
   listas base por tipo + decisiones de su specie (asset), traits, cultura, clan, religión,
   profesión, arma, hechizos, familia, ciudad y statuses activos. La personalidad NO es código
   hardcodeado: es una intersección de datos.

El resultado: cientos de NPCs con conductas variadas, "humanas" (a veces eligen cosas
subóptimas a propósito), debuggeables y baratas de simular.

---

## 1. La cadena COMPLETA de decisión de un ciudadano (verificada en C#)

```
Job "unit_citizen"  = tasks [ make_decision, check_city_destroyed ]
                      (ActorJobLibrary.cs:14-19)
  │
  ▼  ai.update() → run() ejecuta task "make_decision"
BehMakeDecision.execute(actor)                       (BehMakeDecision.cs:5-13)
  if (actor.isEgg()) return Stop;                    :7-10
  actor.batch.c_make_decision.Add(actor);            :11   ← SOLO ENCOLA (¡no decide!)
  return Stop;                                       :12   ← la task muere aquí
  │
  ▼  misma frame, fase Post del batch (orden en BatchActors.cs:45-78):
b6_0_updateDecision()                                (BatchActors.cs:392-404)
  por cada actor encolado → actor.b6_0_updateDecision(elapsed)
  guards: _update_done / _beh_skip / is_unconscious / _has_status_possessed /
          asset.has_ai_system                        (Actor.cs:9661-9667)
  y luego _cur_container.Clear()                     (BatchActors.cs:402)
  │
  ▼
Actor.b6_0_updateDecision → DecisionHelper.makeDecisionFor(actor, out last_id)
                                                      (Actor.cs:9665, DecisionHelper.cs:5)
  if (actor.isStatsDirty()) { setTask("wait"); return false; }   :8-12  (stats a medio recalcular → no decide)
  decision = decision_system.useOn(actor, pGameplay: true)       :13   (UtilityBasedDecisionSystem.cs:40-76)
  if (decision == null) return false;                :14-17
  taskId = decision.task_id ?? decision.id;          :19-23
  actor.setTask(taskId);                             :24   ← LA DECISIÓN SE MATERIALIZA
  │
  ▼
Actor.setTask → ai.setTask(taskId, pClean:true, pCleanJob:false, pForceAction:false)
                                                      (Actor.cs:4965-4968, AiSystem.cs:139-160)
  clearBeh() (limpia targets/movimiento), task = task_library.get(taskId),
  action_index = 0, timestamp = world_time
  │
  ▼  más tarde en la misma frame:
b6_updateAI() → ai.update() → run()                 (BatchActors.cs:419-430, Actor.cs:9674-9680)
  ejecuta la PRIMERA acción de la task elegida; una acción por tick;
  BehResult switch (AiSystem.cs:282-308)
  al agotar la task → task=null → el job avanza → vuelve a make_decision…
```

**Cadencia**: no hay timer de decisiones. Un ciudadano re-decide cada vez que su task actual
termina (el job `unit_citizen` vuelve a `make_decision` tras `check_city_destroyed`, que es
instantáneo). El throttle natural es la duración de la conducta elegida + ~2 ticks. Cooldowns
por decisión evitan repetir.

**Desacoplamiento enqueue/batch**: decidir cuesta fuera del tick de IA del actor (fase `b6_0`,
BatchActors.cs:68), y el coste de ejecutar una acción queda en `b6` (:70). Latencia máx 1 tick.

### 1.1 El filtro dentro de `useOn` (UtilityBasedDecisionSystem.cs)

Paso a paso con líneas exactas:

| Paso | Código | Línea |
|---|---|---|
| 1. ¿Capas o todo mezclado? | `isAbleToSkipPriorityLevels()` → 80% capas ON / 20% OFF (aleatorio) | :44-51 + Actor.cs:4368-4375 |
| 2. Registrar listas base | animal→`list_only_animal`; civ→`list_only_civ` (+`list_only_city` si hasCity, **lista vacía**); bebé→`list_only_children`; todos→`list_others`; barcos→nada | :78-102 |
| 3. + decisiones del asset | `asset.getDecisions()` (species, data-driven) | :53-56 |
| 4. + decisiones dinámicas | `actor.decisions[]` (traits/clan/cultura/religión/subspecie/profesión/hechizos/arma/familia/ciudad/plot/status) | :57-60 |
| 5. Filtrar cada candidata | capas: `priority < _highest_priority` → fuera · cooldown → fuera · desactivada por jugador → fuera · `isPossible(flags)` → fuera · lambda `action_check_launch` false → fuera (con cooldown si `cooldown_on_launch_failure`) | :120-152 |
| 6. Critical fuerza capas | si la capa de la decisión es `critical` → `_do_priority_levels = true` | :140-143 |
| 7. Factores | `weight` fijo o `weight_calculate_custom(actor)` | :171-187 |
| 8. Softmax | `chance[i] = e^(factor[i])` (T=1) | :229-240 |
| 9. Ruleta | `roll = rand() * Σchances`; gana la primera que supera el acumulado | :242-263 |
| 10. Cooldown | sólo en gameplay: `setDecisionCooldown(decision)` | :71-74 |

**Corrección de naming**: `chooseBestAction` NO elige la mejor (argmax). Es un **muestreo
estocástico ponderado** (softmax + ruleta). La de mayor peso es la más probable, pero un
ciudadano hambriento a veces lee un libro — y eso es deliberado.

### 1.2 Las 5 capas Maslow (NeuroLayer)

`NeuroLayer.cs` (enum 0-4) + `NeuralLayerLibrary.cs:13-47`:

| Capa | id | Uso (del catálogo) | critical |
|---|---|---|---|
| 0 Minimal | `neuro_layer_0` | 4 decisiones (random_move, wait5, bored_sleep, random_move_near_house) | — |
| 1 Low | `neuro_layer_1` | 21 (sleep polymono, city_idle, boats, child play, random_fun_move…) | — |
| 2 Moderate | `neuro_layer_2` | 47 (find_house, read, socialize, jobs de ciudad, give_tax…) | — |
| 3 High | `neuro_layer_3` | 49 (comer, reproducirse, huir, store_resources, plots…) | — |
| 4 Critical | `neuro_layer_4` | 6 (swim_to_island, move_to_water, do_tantrum, possessed_following, status_confused, run_to_water_when_on_fire) | **sí** (:41-44) |

Reglas exactas:
- Con `_do_priority_levels=true`, sólo puntúa la capa de máxima prioridad registrada
  (`calculateFactors`, :154-169). El registro es incremental: `_highest_priority` sube conforme
  aparecen candidatas (:144-147) y las ya vistas de capa menor quedan descartadas (:127).
- **Una decisión critical posible ⇒ siempre capas estrictas** (:140-143). Fuego/hundirse
  no se negocia.
- Quién puede "no usar capas": cualquiera… excepto un guerrero con orden de ataque de su ciudad
  (`Actor.isAbleToSkipPriorityLevels`, Actor.cs:4368-4375 → conducta militar determinista).
  El resto tira un dado: 80% capas estrictas, 20% todo al sorteo (:44-47) — irracionalidad
  ocasional intencional.

---

## 2. Catálogo de decisiones (127)

- Machine-readable: **`scripts/decisions_catalog.json`** (generado por
  `scripts/build_decisions_catalog.py`, re-ejecutable).
- Tabla por capa: **`docs/NPC_DECISIONS_CATALOG.md`**.

Distribución real (contada): 127 decisiones · 111 `unique` · 16 en listas base (4 `list_civ`,
3 `list_baby`, 1 `list_animal`, 8 `list_others`) · 9 con `weight_calculate_custom` · 84 con
lambda `action_check_launch` · 6 capas critical · cooldowns 1–300 s.

Esquema de una decisión (todos los campos, `DecisionAsset.cs:5-45`):

```csharp
new DecisionAsset {
    id        = "find_city_job",
    priority  = NeuroLayer.Layer_3_High,   // capa Maslow
    cooldown  = 50,                        // segundos de MUNDO
    weight    = 2f,            // ó weight_calculate_custom = (a) => ... (lambda)
    task_id   = "find_city_job",           // task a ejecutar; si falta → usa id
    unique    = true,          // EXCLUIDA de listas base: se concede vía assets
    only_hungry / only_safe / only_adult / only_mob / only_herd / only_sapient,
    city_must_be_safe, cooldown_on_launch_failure,
    action_check_launch = (actor) => {...} // condición barata pre-sorteo
};
```

**Semántica de `unique` (corregida/confirmada)**: en `linkAssets()` (DecisionsLibrary.cs:2099-2138)
las decisiones **sin** `unique` se reparten en las listas base (`list_civ`/`list_baby`/
`list_animal`/`list_others`); las **con** `unique` no van a ninguna lista y sólo llegan al actor
vía `ActorAsset.decision_ids`, traits, statuses, profesión, cultura, etc.
(`Actor.registerDecisions()`, Actor.cs:5073-5193). Es el mecanismo de "personalidad concedida
por rasgos": p.ej. `polyphasic_sleep` sólo la tiene quien la "aprendió".

`list_only_city` está VACÍA en 0.51.2: se declara (DecisionsLibrary.cs:7), se crea su pool
(:2103) y se asigna (:2134), pero el bucle de reparto (:2112-2131) nunca añade nada a ese pool
(no existe flag `list_city`); el editor diagnostic lo tolera. Conclusiones: (a) el "bonus
decisions por tener ciudad" no existe en esta build; (b) es un hueco de diseño que puedes
rellenar en tu juego — la lista se registra por `hasCity()` (UtilityBasedDecisionSystem.cs:92-95).

### 2.1 Ejemplos con weight dinámico (las 9)

| id | weight_calculate_custom | Línea |
|---|---|---|
| `sexual_reproduction_try` | `!hasReachedOffspringLimit() ? 2f : 0.1f` | DecisionsLibrary.cs:888 |
| `asexual_reproduction_divine/fission/budding/parthenogenesis/spores` | idem (límite de crías) | :920, :960, :984, :1008, :1032 |
| `status_soul_harvested` | idem | :936 |
| `find_city_job` | `2f` → `1f` si `isHungry()` → `0.3f` si `isStarving()` (morir de hambre > trabajar) | :1446-1458 |
| `claim_land` | `2f + stats["stewardship"]/5f*0.1f` (el stat modula el peso) | :1476 |

---

## 3. Sistemas de soporte

### 3.1 Stats y dirty-flag (la recalcificación perezosa)

- Cambiar trait/status/nivel → `setStatsDirty()` (Actor.cs:936-942): marca y encola al actor en
  `batch.c_stats_dirty`. NADA se recalcula en el momento.
- La fase paralela `update_stats` (BatchActors.cs:50, 197-208) drena y recalcula TODA la ficha:
  stats base de subspecie/clan/idioma/cultura + 4 stats de "gobernante"
  (diplomacy/stewardship/intelligence/warfare, Actor.cs:1804-1807) + statuses + arma
  default + traits (:1768-1843). Al final **re-registra las decisiones dinámicas**
  (`registerDecisions()`, Actor.cs:1894 y :5073-5193) — añadir un status = recalcula stats Y
  amplía el menú de decisiones (cada `StatusAsset.decision_id`, Actor.cs:1818-1821).
- `makeDecisionFor` se niega a decidir si stats sucios (DecisionHelper.cs:8-12 → `setTask("wait")`).
  En la práctica casi nunca ocurre: la fase de stats corre ANTES que b6_0 en la cadena de jobs
  (BatchActors.cs:47-70). Es un guard de seguridad, no una espera real.
- Personalidad de reyes/líderes: el mayor de {diplomacy, stewardship, warfare} fija
  `balanced/diplomat/administrator/militarist` y mergea sus stats (Actor.cs:1852-1875).

### 3.2 Cooldowns por decisión

- `Actor._decision_cooldowns : double[]` — guarda el **timestamp de mundo** de la última vez
  (Actor.cs:4941-4947). `isDecisionOnCooldown(idx, cd)`: elapsed > cd → se auto-limpia a 0 y
  devuelve false (:4911-4924).
- **Anti-olas**: al crear el actor, `setupRandomDecisionCooldowns()` (:4926-4939) arranca cada
  cooldown "ya medio gastado" (`now - rand(0, cd*0.5)`) y `timer_action = rand(1,5)`. N10K
  actores no deciden todos en el mismo tick.
- `cooldown_on_launch_failure`: si la lambda de launch falla, también entra en cooldown
  (UtilityBasedDecisionSystem.cs:131-138) — no re-chequear cada tick algo imposible ahora.
- Cooldown se pone SÓLO al ser elegida en gameplay (:71-74); la simulación de la pestaña Mind
  no lo toca.
- Fallback: `getFiringRate() = 1/cooldown` Hz (DecisionAsset.cs, final del archivo).

### 3.3 Decisiones desactivadas por el jugador (pestaña Mind/Neuronas)

- `Actor._decision_disabled : bool[]` (Actor.cs:4905-4958). El toggle UI:
  `NeuronElement.cs:175` → `actor.switchDecisionState(idx)` (invierte);
  `NeuronsOverview.cs:667` → `setDecisionState(idx, state)` (bulk on/off).
- El filtro: `!isDecisionEnabled(idx)` → fuera del sorteo
  (UtilityBasedDecisionSystem.cs:127).
- La vista previa de la pestaña usa `DecisionHelper.runSimulationForMindTab` → `useOn(actor,
  pGameplay:false)` (sin cooldowns ni capas estrictas; registra con
  `registerDecisionArraySimulation`, :189-209) y pinta factors/chances (:277-300).
- **Diseño para robar**: "disable una neurona" = el jugador puede castrar comportamientos
  concretos (p.ej. apagar la reproducción de una plaga) sin tocar código. Un array de bools
  indexado por decisión es todo lo que hace falta.

### 3.4 Quién concede decisiones (la "personalidad" como intersección de assets)

`Actor.registerDecisions()` (Actor.cs:5073-5193) copia a `actor.decisions[]` (capacidad 64,
:50) en este orden: traits → clan → cultura → idioma → religión (si puede usar hechizos) →
subspecie → profesión → hechizos conocidos → arma equipada → familia → ciudad → plot → clan
(meta-types). Más `ActorAsset.decision_ids` (data, ActorAsset.cs:246, getDecisions() :1022-1039)
y los statuses (:1818-1821). El sorteo une: listas base + asset.decisions + actor.decisions
(UtilityBasedDecisionSystem.cs:52-60).

**Lección**: rasgos que "conceden conductas" > árboles de ifs. Añadir un trait nuevo = un asset
con `decisions_assets[]` y stats; el motor lo integra solo.

### 3.5 Hambre (números reales)

- Decaimiento: `updateNutritionDecay` (Actor.cs:1376-1398) resta
  `subspecies.getMetabolicRate()` por tick de hambre (BatchActors.cs:135-156, throttled por
  `World.world.timer_nutrition_decay`), sólo si `needsFood()` y no es huevo; los
  `has_trait_energy_preserver` dormidos no gastan (:151).
- Umbrales (SimGlobalAsset.cs): `nutrition_level_hungry = 0.5f` (:98) → `isHungry()` cuando
  ratio ≤ 0.5 (Actor.cs:3006-3013); `isStarving()` = nutrition == 0 (:3041-3044).
- Al llegar a 0: daño = `5% * maxHP` por tick (`starvation_damage_multiplier = 0.05f`,
  SimGlobalAsset.cs:24; Actor.cs:1383-1391) + status "starving". Si la world law
  `world_law_hunger` está off no hay daño (BatchActors.cs:142-145).
- Coste de bebé: `nutrition_cost_new_baby = 50` (SimGlobalAsset.cs:96, Actor.cs:3189-3196).
- El hambre modula la IA por TRES vías: flags `only_hungry` (dietas, try_to_eat_city_food,
  steal), lambdas (`!pActor.isHungry()` en sexual_reproduction_try,
  DecisionsLibrary.cs:881-884) y weight dinámico (find_city_job :1446-1458).
- `BehCheckNeeds(n)` dentro de jobs de trabajo (BehCheckNeeds.cs:14-24): si `isStarving()` y la
  ciudad tiene comida → `endJob()` y Stop (deja de trabajar para comer; `ai.restarts` como
  límite de reintentos).

---

## 4. Jobs → Tasks → Actions (con ejemplos completos)

Jerarquía real: **Job** (rol, lista ordenada/cíclica de tasks) → **Task** (secuencia lineal de
Beh*) → **Beh*** (atómica, 1 por tick). Registro: `ActorJobLibrary.cs` (jobs), `ActorJobLibrary`
tasks ids → `BehaviourTaskActorLibrary.cs` (2860 líneas, wiring en código), ciudad:
`CityJobLibrary.cs`, reino: `KingdomJobLibrary.cs`. `AssetManager.cs:384` registra la librería
como `tasks_actor`.

Selección de job (`Actor.nextJobActor`, Actor.cs:5013-5044): huevo→`egg`; bebé sapiente→
`asset.job_baby`; civ con ciudad→ `job_citizen` (o `job_attacker` si Warrior); civ sin ciudad→
`job_kingdom`; resto→ `asset.job`. Todas listas data-driven del asset (aleatorias con
`GetRandom()`). El job también lo puede cambiar la ciudad (profesión, ver 4.2).

### 4.1 Ejemplo 1 — dormir (decisión → task puente → sub-tasks)

```
Decisión "bored_sleep" p0 w0.05 cd90, task_id "decide_where_to_sleep"  (DecisionsLibrary.cs:510-520)
Task "decide_where_to_sleep": 1 acción                                  (BehaviourTaskActorLibrary.cs:1306-1314)
  BehDecideWhereToSleep:                                                 (BehDecideWhereToSleep.cs:5-14)
    hasHouseCityInBordersAndSameIsland()
      → forceTask("sleep_inside")   // dormir en casa
      : forceTask("sleep_outside")   // dormir en el suelo
Task "sleep_inside": BehBuildingTargetHome → BehGetTargetBuildingMainTile →
  BehGoToTileTarget → BehStayInBuildingTarget → BehTrySleep           (:1315-1327)
Task "sleep_outside": BehFindTile(FreeTile) → BehGoToTileTarget →
  (volteos/esperas) → BehTrySleep(pSleepOutside:true)                  (:1328-1347)
```
Patrón clave: **task-puente** (`forceTask` desde una Beh, BehResult.Skip, BehaviourActionActor.cs:25-30)
— una mini-decisión binaria dentro del motor, sin pasar por el softmax.

### 4.2 Ejemplo 2 — find_city_job (la decisión que asigna profesiones)

```
Decisión "find_city_job" p3 w=custom(2/1/0.3) cd50  (DecisionsLibrary.cs:1419-1459)
  check: hasCity && isInCityIsland && city.jobs.hasAnyTask() && canWork() && (población<=30 || !isWarrior)
Task "find_city_job": BehCityActorFindNewJob                          (BehaviourTaskActorLibrary.cs:576-580)
  → city.setCitizenJob(actor)                                          (City.cs:1851-1875)
      1. tryToMakeWarrior()  (oro>10, comida para ejército, timer de guerra)
      2. list_priority_high       (builder, priority 9)
      3. si !hasAnyFood(): list_priority_high_food (gatherer_bushes/herbs/honey, priority_no_food 10)
      4. round-robin list_priority_normal (farmer, miner, cleaner, …)
  → actor.setCitizenJob(job) → ai.setJob(job.unit_job_default)         (Actor.cs:4993-4997)
Job "farmer" = [farmer_make_field, farmer_plant_crops, farmer_harvest,
                farmer_fertilize_crops, farmer_random_move, check_end_job, check_city_destroyed]
                                                                       (ActorJobLibrary.cs:87-97)
Task "farmer_harvest" = BehFindWheat → BehGoToBuildingTarget →
  3×BehResourceGatheringAnimation(1f,"…HarvestCrops") → BehResourceGatheringAnimation(0f) →
  BehExtractResourcesFromBuilding → addActionsForDeliverResources() →
  BehCheckNeeds(6) → BehRestartTask                                     (BehaviourTaskActorLibrary.cs:876-893)
```
`addActionsForDeliverResources` (:2819-2837) es el "macro" reutilizado por TODOS los jobs de
recolección: checkHasResources → findStorage → goTo → look → animación → throwResources.

### 4.3 Ejemplo 3 — chop_trees (task de trabajo descompuesta en Beh*)

```
Task "chop_trees" (force_hand_tool "axe", cancellable por socialize/reproducción)
  BehCityActorFindBuilding("type_tree")   ← elige árbol objetivo (ciudad)
  BehGetTargetBuildingMainTile            ← tile frente al edificio
  BehGoToTileTarget                        ← A* + andar
  BehLookAtBuildingTarget                  ← girar el sprite
  7× BehResourceGatheringAnimation(1f, "…ChopTree")  ← animación de talar
  BehResourceGatheringAnimation(0f)        ← golpe final
  BehExtractResourcesFromBuilding          ← recursos al inventario del actor
  addActionsForDeliverResources(...)       ← llevar al almacén
                                           (BehaviourTaskActorLibrary.cs:802-820)
```
Nótese lo que NO hay: ni máquina de estados, ni planificación. La task ES el plan; las Beh
fallan → `BehResult.Stop` → task muere → el job pasa a la siguiente (o vuelve a
`make_decision`).

### 4.4 BehResult — el contrato de 8 valores (BehResult.cs)

| Valor | Efecto en `run()` (AiSystem.cs:282-308) |
|---|---|
| `Continue` | `action_index++` (siguiente acción el próximo tick) |
| `Stop` | task terminada (`setTaskBehFinished`) |
| `RepeatStep` | repetir la acción actual (nada cambia) |
| `Skip` | idem (quedarse en la acción, sin avanzar) |
| `StepBack` | `action_index--` (retroceder; clamp a 0) |
| `RestartTask` | `action_index=0`, `restarts++` (loop controlado) |
| `ActiveTaskReturn` | quedarse (la acción se auto-gestiona) |
| `ImmediateRun` | **recursión**: ejecutar otra acción en el mismo tick |

`restarts` alimenta `BehCheckNeeds(n)` (límite de reintentos) y `BehRestartTask`
(patrón "reintentar el objetivo" al estilo loop de recolección).

---

## 5. Reproducción, guerra y diplomacia (C# real)

### 5.1 Reproducción — 8 estrategias como catálogo

Decisiones (todas p3, weight custom = 2 si no alcanzó el límite de crías / 0.1 si sí,
DecisionsLibrary.cs:858-1058):

| id | cd | gate extra (lambda) |
|---|---|---|
| `sexual_reproduction_try` | 20 | canBreed + hasLover + !isHungry (:871-887) |
| `asexual_reproduction_divine` | 60 | !hasLover, sin "miracle_bearer", edad ≥ 0.6 (:899-918) |
| `asexual_reproduction_fission` | 20 | health ≥ 0.9 (:947-959) |
| `asexual_reproduction_budding` | 50 | health ≥ 0.9 (:971-983) |
| `asexual_reproduction_parthenogenesis` | 40 | hembra (:995-1007) |
| `asexual_reproduction_spores` | 60 | status "just_ate" (:1019-1031) |
| `asexual_reproduction_vegetative` | 30 | !status "taking_roots", weight FIJO 2.5 (:1043-1056) |
| `status_soul_harvested` | 40 | concede el status (reproducción soul-borne) (:922-937) |

Cadena sexual: task `sexual_reproduction_try` =
`BehCheckReproductionBasics` → `BehSexualReproductionTry`
(BehaviourTaskActorLibrary.cs:2577-2587).
- `BehCheckReproductionBasics` (BehCheckReproductionBasics.cs:6-39): world laws
  `world_law_civ_babies`/`world_law_animals_babies` → canBreed → `BabyHelper.canMakeBabies` →
  `isMetaLimitsReached` (caps globales de población) → privacidad
  (`isPlacePrivateForBreeding`, Actor.cs:3256-3265: chunk con poca gente, o ciudad bajo
  2*población+10). RateCounters por fase (`reproduction_basics_1..4`, Subspecies.cs:126) —
  embudo instrumentado, oro puro para debug.
- `BehSexualReproductionTry` (BehSexualReproductionTry.cs:5-16): ¿casa? → task
  `sexual_reproduction_inside` (civs, con corazitos y sacudir edificio,
  BehaviourTaskActorLibrary.cs:2645-2669) : `sexual_reproduction_check_outside` →
  `sexual_reproduction_outside` (animales: goTo lover → 3× breeding time →
  `BehCheckForBabiesFromSexualReproduction`, :2608-2626).
- `BehCheckForBabiesFromSexualReproduction` (ai/behaviours/…:6-70): afterglow a ambos,
  felicidad "just_kissed", meta-límites, crea familia si no la hay, elige gestante (hembra o
  hermafrodita al azar), y por estrategia: **Egg/SpawnUnitImmediate** → bebe ya;
  **Pregnancy** → status "pregnant" por `maturationTimeSeconds`.
- `canBreed()` (Actor.cs:3222-3245): vivo + edad fértil + nutrición ≥ coste de bebé
  (50) + sin "pregnant" + sin "afterglow". `hasReachedOffspringLimit`:
  `current_children_count >= ceil(stats["offspring"])` (:3174-3187) — un stat, no una constante:
  traits/species pueden subirlo.
- Todas las decisiones llaman `subspecies.countReproductionNeuron()` en su lambda — el
  "neurono de reproducción" es un RateCounter de telemetría (Subspecies.cs:1312-1315), no un
  mecanismo de control.

### 5.2 Guerra y diplomacia — quién decide qué

Tres niveles, y **ninguno es un "brain" central**:

1. **Reino** — job `kingdom` = `[do_checks, wait1, wait1]` (KingdomJobLibrary.cs:6-14).
   `do_checks` sólo mantiene capital y rey (BehaviourTaskKingdomLibrary.cs:26-34). No decide
   guerras.
2. **Guerra se DECLARA por plots de personas**: el rey con plot "new_war" ejecuta
   `DiplomacyHelpers.getWarTarget` + `startWar(kingdom, target, WarTypeLibrary.normal)`
   (PlotsLibrary.cs:444-478). Y ¿quién da plots? las decisiones `try_new_plot` (p2, w1.5) y
   `check_plot` (p3, w5, cd3) — el ciudadano importante "cultiva" su plot mientras el world
   lo permite. Guerra emergente = decisión individual + helper de targeting.
   - `isWarNeeded` (DiplomacyHelpers.cs:7-36): ciudades+capital, timeout de años desde la
     última guerra, sin guerras activas, guerreros > mínimo, y población ≥ 60% del tope si
     <4 ciudades.
   - `getWarTarget` (:38-68): entre reinos neutrales, descarta menores de edad mínima,
     exige `misGuerreros >= losSuyos` (o de su alianza), capital alcanzable, opinión no
     buena, y elige **el más cercano**.
   - Total war: `startTotalWar` (DiplomacyManager.cs:132-183) revienta alianzas y cierra el
     resto de guerras.
3. **Ciudad** ejecuta la guerra: job `city` (CityJobLibrary.cs:6-23) con `check_army` …
   `produce_boat`… `produce_resources`. La task `border_shrink`/
   `CityBehCheckAttackZone` (ai/behaviours/CityBehCheckAttackZone.cs:6-60) mantiene
   `city.target_attack_city` + `target_attack_zone` (¡elige edificio aleatorio de la ciudad
   enemiga!, :42-47) si `isOkToSendArmy()`, buscando la ciudad en guerra **más cercana**
   (`findTargetCity`, :52-68, squared dist).
4. **Guerrero individual**: las decisiones `warrior_army_leader_move_to_attack_target`
   (p3 w2, con `task_verifier` BehVerifierAttackZone,
   BehaviourTaskActorLibrary.cs:1461-1479) y `warrior_army_follow_leader` (p3 w5 cd1,
   isSameIsland con el capitán, DecisionsLibrary.cs:175-204) mueven el ejército. El capitán
   marcha; el resto sigue. `isAbleToSkipPriorityLevels`=false para guerreros con orden de
   ataque (Actor.cs:4368-4375) = no se distraen.

La diplomacia pasiva corre en `DiplomacyManager.update` cada **2 s** (DiplomacyManager.cs:72-93):
recalcula `power = warriors*2 + cities*5 + 1` (:111) y ordena superpotencias. Las relaciones
(opinión) viven en `DiplomacyRelation` por par de reinos (:296-323).

---

## 6. Arquitectura mínima viable para TU juego (vanilla JS / Godot)

### 6.1 Qué copiar LITERAL (el 20% que da el 80%)

1. **Job → Task → Action + BehResult de 8 valores.** Un array de acciones por task, un
   `switch` sobre el resultado. Es el corazón y es ~100 líneas.
2. **El job del ciudadano como bucle decide-y-ejecuta**: `[make_decision, ...maintenance]`.
3. **El motor de decisiones**: lista de candidatos con `{id, weight|weightFn, cooldown,
   layer, flags, checkFn, task}` + softmax-ruleta + capas. ~150 líneas.
4. **Cooldowns como timestamps de mundo + inicialización random** (anti-sincronía).
5. **La task-puente** (`forceTask` desde una acción): mini-decisiones binarias sin pasar por
   softmax (dormir dentro/fuera, reproducir dentro/fuera).
6. **Dirty-flag de stats + re-registro de decisiones al recalcular** (personalidad dinámica).
7. **Personalidad = assets que AÑADEN decisiones** (traits/statuses/profesión), no árboles if.

### 6.2 Qué SIMPLIFICAR sin perder el alma

| WorldBox | Tu versión | Por qué |
|---|---|---|
| 8 BehResult | 5 (Continue, Stop, Repeat, Restart, Skip) | StepBack/ImmediateRun son niche; añádelos si algo los pide |
| 127 decisiones | 15-30 para empezar | la gracia es el motor, no el volumen |
| 5 capas Maslow | 3-4 (Idle / Normal / Need / Critical) | mismo efecto con menos tuning |
| 84 lambdas | flags booleanas primero | `only_hungry/only_adult/...` cubren el 80%; lambda sólo para lo raro |
| batches paralelos + skips | update por frame con budget (N decisiones/frame) | en JS single-thread: cola FIFO de "pendientes de decidir" |
| rate counters por embudo | console.count o histograma simple | déjalo instrumentado desde el día 1, es el mejor debug |
| A* por regiones + split path | A* simple con caché por chunk | el split-path es para barcos/lava |

### 6.3 Snippet 1 — el motor de decisiones (vanilla JS)

```js
// ==== DECISION ENGINE (adaptado de UtilityBasedDecisionSystem.cs) ====
const LAYER = { IDLE:0, NORMAL:1, NEED:2, CRITICAL:3 };   // "Maslow"
const CRITICAL_LAYER = LAYER.CRITICAL;

const DECISIONS = [
  { id:'random_move',  layer:LAYER.IDLE,    w:0.2, cd:1,  task:'random_move' },
  { id:'eat',          layer:LAYER.NEED,    w:2.6, cd:10, only_hungry:true, task:'go_eat',
    check: a => a.city && a.city.hasFood() },
  { id:'sleep',        layer:LAYER.NORMAL,  w:0.8, cd:90, only_safe:true, task:'decide_where_to_sleep' },
  { id:'work',         layer:LAYER.NEED,    cd:50, task:'find_job',
    w: a => a.starving ? 0.3 : (a.hungry ? 1 : 2) },          // weight_calculate_custom
  { id:'run_to_water', layer:LAYER.CRITICAL,w:5,   cd:1,  task:'run_to_water',
    check: a => a.onFire },
];

function chooseDecision(actor, now) {
  // 1. registrar candidatos (listas base + concedidas por traits/statuses/profesión)
  let pool = DECISIONS.concat(actor.grantedDecisions);   // ← "personalidad"
  // 2. 20% de saltarse capas (irracionalidad); critical SIEMPRE las fuerza
  let useLayers = Math.random() < 0.8;
  let highest = 0; const byLayer = [];
  pool = pool.filter(d => {
    if (d.cd && now - (actor.cdAt[d.id] ?? -1e9) < d.cd) return false; // cooldown
    if (actor.disabled[d.id]) return false;                             // jugador
    if (d.only_hungry && !actor.hungry) return false;                   // flags
    if (d.only_safe  && actor.fighting) return false;
    if (d.check && !d.check(actor)) { if (d.cdOnFail) actor.cdAt[d.id] = now; return false; }
    if (d.layer === CRITICAL_LAYER) useLayers = true;
    if (useLayers && d.layer < highest) return false;                   // capas Maslow
    if (d.layer > highest) highest = d.layer;
    (byLayer[d.layer] ??= []).push(d);
    return true;
  });
  if (pool.length === 0) return null;
  const src = useLayers ? byLayer[highest] : pool;
  // 3. softmax + ruleta  (calculateChances/chooseBestAction, :229-263)
  const chances = src.map(d => Math.exp(typeof d.w === 'function' ? d.w(actor) : d.w));
  let roll = Math.random() * chances.reduce((s, c) => s + c, 0);
  for (let i = 0; i < src.length; i++) { roll -= chances[i]; if (roll < 0) return src[i]; }
  return src[src.length - 1];
}

function decide(actor, now) {
  if (actor.statsDirty) { setTask(actor, 'wait'); return; }      // guard (DecisionHelper.cs:8)
  const d = chooseDecision(actor, now);
  if (!d) return;
  actor.cdAt[d.id] = now;                                        // cooldown al elegirse
  setTask(actor, d.task ?? d.id);                                // LA decisión
}
```

### 6.4 Snippet 2 — el motor Job→Task→Action (vanilla JS)

```js
// ==== BEHAVIOUR ENGINE (adaptado de AiSystem.cs run(), :245-309) ====
const BEH = { CONTINUE:'continue', STOP:'stop', REPEAT:'repeat',
              RESTART:'restart', SKIP:'skip' };

const TASKS = {
  random_move: [ findRandomTile, goToTile, randomWait(1,3) ],
  go_eat:      [ findFood, goToTile, eatAnim, eat, wait(1,5) ],
  // task-puente: decide y fuerza otra task SIN softmax (BehDecideWhereToSleep.cs)
  decide_where_to_sleep(a) {
    forceTask(a, a.hasHome ? 'sleep_inside' : 'sleep_outside'); return BEH.SKIP;
  },
  sleep_inside:[ goHome, enterBuilding, trySleep ],
};

function runAI(actor) {
  if (!actor.task) pickNextTask(actor);              // job list / make_decision loop
  const t = TASKS[actor.task]; if (!t) { actor.task = null; return; }
  if (typeof t === 'function') { t(actor); return; } // task-puente
  if (actor.ai >= t.length) { actor.task = null; return; }   // agotada
  const res = t[actor.ai](actor) ?? BEH.CONTINUE;    // UNA acción por tick
  switch (res) {
    case BEH.CONTINUE: actor.ai++; break;
    case BEH.STOP:     actor.task = null; break;
    case BEH.REPEAT:
    case BEH.SKIP:     break;                          // repetir la misma acción
    case BEH.RESTART:  actor.ai = 0; actor.restarts++; break;
  }
}

function setTask(actor, id, clean = true) {           // (AiSystem.cs:139-160)
  if (clean) clearTargets(actor);
  actor.task = id; actor.ai = 0; actor.restarts = 0; actor.taskStart = worldTime;
}
// El job del ciudadano:  const JOB_CITIZEN = ['make_decision','check_city'];
```

Ejemplo de acción atómica (Beh* en funciones):

```js
function goToTile(a) {                                  // (BehGoToTileTarget.cs:18-27)
  if (!a.tileTarget) return BEH.STOP;                   // null_check del setupErrorChecks
  return startPath(a, a.tileTarget) ? BEH.CONTINUE : BEH.STOP;
}
function randomWait(min=0, max=1) { return a => { a.wait = min + Math.random()*(max-min); return BEH.CONTINUE; }; }
```

### 6.5 Snippet 3 — Godot (GDScript) del selector

```gdscript
# decision_engine.gd — traducción de UtilityBasedDecisionSystem.useOn()
enum Layer { IDLE, NORMAL, NEED, CRITICAL }

func use_on(actor: Node, now: float) -> Dictionary:
    var pool := _register_candidates(actor)          # listas base + concedidas
    var use_layers := randf() < 0.8
    var highest := 0
    var by_layer := {}
    var kept := []
    for d in pool:
        if now - actor.cd_at.get(d.id, -1e9) < d.cooldown: continue
        if actor.disabled_decisions.has(d.id): continue
        if d.get("only_hungry", false) and not actor.is_hungry(): continue
        if d.has("check") and not d.check.call(actor): continue
        if d.layer == Layer.CRITICAL: use_layers = true
        if use_layers and d.layer < highest: continue
        highest = max(highest, d.layer)
        if not by_layer.has(d.layer): by_layer[d.layer] = []
        by_layer[d.layer].append(d)
        kept.append(d)
    if kept.is_empty(): return {}
    var src := by_layer[highest] if use_layers else kept
    var chances := []
    var total := 0.0
    for d in src:
        var v = d.weight if typeof(d.weight) == TYPE_FLOAT else d.weight_fn.call(actor)
        var c = exp(v)
        chances.append(c)
        total += c
    var pick := randf() * total
    for i in chances.size():
        pick -= chances[i]
        if pick < 0.0: return src[i]
    return src.back()
```
Nota Godot/JS: `exp(w)` rebota rápido (w=5 → e^5≈148; w=50 → overflow). WorldBox vive con
weights ≤ 5, así que `e^w` directo es seguro. Si tus pesos crecen, usa el truco
estándar `exp(w - max_w)` (divide todo por e^max, la ruleta no cambia).

### 6.6 Performance (cómo simula miles WorldBox)

- **Batches con contenedores por categoría** (BatchActors.cs:7-40): 20 colas distintas
  (c_make_decision, c_stats_dirty, c_update_movement…). Un actor entra en la cola del sistema
  que le toca, no se iteran todos los actores para todo.
- **Random tick skips** (Batch.cs:55-69: `current_skips = randomInt(0, random_tick_skips)`):
  p.ej. `b3_findEnemyTarget` salta hasta 5 ticks (BatchActors.cs:65); `u7` cada 20 (:61).
  b6_0 (decisiones) NO salta — pero su cola sólo tiene a los encolados.
- **Una acción por actor por tick** (AiSystem.run). Las esperas son `timer_action` que se
  descuenta en el update general (Actor.cs:9353-9356), no en la IA.
- **Stats recalculados sólo con dirty-flag**; sprites sólo de visibles (BatchActors.cs:93-133).
- Para NEM/JS: mantén una **cola de "pending decisions"** con presupuesto por frame
  (p.ej. 32 decisiones/frame) — reproduc exactamente el desacoplamiento enqueue/batch.

### 6.7 Errores comunes (que WorldBox ya resolvió)

1. **Usar argmax** en vez de softmax-ruleta: NPCs robóticos y predecibles. La
   estocasticidad ES el feature (un ciudadano hambriento a veces lee).
2. **Cooldowns en ticks** en vez de tiempo de mundo: al cambiar la velocidad del juego, la IA
   se degrada. WorldBox usa timestamps de mundo (Actor.cs:4911-4924).
3. **Arrancar todos los cooldowns a 0**: "olas" de decisiones sincronizadas cada N ticks
   (lag spikes). `setupRandomDecisionCooldowns` (Actor.cs:4926-4939) las desincroniza.
4. **Chequeos carados dentro del sorteo**: la lambda `action_check_launch` debe ser BARATA
   (utility system la llama cada vez); lo caro va dentro de la task (que falla con Stop y
   cooldown_on_launch_failure evita reintentos).
5. **Decidir cada tick fijo**: decide cuando la task TERMINA (cadencia natural = duración de
   conducta). Un timer fijo de 0.5 s con 10K NPCs = CPU muerto y conductas cortadas.
6. **Un BT por NPC con condiciones duplicadas**: los flags de DecisionAsset
   (only_hungry/only_safe/adult…) se evalúan con un struct cacheado por pasada
   (DecisionChecks.cs:31-41) — 1 cálculo de isHungry para TODAS las decisiones.
7. **Pérdida de cooldown al fallar el launch**: sin `cooldown_on_launch_failure`, cada tick
   re-ejecutas la lambda que falló.
8. **Olvidar el guard de stats sucios** (DecisionHelper.cs:8-12): decidir con stats a medias
   produce decisiones con la mitad de la personalidad aplicada.
9. **Capas duras sin válvula de escape**: sin el 20% de "skip layers", los NPCs nunca hacen
   cosas "irracionales" y el mundo se ve mecánico. (Y la excepción militar de
   isAbleToSkipPriorityLevels es la contraparte: en combate, disciplina.)
10. **Hardcodear personalidad**: la personalidad debe ser suma de assets (traits conceden
    decisiones). Si `if (actor.hasTrait("thief")) steal()` está en tu motor, ya perdiste la
    extensibilidad.

### 6.8 Checklist de implementación (orden recomendado)

- [ ] Motor Job→Task→Action + 5 BehResult (día 1: ya tienes NPCs deambulando)
- [ ] Task puente (`forceTask`) — mini-decisiones binarias
- [ ] Catálogo de decisiones data-driven (JSON), 10-15 decisiones
- [ ] Cooldowns timestamp + init random
- [ ] Flags baratos (only_hungry, only_adult, only_safe) + 2-3 lambdas
- [ ] Softmax-ruleta + capas Maslow (3-4) + critical
- [ ] Traits/profesión/status que AÑADEN decisiones (registerDecisions)
- [ ] Dirty-flag de stats → re-registro
- [ ] UI de "neuronas" para debug/desarrollo (ver factores/chances como WorldBox:
      `getFactorString`/`getChanceString`, UtilityBasedDecisionSystem.cs:277-287)
- [ ] Presupuesto por frame de decisiones + rate counters del embudo
- [ ] Reproducción/diplomacia: SÓLO después de que el core funcione — son catálogos encima

---

## 7. Bonfire: el tercer referente (BF1 FSM + BF2 cascada GOAP)

> Análisis completo con RVAs: `bonfire1/docs/NPC_AI.md` (iOS 2.2, binario limpio), `bonfire2/docs/NPC_AI.md` (Android v1.64.0.8, ⚠️ menu mod: estructura fiable, cifras de balance con posible sesgo) y `bonfire/docs/COMPARATIVA.md` (tabla 4 referentes). Lo que sigue son las lecciones que Bonfire aporta y que WorldBox/Final Outpost NO cubren.

### 7.1 Día/noche estricto como ESTRUCTURA de la decisión (no ambiente)

En WorldBox la decisión ignora la fase del día; en Bonfire la fase MANDA:
- **BF1**: `JobData.canWork[4]` (bool por fase Night/Dawn/Day/Dusk, dump.cs L143387) + `OnDayPhaseChange` es el tick central de la IA (hambre++ al anochecer, energía ±1 por fase, RVA 0xB1F60). Cada fase dura exactamente el 25% del ciclo (RVA 0xC7ED0).
- **BF2**: mismo `canWork[4]` (JobDetails, L308576) + día de **300s hardcodeado** (L307092) y asalto con reloj: aviso 19:00, ataque 21:00, retirada 02:00 (MonsterManager consts, L303165). El peligro es LEGIBLE: el jugador mira la hora y se prepara.
- **Lección NEM**: la cascada de prioridad de Bonfire 2 es `EatFood → (agotado? SleepInHut|SleepByBonfire) → planDelOficio[1..6]` (RVA 0x1528744, decodificado completo). Primero necesidades, luego oficio, y solo si `canWork[fase]`. Esto cubre el 90% del comportamiento creíble de un aldeano SIN utility scoring.

### 7.2 Roles por ASIGNACIÓN + árbol de progresión de oficios (agency del jugador)

WorldBox no deja al jugador dirigir a un NPC concreto; Bonfire vive de eso:
- **BF1**: 18 oficios con `JobData.upgradeFrom` (árbol de profundidad 1) + `requiredBuilding`/`requiredResource` (RVA 0xE7404: `CanAssignJob` decodificado). Wanderer = raíz; cada job declara su padre.
- **BF2**: 25 oficios (Jobs enum L308514, con `ShipCrew=12` y `ShipBuilder=17`), cada agente con `assignedHome` + `assignedBuilding` (AIAgent L302340) — el hogar y el taller asignados se serializan (WorkerData L315796).
- **Lección NEM**: cuando el elenco es <60, la asignación explícita del jugador es más satisfactoria que la emergencia. El gate de "puedes coger este oficio" = checklist de edificio/recurso, no árbol de tecnologías.

### 7.3 XP por acción completada (economía = progresión)

- **BF2**: `AIAgent::OnFinishAction(action, xpGain=1)` → `GainXP` (RVA 0x5B6D50); nivel N cuesta **N×30 XP** (RVA 0x1532708). Trabajar ES subir nivel. `ApplyLevelUp(str,agi,int)` repartido por el jugador.
- **Lección NEM**: cualquier acción terminada (talar, cocinar, patrullar) da XP → nunca hay "tiempo muerto"; el loop de supervivencia y el de progresión son EL MISMO loop.

### 7.4 Exploración con riesgo explícito (BF1) → mapa mundial (BF2)

- **BF1**: expedición = dado puro en corutina (RVA 0x110050): `Random.Range(1,100) > 39` → nueva ciudad (≈60%), si no el explorador MUERE; la PRIMERA expedición está garantizada (`discoveredCities.Count < 1`); vuelta en `gameDays + 2` (RVA 0x10FC00). Gestionar riesgo, no simularlo.
- **BF2**: mapa mundial 50×50 tiles con A* (`ShipController` L316694, consts 5/250/50/10), islas de 4 tipos (trade/dungeon/quest/home), `TradeRoute` con `numberOfTrades` que se agota (L315759), tripulación como oficio (`ShipCrew`), y **el asalto de monstruos llega EN BARCO** (MonsterManager 0xC).
- **Lección NEM**: "enviar a alguien fuera" es la decisión más tensa del género — hazla legible (dado con % visible o mapa con costes) y con coste de oportunidad (pierdes un trabajador N días).

### 7.5 Flow fields + coste dinámico (el movimiento de BF2)

- `FlowField` (L302961): un campo de flujo POR TIPO de destino, con `isDirty`, recalculado en **Unity Jobs** (`JobHandle` + `ScheduleBatchedJobs` en GameController::Update RVA 0x4661DC), y el coste incluye `visibleWorkerPositions, thiefPositions, attackingMonsterPositions, animalPositions, corpsePositions` (firma de `Recalculate`) — **la evitación de colisiones es gratis**: el propio gradiente separa a los agentes.
- Round-robin de 3 frames (workers/animales/monstruos, RVA 0x466054 contador `%3`) — el coste de IA se reparte por frame.
- **Lección NEM**: para ~50 agentes, BFS→flow field por destino (recalcula 1 por frame) es más simple y escalable que A* por agente. Para miles, WorldBox (A* + regiones) sigue siendo la referencia.

### 7.6 Patrones de estructura que valen para NEM

| Patrón | Evidencia Bonfire | Cómo llevarlo a JS |
|---|---|---|
| Action-array indexada por enum | BF1 `actions[(int)state].OnStart()` RVA 0xB0CE8 | `const ACTIONS[state.id] = {onStart, onExit, check}` |
| Interfaces duales | `AIInterface` (actor) + `ICharacterManager` (mundo) BF1 L136727/L142919; BF2 AIAgent con `myManager` + `myDungeonManager` L302340 | mismo agente dentro/fuera (mazmorra, campamento) cambiando el manager |
| Pool de actores | BF1 stacks vivo/muerto/huesos (WorkerManager L148721) | `recycled: []` + `SetActive(false)` |
| Evento narrativo desde stats | BF1 trait≠Honest → `turnIntoThiefCheck` al anochecer (RVA 0xB2084) | cron nocturna que consulta stats y muta roles |
| Save a mitad de acción | BF2 `WorkerData.isExecutingAction + currentActionType` L315796 | serializar el índice de acción + fase de corutina |
| Combate legible | BF1 `max(daño−armadura,0)` RVA 0xB0B2C; BF2 `daño−armorBase−armorItem` + TowerGuard esquiva 50% RVA 0x5B5600 | fórmulas de 1 línea en HUD |

### 7.7 Qué NO copiar de Bonfire

- FSM de 41 estados sin jerarquía (BF1) — se vuelve rígida al crecer; la cascada de BF2 la sustituyó en la secuela.
- Corutinas como lógica de negocio (BF1) — difícil de serializar/parar; BF2 movió la elección al manager en batch.
- El `GoapPlanner` de BF2 está VACÍO (L303090, solo `.ctor`) — el "GOAP" es una cascada de prioridades. No implements un planner real por esto.

---

## 8. Mapa de archivos (por si quieres profundizar)

| Sistema | Archivo | Qué mirar |
|---|---|---|
| Decisión (enqueue) | `BehMakeDecision.cs` | 13 líneas, todo el truco |
| Batch pipeline | `BatchActors.cs:45-78` | orden de fases |
| Decisión (core) | `UtilityBasedDecisionSystem.cs` | useOn/register/calculate/choose |
| Puente decisión→task | `DecisionHelper.cs` | stats-dirty guard + setTask |
| Motor ejecutor | `AiSystem.cs` | run(), BehResult switch, setTask |
| Catálogo | `DecisionsLibrary.cs` | 127 decisiones, 2188 líneas |
| Estructura decisión | `DecisionAsset.cs` | campos + isPossible ×2 (Actor y checks cacheados) |
| Capas | `NeuroLayer.cs`, `NeuralLayerLibrary.cs` | 5 capas + critical |
| Cooldowns | `Actor.cs:4900-4963` | cooldowns + disabled + setTask |
| Personalidad | `Actor.cs:5073-5193` | registerDecisions |
| Stats dirty | `Actor.cs:1747-1894` | updateStats |
| Jobs | `ActorJobLibrary.cs`, `CitizenJobLibrary.cs`, `CityJobLibrary.cs`, `KingdomJobLibrary.cs` | wiring |
| Tasks→Beh | `ai/behaviours/BehaviourTaskActorLibrary.cs` | 2860 líneas de wiring |
| Reproducción | `DecisionsLibrary.cs:858-1058`, `BehCheckReproductionBasics.cs`, `BehSexualReproductionTry.cs`, `ai/behaviours/BehCheckForBabiesFromSexualReproduction.cs` | embudo |
| Hambre | `Actor.cs:1376-1448, 3006-3044`, `BatchActors.cs:135-156`, `BehCheckNeeds.cs` | números |
| Guerra/diplomacia | `DiplomacyHelpers.cs`, `DiplomacyManager.cs`, `PlotsLibrary.cs:430-478`, `ai/behaviours/CityBehCheckAttackZone.cs` | quién decide |
| UI neuronas | `NeuronsOverview.cs`, `NeuronElement.cs` | disable por jugador |

*(rutas relativas a `worldbox/csharp-0.51.2/`)*
