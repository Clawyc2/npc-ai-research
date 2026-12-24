// =====================================================================
// BehMakeDecision_decisions.cs — LA CAPA DE DECISIONES de WorldBox
// Cómo decide un ciudadano/criatura QUÉ hacer (PC 0.51.2, con evidencia)
// =====================================================================
//
// FUENTES (evidencia verificable):
//   [PC]  decompiled/worldbox-distillation/原包/api/raw_game_api.types.jsonl
//         (Assembly-CSharp PC 0.51.2 build 719 — cuerpos IL completos, MIT)
//         → líneas de cada clase citadas como [PC L###]
//         (índice de líneas del JSONL: BehMakeDecision=1071, Actor=579,
//          ActorAsset=590, BatchActors=866, DecisionAsset=262,
//          DecisionHelper=264, DecisionsLibrary=265,
//          UtilityBasedDecisionSystem=1150, DecisionChecks/ProfessionAsset=137)
//   [AND] decompiled/il2cpp/dump.cs (Android 0.22.21, IL2CPP, sin cuerpos)
//   [ASM] worldbox/apk/lib/arm64-v8a/libil2cpp.so desensamblado con
//         aarch64-linux-gnu-objdump (RVA→offset: vaddr = fileoff + 0x1000)
//   [IL]  offsets IL_XXXX de los cuerpos [PC] ( Literales )
//
// CONCLUSIÓN ANDROID: BehMakeDecision NO existe en Android 0.22.21.
//   grep "BehMakeDecision|MakeDecision|DecisionAsset|DecisionsLibrary|
//         UtilityBasedDecisionSystem|DecisionHelper" dump.cs → 0 matches.
//   grep "c_make_decision|b6_0_|b55_|_decision_cooldowns|_last_decision_id"
//         dump.cs → 0 matches.
//   El BatchActors ofuscado Android (cddbccccbcedecdcebdcccd, dump.cs
//   L38160-38201) tiene 16 contenedores bcdcbdecbecebecdbebbbbe<Actor>
//   (0x78..0xE8); el PC tiene 17 (+l_parallel_update_sprites): el
//   contenedor extra de PC es c_make_decision. La capa de decisions se
//   añadió DESPUÉS de 0.22.21. Lo que hace Android en su lugar está
//   decodificado abajo ("ANDROid 0.22.21 — el mecanismo real").
//
// NOTA DE FIDELIDAD: los pseudocódigos "limpios" son reconstrucción
// exacta de las ramas (polaridad de brtrue/brfalse verificada contra el
// IL crudo); las tablas y lambdas son extractos literales del IL.
// =====================================================================

// =====================================================================
// A. LA CADENA PC — de BehMakeDecision al setTask
// =====================================================================
//
// Resumen del flujo (todo verificado abajo):
//
//   ActorManager → Batch`1.runUpdater → jobs registrados en orden:
//   ... b5_checkPathMovement → b6_0_updateDecision → b55_updateNaturalDeaths
//   → b6_updateAI → u10_checkSmoothMovement ...
//        (BatchActors::createJobs, IL_0264-0x2e1: putJob/addJob en ese orden)
//
//   1. El JOB del ciudadano es "unit_citizen" con tasks
//      [make_decision, check_city_destroyed]
//      (ActorJobLibrary::initJobsCivs — pseudo/ActorJobLibrary_jobs.cs L6-8).
//      O sea: el ciudadano PC SIN oficio delega TODA su conducta a la capa
//      de decisions; el motor Job→Task→Action queda como ejecutor.
//      (También usan make_decision los jobs "attacker", "decision" (mobs)
//      y "skeleton_job".)
//
//   2. Task "make_decision" = 1 acción: BehMakeDecision
//      (BehaviourTaskActorLibrary::init, IL_1006-1043:
//       id="make_decision", icon "ui/Icons/actor_traits/iconStupid",
//       addBeh(new BehMakeDecision())).
//
//   3. BehMakeDecision::execute(actor) — 12 instrs IL:
//
        public override BehResult execute(Actor pActor)   // [PC L1071]
        {
            if (pActor.isEgg()) return BehResult.Stop;      // IL_0000-0009 (ldc.i4.1)
            pActor.batch.c_make_decision.Add(pActor);       // IL_0010-0022
            return BehResult.Stop;                          // IL_0027-0028
        }
//      BehMakeDecision NO decide nada: sólo encola al actor en el
//      contenedor del batch y corta la task (Stop → siguiente task del job
//      = check_city_destroyed → vuelve a make_decision… ciclo).
//      ¡OJO al orden!: el enqueue ocurre durante b6_updateAI (fase posterior);
//      la cola la drena b6_0_updateDecision en el SIGUIENTE update del batch
//      → latencia de 1 tick entre "encolar" y "decidir" (pipelining).
//
//   4. El job de batch b6_0_updateDecision drena la cola (36 instrs IL):
//
        public void b6_0_updateDecision()                  // [PC L866] BatchActors
        {
            check(_cur_container);                          // IL_0000: refactor contenedor
            if (get_world().isPaused()) return;             // IL_0007-000e
            Actor[] arr = _array;  int n = _count;          // IL_0015-001d (c_make_decision)
            for (int i = 0; i < n; i++)                     // IL_001f-0046
                arr[i].b6_0_updateDecision(_elapsed);       // IL_0026-002f callvirt
            _cur_container.Clear();                         // IL_0041
        }
//
//   5. Actor::b6_0_updateDecision(elapsed) — 27 instrs IL:
//
        internal void b6_0_updateDecision(float pElapsed)  // [PC L579] Actor
        {
            if (_update_done) return;                       // IL_0001-0008
            if (_beh_skip) return;                          // IL_000a-0011
            if (get_is_unconscious()) return;               // IL_0013-001a
            if (_has_status_possessed) return;              // IL_001c-0023
            if (!asset.has_ai_system) return;               // IL_0025-0031 (brtrue→decide)
            DecisionHelper.makeDecisionFor(this, ref _last_decision_id); // IL_0032-0039
        }
//
//   6. DecisionHelper::makeDecisionFor(actor, out string) — 45 instrs IL:
//
        public static bool makeDecisionFor(Actor pActor, out string pID) // [PC L264]
        {
            pID = "";                                       // IL_0000-0006
            if (pActor.isStatsDirty()) {                    // IL_0007-000d
                pActor.setTask("wait", true, false, false); // IL_000f-0018 (fallback neutro)
                return false;                               // IL_001d-001e
            }
            DecisionAsset d = decision_system.useOn(pActor, /*pGameplay*/true); // IL_001f-002b
            if (d == null) return false;                    // IL_002c-0030
            pID = d.id;                                     // IL_0031-0038
            string task = d.id;                             // IL_0039-003f
            if (!String.IsNullOrEmpty(d.task_id))           // IL_0040-004b
                task = d.task_id;                           // IL_004d-0053
            pActor.setTask(task, true, false, false);       // IL_0054-0059  ← LA DECISIÓN
            return true;                                    // IL_005e-005f
        }
//      "Tomar una decisión" = elegir un task_id del BehaviourTaskActorLibrary
//      y hacer setTask(). Si la decisión no tiene task_id, SE USA SU PROPIO
//      id como task id (decision id == task id en la mayoría).
//      setTask inyecta la task; al terminar (setTaskBehFinished) el motor
//      vuelve al job (make_decision) y se re-decide. El "wait" de stats
//      sucios evita decidir con stats a medio recalcular (updateStats
//      reconstruye decisions[]).
//
//   7. El estático: DecisionHelper.decision_system = new
//      UtilityBasedDecisionSystem() (.cctor IL_0000-0011).
//
// =====================================================================
// B. UtilityBasedDecisionSystem — el cerebro utility [PC L1150]
// =====================================================================
// Campos: MAX_POSSIBLE_DECISIONS, _actions[], _factors[], _chances[],
// _all_assets[], _counter_all_assets, _counter_possible, _highest_priority,
// _priority_array[NeuroLayer][], _priority_array_counters[], _do_priority_levels.
//
// ---- useOn(Actor, bool pGameplay) — 67 instrs IL ----
        public DecisionAsset useOn(Actor pActor, bool pGameplay)
        {
            clear();                                        // IL_0000-0001
            ActorAsset asset = pActor.asset;                // IL_0006-000c
            if (pActor.isAbleToSkipPriorityLevels())        // IL_000d-0013
                _do_priority_levels = Randy.randomChance(0.8f); // IL_0015-0020  ¡80%!
            else
                _do_priority_levels = true;                 // IL_0027-0029
            registerBasicDecisionLists(pActor, pGameplay);  // IL_002e-0031
            if (asset.hasDecisions())                       // IL_0036-003c
                registerDecisionArray(pActor, asset.getDecisions(),
                    asset.get_decisions_counter(), pGameplay); // IL_003e-004d
            if (pActor.decisions_counter > 0)               // IL_0052-0059
                registerDecisionArray(pActor, pActor.decisions,
                    pActor.decisions_counter, pGameplay);   // IL_005b-006a
            calculateFactors(pActor);                       // IL_006f-0071
            if (_counter_possible == 0) return null;        // IL_0076-007f
            if (pGameplay) {                                // IL_0080-0081
                DecisionAsset d = chooseBestAction(1f);     // IL_0083-0099
                pActor.setDecisionCooldown(d);              // IL_009a-009f (¡solo gameplay!)
                return d;                                   // IL_00a4-00a5
            } else {  // simulación (runSimulation / pestaña Mind)
                calculateChances(1f);                       // IL_0083-0089
                return chooseBestAction(1f);                // IL_008e-0099
            }
        }
