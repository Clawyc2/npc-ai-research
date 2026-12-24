# RESUMEN.md — RimWorld Alpha 6 (0.6.532): lectura ejecutiva

> Análisis definitivo del C# decompilado (1.465 archivos, ILSpy) en `csharp/`. Documentos: `ENGINE.md` (motor), `NPC_AI.md` (IA completa con evidencia), `LECCIONES.md` (qué robar para JS/Godot). Quinto referente tras WorldBox, Final Outpost, Bonfire 1 y Bonfire 2 (ver `../../bonfire/docs/COMPARATIVA.md`).

## TL;DR (5 bullets)

1. **Cascada de prioridades, no utility ni FSM**: un árbol (`ThinkTree`, definido en XML por raza, `Verse/ThinkTreeDef.cs:5`) donde `ThinkNode_Priority` devuelve el PRIMER hijo que dé job (`Verse/AI/ThinkNode_Priority.cs:5-17`). El orden es la prioridad. Arriba: cola del jugador → emergencias → necesidades → trabajo → wander.
2. **El trabajo es un sistema de escaneo**: `JobGiver_WorkRoot` recorre los tipos de trabajo por prioridad del jugador (1-4) y cada `WorkGiver` busca objetivos en listas globales / zonas por BFS de regiones (máx 30, `Verse/GenClosest.cs:31`). 26 WorkGivers, 44 tipos de Job, 41 JobDrivers, 10 helpers de Toils.
3. **La ejecución es una receta de Toils**: Job = datos (targets+params); JobDriver = secuencia de pasos atómicos con fail-conditions evaluadas CADA tick (`Verse/AI/JobDriver.cs:135-186`). El mundo invalida jobs en ≤1 tick; no hay re-planificación, hay fallo rápido.
4. **Reservas y designaciones**: una lista plana de reservas con release-all-on-job-end (`Verse/AI/Pawn_JobTracker.cs:138`) evita trabajo duplicado; las designaciones convierten la intención del jugador en trabajo escaneable.
5. **Emergencias interrumpen de verdad**: daño en melee mata el job en el mismo golpe (`RimWorld/Verb_MeleeAttack.cs:148-158`); el mood bajo el umbral (10+traits) provoca breaks probabilísticos cada 150 ticks (12,5%) que sustituyen el subárbol de conducta (`RimWorld/Pawn_PsychologyTracker.cs:95-98`, `RimWorld/PsychologyUtility.cs:33-66`).

## Hallazgo más valioso

**"Pensar" es un evento, no un bucle**: `MindTick` está vacío (`Verse/AI/Pawn_Thinker.cs:22-24`); el árbol solo se evalúa cuando el job termina (`Verse/AI/Pawn_JobTracker.cs:46-49`), y un `Wait(1)` tras el éxito evita el doble-think (`:153-158`). Con decenas de pawns NO necesitas caching ni timers de pensamiento — necesitas trabajos largos con fail-conditions. Esto invierte la implementación naive (decidir cada N ticks) y explica por qué RimWorld escala.

## Números para dimensionar un clon

| Pieza | Líneas (A6) | Esfuerzo replica JS/Godot |
|---|---|---|
| `JobGiver_WorkRoot` | 113 | días |
| `ReservationManager` | 176 | horas |
| `JobDriver` (intérprete Toils) | 281 | días |
| `PathFinder` (A*) | 438 | ~1 semana |
| `JobDriver_HaulToContainer` | 40 | horas (patrón) |
| Total núcleo IA | — | **~2-3 semanas** (`NPC_AI.md §11`) |

## Caveats

- Alpha 2014: **sin Joy/recreación** (ningún `JoyGiver*`), reservas sin stack-count, sin ThinkNode caching, IA de grupo solo para enemigos. La arquitectura del RimWorld 1.x moderno es esta misma base.
- El ThinkTree del colono en concreto vive en XML de datos (no en el DLL); su estructura se infiere de los nodos C# (flags `onlyEmergencyWork`, gates condicionales) — así está documentado en `NPC_AI.md §1`.
- Reglas respetadas: solo lectura dentro de `rimworld-alpha6/` (más la ampliación pedida de `bonfire/docs/COMPARATIVA.md`), sin git.
