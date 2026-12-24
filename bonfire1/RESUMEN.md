# Bonfire 1 — RESUMEN ejecutivo

**Juego**: The Bonfire: Forsaken Lands (Xigma Games, 2018), Unity IL2CPP, iOS IPA 2.2, binario limpio.
**Género**: survival nocturno 2.5D con aldeanos que trabajan de día y defienden de noche.
**Docs**: `ENGINE.md` (arquitectura) · `NPC_AI.md` (IA con RVAs y fórmulas) · `analysis/` (36 clases extraídas).

## Arquitectura en una frase
**FSM de patrón State (41 acciones indexadas por enum) dirigida por eventos de fase día/noche, con oficios data-driven (`JobData[18].canWork[4]`) y corutinas como "cerebro" de cada acción.** No hay planner ni scoring: la prioridad es fija (comer/dormir > oficio) y el jugador solo asigna oficios.

## Los 6 hallazgos con evidencia
1. **`ChangeState` = 2 llamadas virtuales** (RVA 0xB0CE8): `actions[actual].OnExit()` → `currentState=nuevo` → `actions[nuevo].OnStart(...)`. Toda la FSM del juego cabe en 0x180 bytes de ARM64.
2. **El 25% exacto**: cada fase del día dura `dayCycleLength * 0.25` (RVA 0xC7ED0) — Night/Dawn/Day/Dusk simétricos.
3. **Gate de trabajo = `bool[4]`**: `CanWorkNow(job, fase)` (RVA 0xE7938) es un índice a `JobData.canWork[(int)fase]`. Mineros duermen, guardias vigilan.
4. **Combate reproducible**: daño = `Random.Range(minBaseDamage, maxBaseDamage) + arma`; efectivo = `max(daño − armadura, 0)` (RVA 0xB0B2C); power = `(dmg+arma) + alcance + (armadura+bloqueo)` (RVA 0xB3CEC). Solo Guard(5)/Warrior(7) responden a enemigos — `(myType|2)==7` (RVA 0xB2FE0).
5. **Exploración = dado**: `Random.Range(1,100) > 39` → ciudad nueva (≈60%), si no MUERE el explorador (40%), primera expedición garantizada; vuelta en `gameDays+2` (RVA 0x110050/0x10FC00).
6. **Población = cabañas**: `10 + 10·[HutWoods] + 10·[HutRiver] + 10·[HutTemple]` → máx 40 (RVA 0x10DB58).

## Rasgos (Character::SetStats RVA 0xC292C)
- QuickFooted: run ×1.25 · Strong: armadura 4 vs 2 · resto: sin efecto mecánico en el binario.
- Lluvia (RainFX): velocidad ×0.5 global + `walkSlow`.
- Trait != Honest → corutina `turnIntoThiefCheck` cada anochecer (0xB2084); StudyingTexts → `turnIntoAlchemistCheck` (0xB20C4). El drama narrativo nace de stats.

## Lo que aporta como referente (vs WorldBox/Final Outpost)
- **Día/noche estricto como ESTRUCTURA de la IA** (no como ambiente): la fase decide el 100% del comportamiento (trabajo/sueño/ataque) mediante gates `bool[4]`.
- **Roles por ASIGNACIÓN del jugador + árbol de progresión simple** (`upgradeFrom`) con requisitos de edificio/recurso.
- **Eventos narrativos deterministas** (thief/alchemist/insane) disparados por stats al anochecer — storytelling emergente barato.
- **Riesgo con dado explícito** en la expedición (60/40) — decisiones de gestión, no de simulación.
- **Pooling agresivo** de actores (vivos/muertos/huesos en stacks) para móvil 2018.

## Cómo replicarlo (extracto de decisiones)
- FSM enum-indexada + acciones-objeto con 4 slots (Check/OnStart/OnExit/OnPhaseChange) — replicable en ~200 líneas JS.
- Managers que no piensan: solo pool + notificación de eventos (fase, lista de enemigos).
- Corutinas = comportamiento; `ProcessStarted/Ended` al manager para UI/sonido.
- Todo el balance en datos serializados (JobData, min/max spawn delay, dayCycleLength) → editable sin tocar código.

## Pendientes / límites de este análisis
- `eat()`: lógica decodificada (RVA 0xB2900) pero sin BL-callers en el binario → disparador probablemente en eventos de animación (assets, no disponibles en el IPA dump).
- Los valores serializados de escena (dayCycleLength, min/maxSpawnDelay, stats de wolf/chupacabra/spider) viven en assets de Unity no incluidos en el dump.
- No se desensamblaron las ~40 corutinas de Action* restantes (patrones idénticos a ActionAttack/Sleep/WakeUp documentados).