//
// ---- registerBasicDecisionLists(Actor, bool) — 56 instrs IL ----
//      qué listas base entran al sorteo según el tipo de actor:
        public void registerBasicDecisionLists(Actor pActor, bool pGameplay)
        {
            var lib = AssetManager.decisions_library;       // IL_0012-0016
            if (!pActor.asset.is_boat)                      // IL_0000-000e
            {
                if (pActor.isAnimal())
                    registerDecisionArray(pActor, lib.list_only_animal, -1, pGameplay);  // IL_0014-0021
                if (pActor.isKingdomCiv())
                    registerDecisionArray(pActor, lib.list_only_civ, -1, pGameplay);     // IL_0022-002f
                if (pActor.hasCity())
                    registerDecisionArray(pActor, lib.list_only_city, -1, pGameplay);    // IL_0030-003d (lista VACÍA en 0.51.2, ver linkAssets)
                if (pActor.isBaby())
                    registerDecisionArray(pActor, lib.list_only_children, -1, pGameplay);// IL_003e-004b
                registerDecisionArray(pActor, lib.list_others, -1, pGameplay);           // IL_004c-0056
            }
        }
//      Un CIUDADANO recibe: list_only_civ + list_others (+list_only_children si bebé).
//      list_others = decisiones NO-unique sin flag de lista (linkAssets IL_00ac-00b0).
//
// ---- registerDecisionArray(Actor, DecisionAsset[], len, gameplay) — 21 instrs ----
        public void registerDecisionArray(Actor a, DecisionAsset[] arr, int pLength, bool pGameplay)
        {
            if (pLength == -1) pLength = arr.Length;        // IL_0000-0009
            if (pGameplay) registerDecisionArrayGameplay(a, arr, pLength, pGameplay);
            else            registerDecisionArraySimulation(a, arr, pLength, pGameplay); // IL_000c-0021
        }
//
// ---- registerDecisionArrayGameplay — 119 instrs IL (EL FILTRO) ----
        void registerDecisionArrayGameplay(Actor a, DecisionAsset[] arr, int length, bool pGameplay)
        {
            var layers = AssetManager.neural_layers.layers_array; // IL_0000-000a
            DecisionChecks checks; checks.ctor(a);          // IL_000b-0013 (8 bools precalculados)
            for (int i = 0; i < length; i++) {              // IL_0014-0128
                DecisionAsset d = arr[i];                   // IL_001a-001d
                if (_do_priority_levels &&
                    d.priority_int_cached < _highest_priority) continue;   // IL_001e-0037
                if (a.isDecisionOnCooldown(d.decision_index, d.cooldown)) continue; // IL_0037-004a
                if (!a.isDecisionEnabled(d.decision_index)) continue;      // IL_004f-005b (toggle del jugador)
                if (!d.isPossible(checks)) continue;        // IL_0060-0068 (flags de DecisionAsset)
                if (d.action_check_launch != null &&
                    !d.action_check_launch.Invoke(a)) {     // IL_006d-0081 (lambda custom)
                    if (d.cooldown_on_launch_failure)
                        a.setDecisionCooldown(d);           // IL_0083-0095
                    continue;                               // IL_0095
                }
                _all_assets[_counter_all_assets++] = d;     // IL_009a-00b5
                if (layers[d.priority_int_cached].critical) // IL_00b6-00c3
                    _do_priority_levels = true;             // IL_00c5-00c7 (¡crítico fuerza prioridad!)
                if (_do_priority_levels &&
                    d.priority_int_cached > _highest_priority)
                    _highest_priority = d.priority_int_cached; // IL_00cc-00e9
                _priority_array[d.priority_int_cached]
                    [_priority_array_counters[d.priority_int_cached]++] = d; // IL_00ee-0123
            }
        }
//
// ---- registerDecisionArraySimulation — 55 instrs IL (modo rápido, sin cooldowns) ----
        void registerDecisionArraySimulation(Actor a, DecisionAsset[] arr, int length, bool pGameplay)
        {
            for (int i = 0; i < length; i++) {              // IL_0000-0055
                DecisionAsset d = arr[i];
                if (!d.isPossible(checks)) continue;        // IL_001d-0026 (solo el filtro estático)
                _actions[_counter_possible] = d;            // (usa _actions/_factors directos)
                _factors[_counter_possible] = d.has_weight_custom
                    ? d.weight_calculate_custom.Invoke(a)   // IL_0040-0058
                    : d.weight;
                _counter_possible++;
            }
        }
//
// ---- calculateFactors(Actor) — 28 instrs IL ----
        void calculateFactors(Actor a)
        {
            if (_do_priority_levels) {                      // IL_0001-0006
                // SOLO la capa de máxima prioridad entra al sorteo:
                calculateFactorsFrom(_priority_array[_highest_priority],
                    _priority_array_counters[_highest_priority], a);  // IL_0008-0038
            } else {
                calculateFactorsFrom(_all_assets, _counter_all_assets, a); // IL_0026-0038
            }
        }
//
// ---- calculateFactorsFrom(arr, count, actor) — 48 instrs IL ----
        void calculateFactorsFrom(DecisionAsset[] arr, int count, Actor a)
        {
            for (int i = 0; i < count; i++) {               // IL_0000-0052
                _actions[_counter_possible] = arr[i];
                _factors[_counter_possible] = arr[i].has_weight_custom
                    ? arr[i].weight_calculate_custom.Invoke(a)  // IL_0012-0029 (peso dinámico)
                    : arr[i].weight;                        // IL_0011
                _counter_possible++;
            }
        }
//
// ---- calculateChances(float temperature) — 36 instrs IL (SOFTMAX) ----
        void calculateChances(float pTemperature)
        {
            for (int i = 0; i < _counter_possible; i++) {   // IL_0017-003f
                float f = _factors[i];                      // IL_0019-001c
                _chances[i] = (float)Math.Pow(2.718281828459045, // e
                    f * pTemperature);                      // IL_001e-0032  e^(w*T)
            }
        }
//      Temperatura usada: siempre 1f (IL_0084 ldc.r4 1 en useOn).
//
// ---- sum() — 26 instrs IL ----
        float sum() { float s = 0; for (i<_counter_possible) s += _chances[i]; return s; }
//
// ---- chooseBestAction(float temperature) — 55 instrs IL (RULETA, no argmax) ----
        DecisionAsset chooseBestAction(float pTemperature)
        {
            calculateChances(pTemperature);                 // IL_000e-0010
            float roll = Randy.random() * sum();            // IL_0015-0021  uniforme[0,1)×Σ
            float cum = 0f;                                 // IL_0022-0027
            for (int i = 0; i < _counter_possible; i++) {   // IL_0033-004f
                cum += _chances[i];                         // IL_0035-003b
                if (roll < cum) return _actions[i];         // IL_003c-0044 (bge.un→sigue)
            }
            if (_counter_possible > 0)                      // IL_0051-0058
                return _actions[_counter_possible - 1];    // IL_005c-0066 (fallback)
            return null;                                    // IL_005a-005b
        }
//      → SOFTMAX ESTOCÁSTICO ponderado: la decisión con peso mayor es la más
//      probable, pero CUALQUIERA puede salir (vida/orgullo aleatorio).
//
// ---- clear() — 12 instrs IL ----
        void clear() { clearPriorityArray(); _counter_possible = 0;
                       _highest_priority = 0; _counter_all_assets = 0; }
//
// =====================================================================
// C. DecisionAsset — el dato de una decisión [PC L262]
// =====================================================================
// Campos (fields del JSONL):
//   action_check_launch : DecisionAction    (lambda bool (Actor) — condición custom)
//   weight              : float             (peso base del softmax)
//   has_weight_custom   : bool              (→ weight_calculate_custom)
//   weight_calculate_custom : DecisionActionWeight (lambda float (Actor))
//   task_id             : string            (task a ejecutar; si vacío → usa id)
//   decision_index      : int               (ordinal global, lo asigna linkAssets)
//   cooldown            : int (segundos mundo)
//   priority            : NeuroLayer (0-4)
//   cooldown_on_launch_failure : bool       (si la lambda falla → meter en cooldown)
//   only_special/unique/list_civ/list_baby/list_animal/only_adult/only_mob/
//   only_herd/only_sapient/only_safe/only_hungry/city_must_be_safe : bool
//   path_icon           : string (UI), cached_sprite, getFiringRate() = 1/cooldown Hz
//
// ---- DecisionAsset::isPossible(Actor) — 78 instrs IL (polaridad verificada) ----
        public bool isPossible(Actor pActor)
        {
            if (only_hungry && !pActor.isHungry()) return false;          // IL_0000-0011
            if (only_safe && pActor.isFighting()) return false;           // IL_0012-0023 ("safe"=no peleando)
            if (only_herd && !pActor.asset.follow_herd) return false;     // IL_0024-003a
            if (only_adult && !pActor.isAdult()) return false;            // IL_003b-004c
            if (only_mob && pActor.isKingdomCiv()) return false;          // IL_004d-005e ("mob"=salvaje)
            if (only_sapient && !pActor.isSapient()) return false;        // IL_005f-0070
            if (city_must_be_safe) {                                       // IL_0071-00ae
                if (pActor.inOwnCityBorders()
                    && (pActor.profession_asset != null && pActor.profession_asset.can_capture)
                    && pActor.get_current_zone().city != null
                    && pActor.get_current_zone().city.isInDanger())
                    return false;
            }
            return true;                                                  // IL_00b0
        }
