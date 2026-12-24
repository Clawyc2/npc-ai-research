# npc-ai-research

Estudio del **comportamiento de NPCs** en dos juegos, para diseñar la IA de
juegos propios (vanilla JS/Canvas, Godot).

## WorldBox 0.51.2 (Unity) — sistema de decisiones utility-based

- **`worldbox/NPC_DESIGN_GUIDE.md`** ← EMPEZAR AQUÍ. Guía de 683 líneas para
  replicar el sistema: motor Job→Task→Action, selector softmax-ruleta con
  capas tipo Maslow, cooldowns, personalidad por assets. Snippets vanilla JS
  y GDScript listos, 10 errores comunes, checklist.
- `worldbox/NPC_DECISIONS_CATALOG.md` — las 127 decisiones en tabla humana
- `worldbox/decisions_catalog.json` — catálogo machine-readable (weight,
  cooldown, prioridad, flags, task) para usar como data directa
- `worldbox/NPC_AI.md` — análisis técnico completo (cadena de decisión,
  BehMakeDecision, batching, reproducción, guerra) con evidencia archivo:línea
- `worldbox/BehMakeDecision_decisions.cs` — pseudocódigo decodificado de la
  capa de decisiones
- `worldbox/RESUMEN.md` / `ARQUITECTURA.md` / `ENGINE.md` — síntesis y mapa

## Final Outpost (Unity) — zombies FSM + aggro por ruido

- `final-outpost/NPC_AI.md` — FSM de 4 corrutinas, sistema de ruido
  (NoiseTracker, sensibilidad), fórmulas de targeting verificadas en
  ensamblador, vida diaria (hambre/nacimientos/comercio), stats de 16 zombies

## Hallazgo clave

El 20% de "irracionalidad" de los NPCs de WorldBox es INTENCIONAL
(`Actor.cs:4368`): los actores se saltan las capas de prioridad 1 de cada 5
veces — salvo guerreros con orden de ataque. Combinado con ruleta softmax
(no argmax) y cooldowns desincronizados: el secreto de NPCs vivos,
replicable en ~300 líneas.

## Nota legal

Este repo contiene SOLO análisis, guías y datos extraídos para estudio
(cifras de balance, arquitectura, fórmulas). No contiene código fuente
ni assets de los juegos. El material crudo de la ingeniería inversa vive
en repos privados.

## Bonfire 1 + Bonfire 2 (Xigma Games) — dumps IL2CPP

- `bonfire1/` — The Bonfire: Forsaken Lands (iOS 2.2, LIMPIO): dump.cs 5.3MB,
  script.json, il2cpp.h, stringliteral.json, DummyDll, global-metadata.dat
  (sin cifrar, v24). El código está en el Mach-O (iOS lo integra).
- `bonfire2/` — The Bonfire 2: Uncharted Shores (Android v1.64.0.8, MENU MOD —
  valores posiblemente parcheados, estructura confiable): dump.cs 11.6MB +
  metadata v24 sin cifrar.
- APK/IPA descargables en la pestaña **Releases**.

Análisis NPC de ambos en curso (mismo estándar: evidencia archivo:línea/RVA).

## Bonfire — análisis NPC (completo)

- `bonfire1/NPC_AI.md` — FSM de 41 acciones con el día/noche como cerebro
  (cada fase = 25% del ciclo), fórmulas de combate y exploración 60/40
- `bonfire2/NPC_AI.md` — el 'GOAP' revelado: cascada de prioridades
  data-driven (hambre/energía siempre ganan), 35 GoapActions, flow fields
- `bonfire/COMPARATIVA.md` — tabla de los 4 referentes del género
- `worldbox/NPC_DESIGN_GUIDE.md` — ahora 737 líneas: incluye la sección
  Bonfire (el tercer referente)

## RimWorld Alpha 6 — ThinkTree + sistema de trabajos (completo)

- `rimworld/` — 1,465 .cs decompilados (build DRM-free 0.6.532) + docs
- `rimworld/NPC_AI.md` — la cadena completa: ThinkTree (orden=prioridad,
  sin scoring), WorkGivers que escanean, Jobs compuestos de Toils con
  fail-conditions por tick, reservas, interrupciones de emergencia
- `rimworld/LECCIONES.md` — qué robar para JS/Godot con snippets
- `bonfire/COMPARATIVA.md` — ahora 5 referentes

**Hallazgo clave**: 'pensar' es un evento, no un bucle — MindTick está
VACÍO; el árbol solo se evalúa al terminar el job. Los jobs largos con
fail-conditions por tick que mueren solos cuando el mundo invalida,
más re-think inmediato con backoff, reemplazan los timers de decisión.
