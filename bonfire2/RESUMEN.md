# Bonfire 2 — RESUMEN ejecutivo

**Juego**: The Bonfire 2: Uncharted Shores (Xigma Games), Android v1.64.0.8.
**⚠️ Caveat**: APK con MENU MOD (zigmods) — estructura/clases/fórmulas fiables; cifras de vida/daño marcadas [MOD?] en los docs (el mod parchea valores, no código).
**Docs**: `ENGINE.md` (arquitectura+constantes) · `NPC_AI.md` (el GOAP completo con RVAs) · `analysis/` (44 clases extraídas).

## Arquitectura en una frase
**"GOAP" de cascada de prioridades: cada oficio (`JobDetails`) trae 1-6 `GoapActions` ordenadas; el planificador (`WorkerManager::CheckActions`) prueba en orden hasta que una pasa `CheckConditionAndUpdateCost`; hambre/energía/sueño tienen prioridad absoluta sobre el oficio; ejecución separada en el mismo frame y los otros sistemas (animales/monstruos) en round-robin de 3 frames. Movimiento por flow fields recalculados en Unity Jobs.** El `GoapPlanner` del dump está VACÍO — el nombre es marketing de código, la planificación es la cascada.

## Los 8 hallazgos con evidencia
1. **Planificador decodificado al 100%** (RVA 0x1528744, 0x6F4 bytes): cascada `EatFood → (agotado? SleepInHut → SleepByBonfire) → primaryAction...senaryAction (hasta 6)`; máscara 0x042008C0 = acciones persistentes {SleepInHut, EatFood, SleepByBonfire, HideInTheWoods, Flee}.
2. **`mWorkers: List<AIAgent>[25]` indexado por Jobs** — el manager agrupa agentes POR OFICIO; los costes O(n) se reparten por frame (round-robin 3 frames en GameController::Update RVA 0x466054).
3. **Día = 300s hardcodeado** (dump.cs L307092) + asalto de monstruos 19:00/21:00/02:00 (MonsterManager consts) — la noche peligrosa dura ~2.2 min reales.
4. **XP = acciones completadas**: `OnFinishAction(action, xpGain=1)` → `GainXP`; nivel N requiere **N×30 XP** (RVA 0x1532708). El loop de trabajo ES el loop de progresión.
5. **Energía/hambre en INTs**: −1 energía por fase despierto (3/día), +2 dormido; −1 stomach/día (Dusk). `CanEat = stomach < maxStomach`. Agotado → solo come/duerme.
6. **TowerGuard esquiva 50%** (`Random.Range(0,1)>0.5 && IsJob(TowerGuard)`, RVA 0x5B5600) y daño = `daño − armaduraBase − armaduraObjeto` (anulable si <1).
7. **Flow fields con coste dinámico** (posiciones de TODOS los agentes) en Unity Jobs — cientos de agentes sin A* individual. El barco usa A* real en el mapa mundial 50×50.
8. **Guardado a mitad de acción**: `WorkerData.isExecutingAction + currentActionType` se serializan.

## Lo que aporta como referente (único frente a BF1/WorldBox/FO)
- **Prioridad fija con cascada de fallbacks** — más simple que utility y más expresiva que FSM pura: el oficio trae SU plan (lista ordenada) y el mundo solo vetoa precondiciones.
- **Flow fields + Jobs** como patrón de movimiento para poblaciones medianas (~40-60 agentes) con evitación incluida.
- **El barco y la mazmorra como "segundos juegos"** que REUTILIZAN el mismo AIAgent con otro manager (ICharacterManager / ICharacterManagerDungeons) — composición por interfaz.
- **XP por acción** — une economía y progresión en un solo loop (trabajar = subir nivel).
- **Asalto con horario de reloj** (19/21/02) en vez de "de noche": el jugador puede mirar la hora y prepararse.

## Pendientes / límites
- Valores numéricos de balance (vida de AgentTypes, daños, costes) viven en `CharacterDetails`/assets del APK y NO se extrajeron a este dump; además [MOD?] sesgo posible del menu mod.
- `ChaseAndAttack.execute` y otras ~30 corutinas de acciones no desensambladas (molde idéntico al documentado en EatFood/GoToSleep).
- La IA de animales (AnimalManager) y la del titan no se desensamblaron (misma interfaz, mismo patrón ExecuteActions).