//
// ---- isPossible(ref DecisionChecks) — 61 instrs IL (versión struct, misma lógica) ----
//   struct DecisionChecks { bool is_hungry, is_fighting, is_herd, is_adult,
//                           is_civ, is_sapient, city_is_in_danger, can_capture_city; }
//   (se precalcula UNA vez por sorteo en registerDecisionArray*.ctor IL_000b-0013)
//
// ---- getFiringRate() — 25 instrs IL ----
//   cooldown <= 0 → "N/A"; si no → (1f/cooldown) formateado "x.xxx Hz"/"x.xx Hz".
//
// =====================================================================
// D. COOLDOWNS por actor [PC L579]
// =====================================================================
// Actor: _decision_cooldowns : double[] (timestamp mundo), _decision_disabled : bool[]
// (el jugador puede apagar decisiones desde la pestaña Mind/Neurons).
//
        public bool isDecisionOnCooldown(int pIndex, double pCooldown)  // 25 instrs IL
        {
            double t = _decision_cooldowns[pIndex];         // IL_0001-0007
            if (t == 0) return false;                       // IL_0009-0016
            if (world.getWorldTimeElapsedSince(t) <= pCooldown) return true; // IL_0017-0026
            _decision_cooldowns[pIndex] = 0;                // IL_0026-0036 (auto-limpieza)
            return false;                                   // IL_0037
        }
        public void setDecisionCooldown(DecisionAsset pD)  // 12 instrs IL
        {
            if (pD.cooldown == 0) return;                   // IL_0001-0008
            _decision_cooldowns[pD.decision_index] = world.getCurWorldTime(); // IL_0009-0020
        }
        public bool isDecisionEnabled(int pIndex)           // 7 instrs IL
            => _decision_disabled[pIndex] == false;         // ldelem.u1; ceq
        public void clearDecisions()                        // 16 instrs IL
        {
            Array.Clear(_decision_cooldowns); Array.Clear(_decision_disabled);
            Array.Clear(decisions); decisions_counter = 0;
            _last_decision_id = String.Empty;
        }
//      setupRandomDecisionCooldowns() — 45 instrs IL (llamado al crear el actor):
        public void setupRandomDecisionCooldowns()
        {
            double now = world.getCurWorldTime();           // IL_0001-0007
            for (int i = 0; i < decisions_counter; i++) {   // IL_0013-0029
                DecisionAsset d = decisions[i];             // IL_0015-0019
                if (d.cooldown != 0)                        // IL_001a-001f
                    // desincroniza: arranca ya "a medio cooldown" (50%-100%):
                    _decision_cooldowns[i] = now - randomFloat(0.5f * d.cooldown, d.cooldown); // IL_0021-0040
            }
            timer_action = randomFloat(1f, 5f);             // IL_0045 (primer tick 1-5 s)
        }
//      → los actores NO deciden todos a la vez (anti-onda de decisiones).
//
// =====================================================================
// E. REGISTRO — de dónde salen las decisiones de un actor
// =====================================================================
//
// Actor.updateStats (1095 instrs IL; corre como job "update_stats" del batch,
// ver BatchActors::createJobs IL_0061-0073). Extracto verificado (offsets IL
// en bytes, del cuerpo):
//      decisions_counter = 0;                     // IL_0023 (al inicio del refresh)
//      batch.c_stats_dirty.Remove(this);          // IL_002b
//      ...merge de stats (subspecie/clan/cultura/idioma/estatus/equipo)...
//      por cada status activo con decision_id != "":              // IL_02c5-02cf
//          this.decisions[this.decisions_counter++] =
//              status.get_asset().getDecisionAsset();             // IL_02d1-02f7
//          (statuses CONCEDEN decisiones: possessed→possessed_following,
//           tantrum→do_tantrum, swearing→check_swearing…)
//      ...personalidad (diplomat/militarist/… según stats)...
//      registerDecisions();                       // IL_0a24 — SIEMPRE al final
//
// Actor.registerDecisions (529 instrs IL) — VA AÑDIENDO a actor.decisions[]
// (offsets IL en bytes del cuerpo):
//      1.  cada trait          → trait.decisions_assets            (IL 14-96)
//      2.  clan                → clan.decisions_assets             (IL 109-192)
//      3.  culture             → culture.decisions_assets          (IL 205-288)
//      4.  language            → language.decisions_assets         (IL 301-384)
//      5.  religion (si canUseReligionSpells)                      (IL 397-488)
//      6.  subspecies          → subspecies.decisions_assets       (IL 501-584)
//      7.  profession_asset (si hasDecisions)                      (IL 597-666)
//      8.  cada spell con hasDecisions()                           (IL 691-797)
//      9.  weapon.getAsset() (si hasWeapon y hasDecisions)         (IL 819-889)
//      10. family (MetaTypeLibrary.family, si hasFamily)           (IL 914-957)
//      11. city (MetaTypeLibrary.city, si hasCity y !is_boat)      (IL 995-1038)
//      12. plot (MetaTypeLibrary.plot, si hasPlot)                 (IL 1063-1106)
//      13. clan meta (MetaTypeLibrary.clan, si hasClan)            (IL 1131-1174)
//  (todas repiten el patrón: decisiones del asset → decisions[] + decisions_counter++)
//
// Y en cada sorteo, useOn añade ADEMÁS:
//      - las listas base por tipo (registerBasicDecisionLists: civ/animal/children/others)
//      - asset.decision_ids (ActorAsset.getDecisions, cache de 64, [PC L590])
//        (ActorAsset::addDecision deduplica con List.Contains — 16 instrs IL)
//
// Vinculación de ids→assets (todas comparten DecisionsLibrary):
//   ProfessionAsset.linkDecisions (37 IL): decision_ids → decisions_assets[] vía
//     AssetManager.decisions_library.get(id) [PC L137]
//   StatusAsset.getDecisionAsset (5 IL): decisions_library.get(decision_id)
//   ActorAsset.getDecisions (48 IL): cachea hasta 64 DecisionAsset
//   BaseTraitLibrary`1.linkDecisions — igual para traits.
//
// DecisionsLibrary.linkAssets (121 instrs IL) — post-init:
//   foreach decision: decision_index = ordinal++;                 (IL_003d-0046)
//                     priority_int_cached = (int)priority;        (IL_004b-0054)
//                     has_weight_custom = weight_calculate_custom != null; (IL_0059-0065)
//   y separa en listas SOLO las no-unique:
//     list_baby → list_only_children; list_animal → list_only_animal;
//     list_civ → list_only_civ; resto → list_others               (IL_006c-00b0)
//   (list_only_city se declara pero NINGÚN flag la llena → vacía en 0.51.2)
//
// DecisionsLibrary.init (43 IL) llama en orden: General, Traits, Children,
// Animals, Diets, Sleep, Herd, Civs, Kings, Warriors, Leaders, Boats, Bees,
// Other, Unique, Socialize, Reproduction, Clans, Nomads, StatusRelated.
//
// =====================================================================
// F. CAPAS DE PRIORIDAD (NeuroLayer) — el "Maslow" de WorldBox
// =====================================================================
// enum NeuroLayer: Layer_0_Minimal(0) Layer_1_Low(1) Layer_2_Moderate(2)
//                  Layer_3_High(3) Layer_4_Critical(4)
// NeuralLayerLibrary.init (80 IL) define:
//   neuro_layer_0 Minimal   #B0E0E6  (sin chance_to_go_to_next_layer)
//   neuro_layer_1 Low       #87CEEB  chance_to_go_to_next_layer = 0.3
//   neuro_layer_2 Moderate  #FFD700  chance = 0.2
//   neuro_layer_3 High      #FF4500  chance = 0.1
//   neuro_layer_4 Critical  #FF0000  critical = true
//   (campo critical: si aparece una decisión de capa 4 posible,
//    registerDecisionArrayGameplay fuerza _do_priority_levels=true
//    — IL_00b6-00c7 — y calculateFactors sólo puntúa esa capa)
//
// Actor.isAbleToSkipPriorityLevels (14 IL):
//      return !(isWarrior() && hasCity() && city.hasAttackZoneOrder());
//   → un Guerrero con orden de ataque NO puede saltarse las capas:
//     prioridad estricta SIEMPRE (conducta militar determinista);
//     el resto de actores: 80% prioridad estricta, 20% "todos al sorteo"
//     (useOn IL_000d-0029 → Randy.randomChance(0.8f)).
//
// =====================================================================
// G. ANDROID 0.22.21 — EL MECANISMO REAL (decodificado a fondo)
// =====================================================================
// Android no tiene BehMakeDecision NI decisions: la "decisión" ES el motor
// Job→Task. Cadena desensamblada (libil2cpp.so, extraída del APK):
//
// ---- Actor.b6_updateAI(float) — dump.cs L48729, RVA 0x1B1FDC0 (0x7C bytes) ----
//  [ASM] 1b1fdec: ldrb w8,[x19,#944]   → Actor._update_done (bool @0x3B0)
//        1b1fdf4: ldrb w8,[x19,#921]   → Actor._beh_skip
//        1b1fe08: ldr  x8,[x19,#344]   → Actor.asset (ActorBase.asset @0x158, dump.cs L21486)
//        1b1fe10: ldrb w8,[x8,#29]     → ActorAsset.has_ai_system (byte @+0x1D)
//        1b1fe18: ldr  x0,[x19,#712]   → Actor.ai (ActorBase.ai @0x2C8, dump.cs L21480+92)
//        1b1fe34: b    29fcc80         → tail-call VIRTUAL a ai.update()
//  En C#:
        internal void b6_updateAI(float pElapsed)
        {
            if (_update_done) return;
            if (_beh_skip) return;
            if (asset == null) throw;           // null-check nativo (bl 152b9b8)
            if (!asset.has_ai_system) return;
            if (ai == null) throw;
            ai.update();                        // → 0x29FCC80 (script.json:
                                                //   dcbbbeddbbdeecbeddeceed<...>$$ccdccdddcebbbeedeecdccd)
        }
