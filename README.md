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
