# RESUMEN — WorldBox (ingeniería inversa para Luis)

**Qué se hizo:** descarga del APK free de Android (0.22.21), dump IL2CPP completo (6.939 clases / 148.720 métodos), export de assets con AssetRipper, y decodificación de la IL real del juego (PC 0.51.2 vía índice público de la comunidad de mods) para recuperar los cuerpos de los métodos de IA. Documentación: `docs/ENGINE.md`, `docs/NPC_AI.md`, `docs/ARQUITECTURA.md`. Pseudocódigo navegable: `scripts/pseudo/` (jobs, tasks, motor, combate, batches, guerra, reproducción).

**Motor:** Unity 2022.3.11f1 + IL2CPP en Android (todo el gameplay en `libil2cpp.so` 59.5 MB, ofuscado sólo en nombres de framework; clases de dominio con nombres reales). PC es Mono sin ofuscar — por eso la comunidad de mods tiene la IL completa.

## Cómo funciona la IA de los NPCs (lo que importan los detalles)

1. **Un solo motor genérico, tres niveles.** `AiSystem<TSimObject,TJob,TTask,TAction,TCondition>` corre en cada Actor, cada Ciudad y cada Reino. Job (rol de vida) → Task (secuencia) → Action (atomo `Beh*`, 194 clases en esta build). Las condiciones (`Cond*`) son guards booleanos por task; el motor recorre la lista del job en orden (o barajada si `job.random`) y toma la primera que pasa. No hay planner ni scoring: la "utility" está en el orden de la lista.
2. **Composición en código, wiring en datos.** Las task se construyen con `addBeh(new BehGoToTileTarget())...` en `initTasksMobs()` etc. (≈8 KB de código ARM64 sólo para los mobs); qué jobs puede tener cada criatura es un campo del asset de la criatura (`ActorAsset.job[]`, `job_citizen[]`, `job_baby[]`). Añadir criatura nueva = asset + reusar actions existentes.
3. **BehResult de 8 valores** (Continue/Stop/RepeatStep/Skip/StepBack/RestartTask/ActiveTaskReturn/ImmediateRun) — control de flujo expressivo dentro de una task, más allá de un BT típico.
4. **Combate/aggro minimalista y eficaz**: memoria de agresores = HashSet de IDs (`_aggression_targets`) + "¿misma isla?" como LOS barata + `attackedBy`. El escaneo de enemigos tiene timeout aleatorio (≤0.1 s) y guards (peaceful/baby/dentro de edificio/task en combate). Opiniones (raza, guerra, lealtad, paz, distancia) como assets combinables deciden foes.
5. **Reproducción como catálogo**: 8 estrategias (sexual, budding, fission, parthenogenesis, spore, vegetative, soul-borne, divine) con world laws on/off y caps de población (`isMetaLimitsReached`).
6. **Diplomacia lenta**: tick cada 2 s, superpotencias, causas de guerra como assets (conquest/spite/rebellion/inspire/whisper), total war que revienta alianzas.
7. **Pathfinding A\* en grid + jerarquía por regiones** (path global de MapRegion + path local, cosido con "split path"; flags para barco/agua/lava/bloques/caminos).
8. **Performance (el truco real)**: actores agrupados en batches con 17 contenedores por categoría; jobs en 3 fases (pre → PARALELO → post); **random tick skips** (cada job salta ticks al azar, estilo Minecraft); ticks lentos por sistema (diplomacia 2 s, tasks de ciudad 0-5 s); render desacoplado de sim (sólo listas de visibles, sprites precalculados por lotes de 256 en paralelo); caches por doquier (`_traits_cache`). Benchmarks por job integrados.

## Lecciones accionables para tus juegos (NEM etc.)

- **Copia el patrón Job→Task→Action + Condiciones**: es simple de implementar (un afternoon el core), debuggeable (log de job/task/action), y data-driven en los dos extremos (asset de criatura ↔ catálogo de acciones). Es esencialmente un BT con utilidad implícita por orden.
- **Un enum de resultado rico** (8 valores) evita los hacks típicos de BT de "success/running".
- **Throttling por capas es lo que da escala**: no intentes 60 Hz por agente. Escaneo de targets ≤10 Hz aleatorizado, decisiones de ciudad cada 2-5 s, diplomacia cada 2 s.
- **Agrupa updates por categoría en contenedores** y paraleliza por batch con fase de "aplicar resultados" en main thread (anti data-race); el juego usa locks por sistema + `shouldRetry` en las acciones.
- **LOD de IA por tipo de unidad en el asset** (`has_ai_system`, `split_ai_update`, `skip_fight_logic`, `aggression` como int) — barato y flexible.
- **Memoria de aggro como HashSet de IDs** + misma-isla en vez de LOS: barato, suficiente para emergencia.
- **Random tick skips + RNG por batch** = determinismo con carga amortiguada.
- **La capa "Decision" con cooldowns (0.51.2)** es la evolución que añadió el propio Karpenko cuando el motor Job/Task se quedó corto — buen indicio de dónde duele el diseño (decidir, no ejecutar).

## Caveats
- Análisis mixto de versiones: estructura y strings = **Android 0.22.21** (tu build); cuerpos de métodos = **PC 0.51.2** (misma familia de código, 2 años más de desarrollo — las diferencias están marcadas en `NPC_AI.md`).
- Los sprites de unidades van por un atlas custom zlib (`assets/textures/texture_atlas0..3`), no extraídos a PNG (formato propietario del juego).
- No se redistribuye nada: repo privado, uso investigativo.

## Ficheros entregados
- `docs/ENGINE.md` · `docs/NPC_AI.md` · `docs/ARQUITECTURA.md` · este `docs/RESUMEN.md`
- `scripts/il2pseudo.py` + `scripts/pseudo/*.cs` (10) + `scripts/dump_*.cs` (24)
- `decompiled/il2cpp/` (dump.cs & co), `decompiled/assetripper_out/`, `decompiled/raw/`, `decompiled/worldbox-distillation/` (índice PC), `decompiled/analysis/`
- `apk/worldbox-0.22.21.apk` (152.9 MB — no subirlo al repo si pesa >50 MB, ver README raíz)