//  (Nota: en PC 0.51.2 este mismo método además chequea is_unconscious y
//   _has_status_possessed antes de ai.update() — pseudo/Actor_pipeline.cs L116-124.)
//
// ---- ai.update() (AiSystem`5 ofuscado) — RVA 0x29FCC80 (0x124 bytes) ----
//  [ASM] 29fcd58: comprueba Bench.bench_ai_enabled (class init @[x22]; byte @+184/…)
//        29fcd1c/29fcd40: bl 2ffd01c  (UnityEngine.Time.realtimeSinceStartupAsDouble)
//        29fcd38: bl 29fc094          (run — en AMBOS caminos)
//        29fcd48: fsub s8,s0,s8       (delta de tiempo)
//        29fcd7c: b 1c98a8c           (Bench.add métrica: ai_object,1,elapsed)
//  En C# (== PC AiSystem.update, 38 IL, pseudo/AiSystem_engine.cs L125):
        public void update()
        {
            double t0 = Time.realtimeSinceStartupAsDouble;
            run();                                   // → 0x29FC094
            if (Bench.bench_ai_enabled)
                task.rate_counter_*.registerEvent(t0..now);   // benchmarks por task
        }
//
// ---- AiSystem.run() — RVA 0x29FC094 (0x1E0 bytes) ----
//  [ASM] 29fc0d8: ldr x0,[x19,#64]     → ai.task (offset 0x40)
//        29fc0e0: ldr x8,[x20,#32]     → method->klass (MethodInfo en x20=x1)
//        29fc0f0: bl  29fbddc          → updateNewBehJob() si task==null
//        29fc0f8: cbz x0,29fc25c       (re-check null → return)
//        29fc0fc: ldr x8,[x0,#40]      → task.list
//        29fc104: ldr w1,[x19,#40]     → ai.action_index (offset 0x28)
//        29fc108: ldr w8,[x8,#24]      → list.Count (List._size @0x18)
//        29fc110: b.ge 29fc224         (action_index >= Count → setTaskBehFinished)
//        29fc120: bl  29f5fc0          (List.get_Item genérico)
//        29fc128: str x0,[x19,#72]     → ai.action = task.list[action_index] (offset 0x48)
//        29fc134: bl  152b714          (il2codegen write-barrier: store de ref)
//        29fc15c: cbz w8,29fc1d8       (Bench.bench_ai_enabled → medir)
//        29fc16c..: llamada VIRTUAL action.startExecute(ai_object) (vía klass @+0x10)
//  == PC AiSystem.run (118 IL, pseudo/AiSystem_engine.cs L141): switch(BehResult).
//
// ---- AiSystem.updateNewBehJob() — RVA 0x29FBDDC (0x10C bytes) ----
//  [ASM] 29fbe10: ldr x1,[x19,#56]    → ai.job (offset 0x38)
//        29fbe18: ldr x8,[x19,#88]    → ai.next_job_delegate (offset 0x58)
//        29fbe2c: blr x9              (delegate.Invoke() → GetNextJobID)
//        29fbe38: bl  29fc8bc         → setJob(result)
//        29fbe4c: w10=[x19,#44] task_index; w11=[x8,#24] job.tasks.Count
//        29fbe60: b.lt…; si no: str wzr,[x19,#44]  → task_index=0 (wrap-around)
//        29fbe70: bl  29fc4d4         → getNextTask(job)
//        29fbe78: ldrb w8,[x0,#32]    → task.has_conditions
//        29fbea0: bl  29fc8f8         → checkConditionsForTask(task) (si aplica)
//        29fbeb8: ldr x1,[x8]         → task.id (o "nothing" si falló)
//        29fbee0: b   29fbca8         → setTask(id, true, false, false)
//  == PC updateNewBehJob (71 IL, pseudo/AiSystem_engine.cs L23) EXACTO.
//
//  CONCLUSIÓN Android: la "decisión" es secuencial/aleatoria sobre la lista
//  de tasks del job del asset (ActorAsset.job / job_citizen / job_baby),
//  con guards Cond* (checkConditionsForTask). Cero scoring, cero cooldowns,
//  cero utility. La capa utility/softmax/cooldowns (secciones A-F) se
//  añadió en PC posterior a 0.22.21.
//
// =====================================================================
// H. CATALOGACIÓN — las 127 decisiones de PC 0.51.2 (extraídas del IL)
// =====================================================================
// (p=prioridad NeuroLayer, w=weight, cd=cooldown s; flags al final)
===== DecisionsLibrary::initDecisionsWarriors — 11 decisiones =====
   id=warrior_try_join_army_group | p=3 w=3 | cd=5 | unique
   id=check_warrior_limit | p=2 w=0.7 | cd=60 | unique
   id=city_walking_to_danger_zone | p=3 w=2.7 | cd=5 | unique
   id=warrior_army_captain_idle_walking_city | p=2 w=1.3 | cd=20 | unique
   id=warrior_army_captain_waiting | p=2 w=1.5 | cd=20 | unique
   id=warrior_army_leader_move_random | p=2 w=1.5 | cd=1 | unique
   id=warrior_army_leader_move_to_attack_target | p=3 w=2 | cd=1 | unique
   id=warrior_army_follow_leader | p=3 w=5 | cd=1 | unique
   id=warrior_random_move | p=1 w=1.6 | cd=4 | unique
   id=check_warrior_transport | p=2 w=2 | cd=6 | unique
   id=warrior_train_with_dummy | p=2 w=1.1 | cd=100 | unique city_must_be_safe

===== DecisionsLibrary::initDecisionsStatusRelated — 5 decisiones =====
   id=check_swearing | task_id=swearing | p=3 w=0.1 | cd=60 | unique cooldown_on_launch_failure
   id=do_tantrum | p=4 w=3 | cd=1 | unique
   id=possessed_following | p=4 w=3 | cd=1 | unique
   id=status_confused | p=4 w=3.5 | cd=1 | unique
   id=run_to_water_when_on_fire | p=4 w=5 | cd=1 | unique

===== DecisionsLibrary::initDecisionsNomads — 4 decisiones =====
   id=try_to_start_new_civilization | p=3 w=1 | cd=30 | unique only_adult only_safe only_sapient cooldown_on_launch_failure
   id=check_join_city | p=2 w=1 | cd=10 | unique
   id=check_join_empty_nearby_city | p=2 w=1 | cd=10 | unique
   id=build_civ_city_here | p=2 w=1 | cd=60 | unique only_adult

===== DecisionsLibrary::initDecisionsHerd — 5 decisiones =====
   id=family_check_existence | p=3 w=2 | cd=60 | unique
   id=family_alpha_move | p=2 w=0.8 | cd=200 | unique only_herd
   id=family_group_follow | p=2 w=0.7 | cd=5 | unique only_herd
   id=family_group_leave | p=1 w=0.5 | cd=20 | unique only_adult only_safe only_herd
   id=family_group_join_or_new_herd | p=3 w=0.3 | cd=60 | only_herd

===== DecisionsLibrary::initDecisionSleep — 7 decisiones =====
   id=bored_sleep | task_id=decide_where_to_sleep | p=0 w=0.05 | cd=90 | only_safe city_must_be_safe
   id=polyphasic_sleep | task_id=decide_where_to_sleep | p=1 w=0.8 | cd=90 | unique only_safe city_must_be_safe
   id=monophasic_sleep | task_id=decide_where_to_sleep | p=1 w=0.75 | cd=200 | unique only_safe city_must_be_safe
   id=sleep_at_winter_age | task_id=decide_where_to_sleep | p=2 w=1 | cd=30 | unique only_safe city_must_be_safe
   id=sleep_at_dark_age | task_id=decide_where_to_sleep | p=2 w=1 | cd=30 | unique only_safe city_must_be_safe
   id=sleep_when_not_chaos_age | task_id=decide_where_to_sleep | p=2 w=1 | cd=30 | unique only_safe city_must_be_safe
   id=sleep_at_light_age | task_id=decide_where_to_sleep | p=2 w=1 | cd=30 | unique only_safe city_must_be_safe

===== DecisionsLibrary::initDecisionDiets — 15 decisiones =====
   id=diet_wood | p=3 w=1 | cd=30 | unique only_safe only_hungry
   id=diet_tiles | p=3 w=1 | cd=10 | unique only_safe only_hungry
   id=diet_minerals | p=3 w=1 | cd=10 | unique only_safe only_hungry
   id=diet_algae | p=3 w=1 | cd=10 | unique only_safe only_hungry
   id=diet_fish | p=3 w=1 | cd=10 | unique only_safe only_hungry
   id=diet_fruits | p=3 w=1 | cd=10 | unique only_safe only_hungry
   id=diet_flowers | p=3 w=1 | cd=10 | unique only_safe only_hungry
   id=diet_nectar | p=3 w=1 | cd=10 | unique only_safe only_hungry
   id=diet_crops | p=3 w=1 | cd=10 | unique only_safe only_hungry
   id=diet_vegetation | p=3 w=1 | cd=10 | unique only_safe only_hungry
   id=diet_grass | p=3 w=1 | cd=20 | unique only_safe only_hungry
   id=diet_meat | p=3 w=0.96 | cd=55 | unique only_safe only_hungry cooldown_on_launch_failure
   id=diet_blood | p=3 w=0.96 | cd=55 | unique only_safe only_hungry cooldown_on_launch_failure
   id=diet_meat_insect | p=3 w=0.96 | cd=55 | unique only_safe only_hungry cooldown_on_launch_failure
   id=diet_same_species | p=3 w=0.3 | cd=60 | unique only_safe only_hungry cooldown_on_launch_failure

===== DecisionsLibrary::initDecisionsAnimals — 4 decisiones =====
   id=run_away_from_carnivore | p=3 w=2 | cd=10 | unique
   id=check_if_stuck_on_small_land | p=3 w=3 | cd=90
   id=run_away | p=3 w=3.1 | cd=10 | unique
   id=run_away_being_sus | task_id=run_away | p=3 w=5 | cd=10 | unique

===== DecisionsLibrary::initDecisionsSocialize — 1 decisiones =====
   id=socialize_initial_check | p=2 w=0.5 | cd=30 | unique cooldown_on_launch_failure

===== DecisionsLibrary::initDecisionsReproduction — 8 decisiones =====
   id=sexual_reproduction_try | p=3 w=None | cd=20 | unique only_adult only_safe city_must_be_safe cooldown_on_launch_failure
   id=asexual_reproduction_divine | p=3 w=None | cd=60 | unique only_adult cooldown_on_launch_failure
   id=status_soul_harvested | p=3 w=None | cd=40 | unique only_safe cooldown_on_launch_failure
   id=asexual_reproduction_fission | p=3 w=None | cd=20 | unique only_adult cooldown_on_launch_failure
   id=asexual_reproduction_budding | p=3 w=None | cd=50 | unique only_adult cooldown_on_launch_failure
   id=asexual_reproduction_parthenogenesis | p=3 w=None | cd=40 | unique only_adult cooldown_on_launch_failure
   id=asexual_reproduction_spores | p=3 w=None | cd=60 | unique only_adult cooldown_on_launch_failure
   id=asexual_reproduction_vegetative | p=3 w=2.5 | cd=30 | unique only_adult cooldown_on_launch_failure

===== DecisionsLibrary::initDecisionsClans — 2 decisiones =====
   id=try_new_plot | p=2 w=1.5 | cd=40 | only_adult only_safe list_civ
   id=check_plot | p=3 w=5 | cd=3 | unique only_safe

===== DecisionsLibrary::initDecisionsKings — 4 decisiones =====
   id=king_check_new_city_foundation | p=2 w=3 | cd=60 | unique only_adult
   id=king_change_kingdom_language | p=2 w=1 | cd=10 | unique
   id=king_change_kingdom_culture | p=2 w=1 | cd=10 | unique
   id=king_change_kingdom_religion | p=2 w=1 | cd=10 | unique

===== DecisionsLibrary::initDecisionsLeaders — 3 decisiones =====
   id=leader_change_city_language | p=2 w=1 | cd=10 | unique
   id=leader_change_city_culture | p=2 w=1 | cd=10 | unique
   id=leader_change_city_religion | p=2 w=1 | cd=10 | unique

===== DecisionsLibrary::initDecisionsCivs — 21 decisiones =====
   id=try_to_return_to_home_city | p=2 w=3 | cd=15 | unique only_adult
   id=random_move_near_house | p=0 w=0.3 | cd=30
   id=try_to_read | p=2 w=1 | cd=120 | unique only_adult
   id=try_affect_dreams | p=2 w=1.5 | cd=120 | unique only_adult
   id=try_to_take_city_item | p=2 w=1.5 | cd=180 | unique only_adult
   id=make_items | p=2 w=0.4 | cd=90 | unique only_adult
   id=city_idle_walking | p=1 w=0.5 | cd=5 | unique
   id=store_resources | p=3 w=3.1 | cd=5 | unique
   id=stay_in_own_home | p=1 w=0.5 | cd=15 | list_civ
   id=generate_loot | p=2 w=1.5 | cd=60 | list_civ
   id=try_to_eat_city_food | p=3 w=2.6 | cd=10 | unique only_hungry
   id=find_city_job | p=3 w=None | cd=50 | unique
   id=claim_land | p=2 w=None | cd=60 | unique cooldown_on_launch_failure
   id=put_out_fire | p=3 w=4 | cd=1 | unique cooldown_on_launch_failure
   id=give_tax | p=3 w=2.55 | cd=90 | unique cooldown_on_launch_failure
   id=check_city_destroyed | p=2 w=0.5 | cd=10 | list_civ
   id=check_lover_city | p=3 w=1.5 | cd=30 | unique only_adult
   id=find_lover | p=3 w=1.5 | cd=50 | unique only_adult
   id=find_house | p=2 w=0.5 | cd=10 | unique
   id=replenish_energy | p=2 w=0.3 | cd=30 | unique
   id=repair_equipment | p=2 w=0.3 | cd=300 | unique

===== DecisionsLibrary::initDecisionsBoats — 7 decisiones =====
   id=boat_check_existence | p=1 w=1 | cd=5 | unique
   id=boat_danger_check | p=1 w=1.25 | cd=5 | unique
   id=boat_idle | p=1 w=0.75 | cd=5 | unique
   id=boat_check_limits | p=1 w=1 | cd=15 | unique
   id=boat_fishing | p=1 w=1.3 | cd=1 | unique
   id=boat_trading | p=1 w=1.3 | cd=1 | unique
   id=boat_transport_check | p=2 w=1.3 | cd=1 | unique

===== DecisionsLibrary::initDecisionsBees — 3 decisiones =====
   id=pollinate | p=1 w=1.3 | cd=10 | unique
   id=bee_find_hive | p=2 w=1.5 | cd=20 | unique only_mob
   id=bee_create_hive | p=2 w=1.5 | cd=200 | unique only_mob cooldown_on_launch_failure

===== DecisionsLibrary::initDecisionsGeneral — 5 decisiones =====
   id=swim_to_island | p=4 w=4 | cd=1
   id=move_to_water | p=4 w=4 | cd=1
   id=random_move | p=0 w=0.2 | cd=1
   id=random_fun_move | p=1 w=0.2 | cd=10 | list_animal
   id=wait5 | p=0 w=0.1 | cd=10

===== DecisionsLibrary::initDecisionsTraits — 8 decisiones =====
   id=follow_desire_target | p=3 w=4 | cd=5 | unique
   id=try_to_poop | p=2 w=1.5 | cd=60 | unique
   id=try_to_launch_fireworks | p=2 w=1.5 | cd=60 | unique
   id=reflection | p=2 w=2.5 | cd=100 | unique
   id=madness_random_emotion | p=3 w=2.5 | cd=60 | unique
   id=try_to_steal_money | p=2 w=1 | cd=60 | unique
   id=kill_unruly_clan_members | p=3 w=3 | cd=200 | unique
   id=banish_unruly_clan_members | p=3 w=3 | cd=200 | unique

===== DecisionsLibrary::initDecisionsUnique — 9 decisiones =====
   id=check_heal | p=2 w=0.5 | cd=5 | unique
   id=make_skeleton | p=2 w=0.5 | cd=10 | unique
   id=spawn_fertilizer | p=2 w=0.5 | cd=10 | unique
   id=random_teleport | p=1 w=0.5 | cd=20 | unique
   id=teleport_back_home | p=1 w=1 | cd=60 | unique
   id=check_cure | p=2 w=0.5 | cd=15 | unique
   id=burn_tumors | p=3 w=0.5 | cd=10 | unique
   id=random_move_towards_civ_building | p=1 w=0.5 | cd=10 | unique
   id=random_swim | p=1 w=2 | cd=10 | unique

===== DecisionsLibrary::initDecisionsOther — 1 decisiones =====
   id=attack_golden_brain | p=3 w=1 | cd=60 | unique only_mob

===== DecisionsLibrary::initDecisionsChildren — 4 decisiones =====
   id=child_random_flips | p=1 w=0.1 | cd=5 | list_baby
   id=child_play_at_one_spot | p=1 w=0.1 | cd=5 | list_baby
   id=child_random_jump | p=1 w=0.1 | cd=5 | list_baby
   id=child_follow_parent | p=2 w=0.2 | cd=10 | unique

// =====================================================================
// I. LAS 93 LAMBDAS de condiciones custom (DecisionsLibrary+<>c, IL literal)
//    action_check_launch → "check" (puedo lanzarla?), weight_calculate_custom → "weight"
//    (pseudocódigo il2pseudo.py fiel al IL; las ramas "// if (X) goto N" son
//     cadenas AND/OR cortas — leerlas como "X && Y" / "X || Y" según flujo)
// =====================================================================

// .cctor → '?' .? (ret ?, 3 instrs)
    // [stsfld] {'kind': 'field', 'value': 'DecisionsLibrary/<>c DecisionsLibrary/<>c::<>9'}

// .ctor → '?' .? (ret ?, 3 instrs)
    lib..ctor();

// <initDecisionsWarriors>b__6_0 → 'warrior_try_join_army_group' .check (ret bool, 12 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.hasArmy()) goto {'kind': 'instruction', 'offset': 20}

// <initDecisionsWarriors>b__6_1 → 'check_warrior_limit' .check (ret bool, 12 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.inOwnCityBorders()) goto {'kind': 'instruction', 'offset': 20}

// <initDecisionsWarriors>b__6_2 → 'city_walking_to_danger_zone' .check (ret bool, 18 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.city.isInDanger()) goto {'kind': 'instruction', 'offset': 25}
    // if (arg1.inOwnCityBorders()) goto {'kind': 'instruction', 'offset': 35}

// <initDecisionsWarriors>b__6_3 → 'warrior_army_captain_idle_walking_city' .check (ret bool, 18 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.isArmyGroupLeader()) goto {'kind': 'instruction', 'offset': 20}
    // if (arg1.city.hasAttackZoneOrder()) goto {'kind': 'instruction', 'offset': 35}

// <initDecisionsWarriors>b__6_4 → 'warrior_army_captain_waiting' .check (ret bool, 18 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.isArmyGroupLeader()) goto {'kind': 'instruction', 'offset': 20}
    // if (arg1.city.hasAttackZoneOrder()) goto {'kind': 'instruction', 'offset': 35}

// <initDecisionsWarriors>b__6_5 → 'warrior_army_leader_move_random' .check (ret bool, 12 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.isArmyGroupLeader()) goto {'kind': 'instruction', 'offset': 20}

// <initDecisionsWarriors>b__6_6 → 'warrior_army_leader_move_to_attack_target' .check (ret bool, 18 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.isArmyGroupLeader()) goto {'kind': 'instruction', 'offset': 20}
    // if (arg1.city.hasAttackZoneOrder()) goto {'kind': 'instruction', 'offset': 35}

// <initDecisionsWarriors>b__6_7 → 'warrior_army_follow_leader' .check (ret bool, 36 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.isArmyGroupWarrior()) goto {'kind': 'instruction', 'offset': 20}
    // if (arg1.army.hasCaptain()) goto {'kind': 'instruction', 'offset': 35}
    var L0 = arg1.army.getCaptain().current_tile;
    // if (arg1.current_tile.isSameIsland(L0)) goto {'kind': 'instruction', 'offset': 68}
    // if (arg1.city.hasAttackZoneOrder()) goto {'kind': 'instruction', 'offset': 83}

// <initDecisionsWarriors>b__6_8 → 'warrior_random_move' .check (ret bool, 30 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.isArmyGroupWarrior()) goto {'kind': 'instruction', 'offset': 20}
    // if (arg1.army.hasCaptain()) goto {'kind': 'instruction', 'offset': 35}
    var L0 = arg1.army.getCaptain().current_tile;
    // if (arg1.current_tile.isSameIsland(L0)) goto {'kind': 'instruction', 'offset': 68}

// <initDecisionsWarriors>b__6_9 → 'warrior_train_with_dummy' .check (ret bool, 22 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.inOwnCityBorders()) goto {'kind': 'instruction', 'offset': 20}
    // if (arg1.city.hasBuildingType("type_training_dummies", 1, arg1.get_current_island())) goto {'kind': 'instruction', 'offset': 47}

// <initDecisionsStatusRelated>b__7_0 → 'check_swearing' .check (ret bool, 7 instrs)
    // if (randomChance(0.1f)) goto {'kind': 'instruction', 'offset': 14}

// <initDecisionsStatusRelated>b__7_1 → 'run_to_water_when_on_fire' .check (ret bool, 8 instrs)
    // if (arg1.asset.run_to_water_when_on_fire) goto {'kind': 'instruction', 'offset': 15}

// <initDecisionsNomads>b__8_0 → 'try_to_start_new_civilization' .check (ret bool, 28 instrs)
    // if (arg1.isKing()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 20}
    // if (arg1.get_current_zone().hasCity()) goto {'kind': 'instruction', 'offset': 53}
    // if (arg1.get_current_zone().city.isNeutral()) goto {'kind': 'instruction', 'offset': 63}
    // if (arg1.canBuildNewCity()) goto {'kind': 'instruction', 'offset': 63}

// <initDecisionsNomads>b__8_1 → 'check_join_city' .check (ret bool, 20 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.kingdom.asset.is_forced_by_trait) goto {'kind': 'instruction', 'offset': 30}
    // if (arg1.get_current_zone().hasCity()) goto {'kind': 'instruction', 'offset': 45}

// <initDecisionsNomads>b__8_2 → 'check_join_empty_nearby_city' .check (ret bool, 14 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.kingdom.asset.is_forced_by_trait) goto {'kind': 'instruction', 'offset': 30}

// <initDecisionsNomads>b__8_3 → 'build_civ_city_here' .check (ret bool, 18 instrs)
    // if (arg1.isKingdomCiv()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 20}
    // if (0.isEnemyNearOnSameIsland(arg1, 1)) goto {'kind': 'instruction', 'offset': 31}

// <initDecisionsHerd>b__9_0 → 'family_check_existence' .check (ret bool, 9 instrs)
    // if (1) goto {'kind': 'instruction', 'offset': 16}

// <initDecisionsHerd>b__9_1 → 'family_alpha_move' .check (ret bool, 14 instrs)
    // if (arg1.isSapient()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.family.isAlpha(arg1)) goto {'kind': 'instruction', 'offset': 26}

// <initDecisionsHerd>b__9_2 → 'family_group_follow' .check (ret bool, 14 instrs)
    // if (arg1.isSapient()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.family.isAlpha(arg1)) goto {'kind': 'instruction', 'offset': 26}

// <initDecisionsHerd>b__9_3 → 'family_group_leave' .check (ret bool, 20 instrs)
    // if (arg1.isSapient()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.family.isFull()) goto {'kind': 'instruction', 'offset': 25}
    // if (arg1.family.isAlpha(arg1)) goto {'kind': 'instruction', 'offset': 41}

// <initDecisionsHerd>b__9_4 → 'family_group_join_or_new_herd' .check (ret bool, 12 instrs)
    // if (arg1.isSapient()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.hasFamily()) goto {'kind': 'instruction', 'offset': 20}

// <initDecisionSleep>b__10_0 → 'sleep_at_winter_age' .check (ret bool, 8 instrs)
    // if (get_world().era_manager.isWinter()) goto {'kind': 'instruction', 'offset': 19}

// <initDecisionSleep>b__10_1 → 'sleep_at_dark_age' .check (ret bool, 8 instrs)
    // if (get_world().era_manager.isNight()) goto {'kind': 'instruction', 'offset': 19}

// <initDecisionSleep>b__10_2 → 'sleep_when_not_chaos_age' .check (ret bool, 8 instrs)
    // if (get_world().era_manager.isChaosAge()) goto {'kind': 'instruction', 'offset': 19}

// <initDecisionSleep>b__10_3 → 'sleep_at_light_age' .check (ret bool, 8 instrs)
    // if (get_world().era_manager.isLightAge()) goto {'kind': 'instruction', 'offset': 19}

// <initDecisionDiets>b__11_0 → 'diet_same_species' .check (ret bool, 14 instrs)
    // [blt.un.s] {'kind': 'instruction', 'offset': 15}
    // if (arg1.hasStatus("starving")) goto {'kind': 'instruction', 'offset': 30}

// <initDecisionsAnimals>b__12_0 → 'run_away_from_carnivore' .check (ret bool, 20 instrs)
    // if (arg1.isAnimal()) goto {'kind': 'instruction', 'offset': 10}
    var L0 = 0;
    // if (arg1.isCarnivore()) goto {'kind': 'instruction', 'offset': 28}
    var L0 = 0.isEnemyNearOnSameIslandAndCarnivore(arg1, 1);
    // if (L0) goto {'kind': 'instruction', 'offset': 33}

// <initDecisionsAnimals>b__12_1 → 'check_if_stuck_on_small_land' .check (ret bool, 11 instrs)
    // if (arg1.current_tile.region.island.isGoodIslandForActor(arg1)) goto {'kind': 'instruction', 'offset': 26}

// <initDecisionsAnimals>b__12_2 → 'run_away' .check (ret bool, 14 instrs)
    // if (arg1.isFighting()) goto {'kind': 'instruction', 'offset': 10}
    // [cgt] 
    // if (0.2f) goto {'kind': 'instruction', 'offset': 27}

// <initDecisionsAnimals>b__12_3 → 'run_away_being_sus' .check (ret bool, 2 instrs)


// <initDecisionsSocialize>b__13_0 → 'socialize_initial_check' .check (ret bool, 7 instrs)
    // if (arg1.canSocialize()) goto {'kind': 'instruction', 'offset': 10}

// <initDecisionsReproduction>b__14_0 → 'sexual_reproduction_try' .check (ret bool, 20 instrs)
    // if (arg1.canBreed()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.hasLover()) goto {'kind': 'instruction', 'offset': 20}
    // if (arg1.isHungry()) goto {'kind': 'instruction', 'offset': 30}
    arg1.subspecies.countReproductionNeuron();

// <initDecisionsReproduction>b__14_1 → 'sexual_reproduction_try' .weight (ret float, 7 instrs)
    // if (arg1.hasReachedOffspringLimit()) goto {'kind': 'instruction', 'offset': 14}

// <initDecisionsReproduction>b__14_2 → 'asexual_reproduction_divine' .check (ret bool, 27 instrs)
    // if (arg1.canBreed()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.hasLover()) goto {'kind': 'instruction', 'offset': 20}
    // if (arg1.hasTrait("miracle_bearer")) goto {'kind': 'instruction', 'offset': 35}
    // [bge.un.s] {'kind': 'instruction', 'offset': 50}
    arg1.subspecies.countReproductionNeuron();

// <initDecisionsReproduction>b__14_3 → 'asexual_reproduction_divine' .weight (ret float, 7 instrs)
    // if (arg1.hasReachedOffspringLimit()) goto {'kind': 'instruction', 'offset': 14}

// <initDecisionsReproduction>b__14_4 → 'status_soul_harvested' .check (ret bool, 5 instrs)
    arg1.subspecies.countReproductionNeuron();

// <initDecisionsReproduction>b__14_5 → 'status_soul_harvested' .weight (ret float, 7 instrs)
    // if (arg1.hasReachedOffspringLimit()) goto {'kind': 'instruction', 'offset': 14}

// <initDecisionsReproduction>b__14_6 → 'asexual_reproduction_fission' .check (ret bool, 16 instrs)
    // if (arg1.canBreed()) goto {'kind': 'instruction', 'offset': 10}
    // [bge.un.s] {'kind': 'instruction', 'offset': 25}
    arg1.subspecies.countReproductionNeuron();

// <initDecisionsReproduction>b__14_7 → 'asexual_reproduction_fission' .weight (ret float, 7 instrs)
    // if (arg1.hasReachedOffspringLimit()) goto {'kind': 'instruction', 'offset': 14}

// <initDecisionsReproduction>b__14_8 → 'asexual_reproduction_budding' .check (ret bool, 16 instrs)
    // if (arg1.canBreed()) goto {'kind': 'instruction', 'offset': 10}
    // [bge.un.s] {'kind': 'instruction', 'offset': 25}
    arg1.subspecies.countReproductionNeuron();

// <initDecisionsReproduction>b__14_9 → 'asexual_reproduction_budding' .weight (ret float, 7 instrs)
    // if (arg1.hasReachedOffspringLimit()) goto {'kind': 'instruction', 'offset': 14}

// <initDecisionsReproduction>b__14_10 → 'asexual_reproduction_parthenogenesis' .check (ret bool, 15 instrs)
    // if (arg1.isSexFemale()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.canBreed()) goto {'kind': 'instruction', 'offset': 20}
    arg1.subspecies.countReproductionNeuron();

// <initDecisionsReproduction>b__14_11 → 'asexual_reproduction_parthenogenesis' .weight (ret float, 7 instrs)
    // if (arg1.hasReachedOffspringLimit()) goto {'kind': 'instruction', 'offset': 14}

// <initDecisionsReproduction>b__14_12 → 'asexual_reproduction_spores' .check (ret bool, 16 instrs)
    // if (arg1.canBreed()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.hasStatus("just_ate")) goto {'kind': 'instruction', 'offset': 25}
    arg1.subspecies.countReproductionNeuron();

// <initDecisionsReproduction>b__14_13 → 'asexual_reproduction_spores' .weight (ret float, 7 instrs)
    // if (arg1.hasReachedOffspringLimit()) goto {'kind': 'instruction', 'offset': 14}

// <initDecisionsReproduction>b__14_14 → 'asexual_reproduction_vegetative' .check (ret bool, 16 instrs)
    // if (arg1.canBreed()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.hasStatus("taking_roots")) goto {'kind': 'instruction', 'offset': 25}
    arg1.subspecies.countReproductionNeuron();

// <initDecisionsClans>b__15_0 → 'try_new_plot' .check (ret bool, 12 instrs)
    // if (arg1.hasPlot()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.hasClan()) goto {'kind': 'instruction', 'offset': 20}

// <initDecisionsClans>b__15_1 → 'check_plot' .check (ret bool, 7 instrs)
    // if (arg1.hasPlot()) goto {'kind': 'instruction', 'offset': 10}

// <initDecisionsKings>b__16_0 → 'king_check_new_city_foundation' .check (ret bool, 13 instrs)
    // [ldsfld] {'kind': 'field', 'value': 'WorldLawAsset WorldLawLibrary::world_law_kingdom_expansion'}
    // if (isEnabled()) goto {'kind': 'instruction', 'offset': 14}
    // if (arg1.kingdom.hasEnemies()) goto {'kind': 'instruction', 'offset': 29}

// <initDecisionsKings>b__16_1 → 'king_change_kingdom_language' .check (ret bool, 15 instrs)
    // if (arg1.hasLanguage()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.language) goto {'kind': 'instruction', 'offset': 31}

// <initDecisionsKings>b__16_2 → 'king_change_kingdom_culture' .check (ret bool, 15 instrs)
    // if (arg1.hasCulture()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.culture) goto {'kind': 'instruction', 'offset': 31}

// <initDecisionsKings>b__16_3 → 'king_change_kingdom_religion' .check (ret bool, 15 instrs)
    // if (arg1.hasReligion()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.religion) goto {'kind': 'instruction', 'offset': 31}

// <initDecisionsLeaders>b__17_0 → 'leader_change_city_language' .check (ret bool, 20 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.hasLanguage()) goto {'kind': 'instruction', 'offset': 20}
    // if (arg1.language) goto {'kind': 'instruction', 'offset': 41}

// <initDecisionsLeaders>b__17_1 → 'leader_change_city_culture' .check (ret bool, 20 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.hasCulture()) goto {'kind': 'instruction', 'offset': 20}
    // if (arg1.culture) goto {'kind': 'instruction', 'offset': 41}

// <initDecisionsLeaders>b__17_2 → 'leader_change_city_religion' .check (ret bool, 20 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.hasReligion()) goto {'kind': 'instruction', 'offset': 20}
    // if (arg1.religion) goto {'kind': 'instruction', 'offset': 41}

// <initDecisionsCivs>b__18_0 → 'try_to_return_to_home_city' .check (ret bool, 17 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.inOwnCityBorders()) goto {'kind': 'instruction', 'offset': 20}
    // if (arg1.inOwnCityIsland()) goto {'kind': 'instruction', 'offset': 30}

// <initDecisionsCivs>b__18_1 → 'random_move_near_house' .check (ret bool, 7 instrs)
    // if (arg1.hasHouse()) goto {'kind': 'instruction', 'offset': 10}

// <initDecisionsCivs>b__18_2 → 'try_to_read' .check (ret bool, 22 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // [bgt.un.s] {'kind': 'instruction', 'offset': 35}
    // if (arg1.city.hasBooksToRead(arg1)) goto {'kind': 'instruction', 'offset': 51}

// <initDecisionsCivs>b__18_3 → 'try_to_take_city_item' .check (ret bool, 15 instrs)
    // if (arg1.inOwnCityBorders()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.city.data.equipment.hasAnyItem()) goto {'kind': 'instruction', 'offset': 35}

// <initDecisionsCivs>b__18_4 → 'make_items' .check (ret bool, 18 instrs)
    // if (arg1.hasHouse()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.inOwnCityBorders()) goto {'kind': 'instruction', 'offset': 20}
    // if (arg1.city.hasResourcesForNewItems()) goto {'kind': 'instruction', 'offset': 35}

// <initDecisionsCivs>b__18_5 → 'city_idle_walking' .check (ret bool, 8 instrs)
    // if (arg1.city.hasZones()) goto {'kind': 'instruction', 'offset': 15}

// <initDecisionsCivs>b__18_6 → 'store_resources' .check (ret bool, 21 instrs)
    // if (arg1.isCarryingResources()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.city.hasStorageBuilding()) goto {'kind': 'instruction', 'offset': 25}
    // if (arg1.isWarrior()) goto {'kind': 'instruction', 'offset': 43}
    // if (arg1.inOwnCityBorders()) goto {'kind': 'instruction', 'offset': 43}

// <initDecisionsCivs>b__18_7 → 'stay_in_own_home' .check (ret bool, 18 instrs)
    // if (arg1.hasHouse()) goto {'kind': 'instruction', 'offset': 10}
    // [ble.un.s] {'kind': 'instruction', 'offset': 25}
    // if (0.randomChance(0.2f)) goto {'kind': 'instruction', 'offset': 39}

// <initDecisionsCivs>b__18_8 → 'generate_loot' .check (ret bool, 7 instrs)
    // if (arg1.hasHouse()) goto {'kind': 'instruction', 'offset': 10}

// <initDecisionsCivs>b__18_9 → 'try_to_eat_city_food' .check (ret bool, 15 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.city.hasSuitableFood(arg1.subspecies)) goto {'kind': 'instruction', 'offset': 31}

// <initDecisionsCivs>b__18_10 → 'find_city_job' .check (ret bool, 34 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.isInCityIsland()) goto {'kind': 'instruction', 'offset': 20}
    // if (arg1.city.jobs.hasAnyTask()) goto {'kind': 'instruction', 'offset': 40}
    // if (arg1.canWork()) goto {'kind': 'instruction', 'offset': 50}
    // if (30) goto {'kind': 'instruction', 'offset': 75}
    // if (arg1.isWarrior()) goto {'kind': 'instruction', 'offset': 75}

// <initDecisionsCivs>b__18_11 → 'find_city_job' .weight (ret float, 15 instrs)
    var L0 = 2f;
    // if (arg1.isStarving()) goto {'kind': 'instruction', 'offset': 22}
    var L0 = 0.3f;
    // if (arg1.isHungry()) goto {'kind': 'instruction', 'offset': 36}
    var L0 = 1f;

// <initDecisionsCivs>b__18_12 → 'claim_land' .check (ret bool, 13 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.city.canGrowZones()) goto {'kind': 'instruction', 'offset': 25}

// <initDecisionsCivs>b__18_13 → 'claim_land' .weight (ret float, 11 instrs)
    // [div] 
    // [mul] 
    // [add] 

// <initDecisionsCivs>b__18_14 → 'put_out_fire' .check (ret bool, 19 instrs)
    // if (arg1.inOwnCityBorders()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.city.isCityUnderDangerFire()) goto {'kind': 'instruction', 'offset': 25}
    // if (arg1.hasStatus("burning")) goto {'kind': 'instruction', 'offset': 40}

// <initDecisionsCivs>b__18_15 → 'give_tax' .check (ret bool, 16 instrs)
    // if (arg1.inOwnCityBorders()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.kingdom.getLootMin()) goto {'kind': 'instruction', 'offset': 36}

// <initDecisionsCivs>b__18_16 → 'check_city_destroyed' .check (ret bool, 18 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.profession_asset) goto {'kind': 'instruction', 'offset': 20}
    // if (arg1.profession_asset.cancel_when_no_city) goto {'kind': 'instruction', 'offset': 35}

// <initDecisionsCivs>b__18_17 → 'check_lover_city' .check (ret bool, 41 instrs)
    // if (arg1.isKing()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.isCityLeader()) goto {'kind': 'instruction', 'offset': 20}
    // if (arg1.isSexMale()) goto {'kind': 'instruction', 'offset': 30}
    // if (arg1.hasLover()) goto {'kind': 'instruction', 'offset': 40}
    // if (arg1.lover.hasCity()) goto {'kind': 'instruction', 'offset': 55}
    // if (arg1.lover.hasHouse()) goto {'kind': 'instruction', 'offset': 70}
    // if (arg1.hasSameCity(arg1.lover)) goto {'kind': 'instruction', 'offset': 86}

// <initDecisionsCivs>b__18_18 → 'find_lover' .check (ret bool, 12 instrs)
    // if (arg1.hasLover()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.isBreedingAge()) goto {'kind': 'instruction', 'offset': 20}

// <initDecisionsCivs>b__18_19 → 'find_house' .check (ret bool, 7 instrs)
    // if (arg1.hasHouse()) goto {'kind': 'instruction', 'offset': 10}

// <initDecisionsCivs>b__18_20 → 'replenish_energy' .check (ret bool, 20 instrs)
    // if (arg1.isStaminaFull()) goto {'kind': 'instruction', 'offset': 18}
    // if (arg1.isManaFull()) goto {'kind': 'instruction', 'offset': 18}
    // if (arg1.getCity().hasBuildingType("type_well", 1, arg1.get_current_island())) goto {'kind': 'instruction', 'offset': 45}

// <initDecisionsCivs>b__18_21 → 'repair_equipment' .check (ret bool, 17 instrs)
    // if (arg1.hasEquipment()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.getCity().hasBuildingType("type_barracks", 1, arg1.get_current_island())) goto {'kind': 'instruction', 'offset': 37}

// <initDecisionsBees>b__20_0 → 'pollinate' .check (ret bool, 13 instrs)
    // if (op_Equality(arg1.asset.id, "bee")) goto {'kind': 'instruction', 'offset': 33}
    // if (arg1.hasHomeBuilding()) goto {'kind': 'instruction', 'offset': 33}

// <initDecisionsBees>b__20_1 → 'bee_find_hive' .check (ret bool, 12 instrs)
    // if (arg1.isKingdomCiv()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.hasHomeBuilding()) goto {'kind': 'instruction', 'offset': 20}

// <initDecisionsBees>b__20_2 → 'bee_create_hive' .check (ret bool, 12 instrs)
    // if (arg1.hasHomeBuilding()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.isSexFemale()) goto {'kind': 'instruction', 'offset': 20}

// <initDecisionsGeneral>b__21_0 → 'swim_to_island' .check (ret bool, 7 instrs)
    // if (arg1.isInStablePlace()) goto {'kind': 'instruction', 'offset': 10}

// <initDecisionsGeneral>b__21_1 → 'move_to_water' .check (ret bool, 7 instrs)
    // if (arg1.isInStablePlace()) goto {'kind': 'instruction', 'offset': 10}

// <initDecisionsTraits>b__22_0 → 'try_to_poop' .check (ret bool, 14 instrs)
    // if (arg1.asset.actor_size) goto {'kind': 'instruction', 'offset': 15}
    // if (arg1.hasSubspeciesTrait("reproduction_spores")) goto {'kind': 'instruction', 'offset': 30}

// <initDecisionsTraits>b__22_1 → 'try_to_launch_fireworks' .check (ret bool, 9 instrs)
    // [ldsfld] {'kind': 'field', 'value': 'SimGlobalAsset SimGlobals::m'}
    // if (hasEnoughMoney(arg1.festive_fireworks_cost)) goto {'kind': 'instruction', 'offset': 20}

// <initDecisionsTraits>b__22_2 → 'reflection' .check (ret bool, 8 instrs)
    // if (arg1.subspecies.get_can_process_emotions()) goto {'kind': 'instruction', 'offset': 15}

// <initDecisionsTraits>b__22_3 → 'madness_random_emotion' .check (ret bool, 13 instrs)
    // if (arg1.hasSubspecies()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.subspecies.get_can_process_emotions()) goto {'kind': 'instruction', 'offset': 25}

// <initDecisionsTraits>b__22_4 → 'try_to_steal_money' .check (ret bool, 12 instrs)
    // if (arg1.isHungry()) goto {'kind': 'instruction', 'offset': 10}
    // if (arg1.canGetFoodFromCity()) goto {'kind': 'instruction', 'offset': 20}

// <initDecisionsTraits>b__22_5 → 'kill_unruly_clan_members' .check (ret bool, 15 instrs)
    // if (arg1) goto {'kind': 'instruction', 'offset': 16}
    // if (arg1.kingdom.hasEnemies()) goto {'kind': 'instruction', 'offset': 31}

// <initDecisionsTraits>b__22_6 → 'banish_unruly_clan_members' .check (ret bool, 15 instrs)
    // if (arg1) goto {'kind': 'instruction', 'offset': 16}
    // if (arg1.kingdom.hasEnemies()) goto {'kind': 'instruction', 'offset': 31}

// <initDecisionsUnique>b__23_0 → 'teleport_back_home' .check (ret bool, 28 instrs)
    // if (arg1.hasCity()) goto {'kind': 'instruction', 'offset': 10}
    // if (0.randomChance(0.3f)) goto {'kind': 'instruction', 'offset': 24}
    var L0 = arg1.city.getTile(0);
    // if (L0) goto {'kind': 'instruction', 'offset': 42}
    // if (L0.isSameIsland(arg1.current_tile)) goto {'kind': 'instruction', 'offset': 58}

// <initDecisionsUnique>b__23_1 → 'check_cure' .check (ret bool, 7 instrs)
    // if (randomChance(0.3f)) goto {'kind': 'instruction', 'offset': 14}

// <initDecisionsUnique>b__23_2 → 'burn_tumors' .check (ret bool, 7 instrs)
    // if (randomChance(0.5f)) goto {'kind': 'instruction', 'offset': 14}

// <initDecisionsChildren>b__25_0 → 'child_follow_parent' .check (ret bool, 13 instrs)
    // if (arg1.family.hasFounders()) goto {'kind': 'instruction', 'offset': 15}
    // if (arg1.isBaby()) goto {'kind': 'instruction', 'offset': 25}

// =====================================================================
// FIN. Evidencia resumida:
//  - BehMakeDecision [PC L1071], execute 12 IL: isEgg→Stop; batch.c_make_decision.Add; Stop
//  - BatchActors.b6_0_updateDecision [PC L866] 36 IL: drena c_make_decision → Actor.b6_0_updateDecision(elapsed)
//  - Actor.b6_0_updateDecision [PC L579] 27 IL: guards → DecisionHelper.makeDecisionFor(this, ref _last_decision_id)
//  - makeDecisionFor [PC L264] 45 IL: stats sucios→setTask("wait"); useOn(actor,true); setTask(task_id||id)
//  - useOn [PC L1150] 67 IL: clear; 80% capas; listas base+asset+dinámicas; calculateFactors; chooseBestAction; cooldown
//  - Android 0.22.21: 0 matches de todo lo anterior; b6_updateAI RVA 0x1B1FDC0 → ai.update() 0x29FCC80 → run() 0x29FC094
//    → updateNewBehJob() 0x29FBDDC (desensamblado, == PC).
// =====================================================================
