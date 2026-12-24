# WorldBox — Arquitectura (mapa del código con evidencia)

> Todo apunta a ficheros reales bajo `worldbox/`. Líneas = `decompiled/il2cpp/dump.cs` (Android 0.22.21) salvo que diga PC.

## Visión general

```
┌────────────────────────────────────────────────────────────────────┐
│ Unity 2022.3.11f1 + IL2CPP (Android)                               │
│                                                                    │
│  libil2cpp.so ── Assembly-CSharp (ofuscado en nombres framework)   │
│   ├── MapBox (monobehaviour raíz del mundo)                        │
│   │     ├── tilesMap[,] tilesList[] WorldTile (grid)               │
│   │     ├── units (ActorManager) cities wars kingdoms clans        │
│   │     │   cultures diplomacy buildings plots alliances           │
│   │     ├── regionPathFinder, ZoneCalculator, RoadsCalculator      │
│   │     ├── FireLayer LavaLayer GreyGooLayer ConwayLife (!)        │
│   │     └── WorldLaws (toggles de simulación)                      │
│   ├── AssetManager (librerías estáticas de contenido)              │
│   │     job_actor + tasks_actor (BehaviourTaskActorLibrary)        │
│   │     job_city + tasks_city, job_kingdom + tasks_kingdom         │
│   │     opinion_library, loyalty_library, base_stats_library       │
│   │     citizen_job_library, personalities, moods, professions     │
│   │     traits, trait_groups, raceLibrary, actor_library, ...      │
│   ├── Actor : ActorBase : BaseSimObject                            │
│   │     └── ai : AiSystemActor (Job→Task→Action + Conditions)      │
│   ├── City / Kingdom : BaseSimObject con su propio AiSystem        │
│   └── JobManagerActors (batches pre/parallel/post)                 │
│                                                                    │
│  assets/textures/texture_atlas0..3 (zlib, atlas custom propio)     │
│  assets/modules/ (WIP mods), assets/mods/ (test_asset_load)        │
└────────────────────────────────────────────────────────────────────┘
```

## Clases clave del gameplay (dump.cs Android)

| Clase | Líneas dump.cs | Notas |
|---|---|---|
| `MapBox` | 7169-7857 | Contenedor del mundo: 690 líneas de campos; `instance` singleton, `tilesMap`, managers |
| `BaseSimObject` | 22419-22555 | Base de todo objeto simulado (stats, status effects, data) |
| `ActorBase` | 21480-21905 | Path (current_path/global/split), attackTarget, traits+timers, personality, `ai`, citizen_job |
| `Actor` | 48499-48901 | Pipeline u1-u10/b1-b6, combate, cultura, profesión, reproducción |
| `ActorData` | 21910-22035 | Datos serializables del actor (save) |
| `ActorTrait` | 9017-9149 | Sistema de traits (con grupos: body/mind/spirit/fun/special/misc) |
| `Race` | 27103-27268 | Definición de raza |
| `City` | 42257-42749 | Ciudad: zonas, ciudadanos, buildings |
| `CityData` | 42763-42803 | Persistencia |
| `KingdomData` | 36006-36039 | Reino |
| `DiplomacyRelationData` | 35508-35519 | Relación diplomática |
| `WarData` | 40142-40164 | Guerra |
| `MapBox`/`WorldLaws` | — | 27 world_law_* (strings) |
| `GodPower`/`PowerLibrary` | 13066-13291 | Poderes divinos del jugador |
| `AssetManager` | 9435-9533 (campos) | Todas las librerías de contenido (ver arriba) |
| `AStarParam`/`AStarFinder` | 108266-108311 | Pathfinding grid A* |
| 194 `Beh*` | 109376-112222 | Acciones de IA (bloque contiguo) |
| 22 `Cond*` | 112770-112980 | Condiciones |
| `BehaviourTaskActorLibrary` | ~112629 | initTasksMobs/Dragons/UFOs/Boats |

## Sistema de assets propio

- **`Asset`** es la clase base del contenido del juego (NO UnityEngine.ScriptableObject puro — heredan de Asset con `id`, `create()`, `init()`, `linkAssets()`), guardadas en `AssetLibrary<T>` con get/add. Las librerías son **singletons estáticos en `AssetManager`**.
- El contenido "de datos" (razas, traits, war types, stats, opinions) viene serializado en los .asset de Unity (extraídos: `decompiled/assetripper_out/ExportedProject/Assets/Resources/wars/war_conquest.asset` etc.) + lo construido en código (`initTasks*`).
- **Sprites de unidades**: sistema de atlas custom heredado del proyecto original (pre-Unity): `assets/textures/texture_atlas0..3` (zlib). El wiki de modding lo confirma: "WorldAtlas" sprite sheets. AssetRipper sólo recupera los sprites estándar (165) — las texturas de unidades van por este canal custom.
- **Escenas**: `World.unity` es mínima (~2 KB: el mundo es 100% procedural desde seed) + `LoadingScreen.unity`.

## Persistencia
- `SaveManager` en MapBox; `ActorData`/`CityData`/`KingdomData`/`ActorDataObsolete` (migración), `prepareForSave()/loadFromSave()` en Actor. IDs long (Dictionary<long,TObject> en SystemManager).
- `Resources/test_saves/` en el APK.

## SDKs y servicios (evidencia del manifest/properties)
- Firebase Analytics (C++ 11.6.0 + config `google-services.json` incluido, project `worldbox-g`)
- IronSource + AdMob (ads), Google Play Billing (IAP — los traits de razas son IAP en Android free)
- FMOD (audio), DOTween, Newtonsoft.Json, Lottie, `ConwayLife` (¡implementa Conway's Game of Life para algo del mundo — probablemente vegetación/creep!)

## Mods (soporte nativo experimental)
- `assets/mods/` (con `test_asset_load/powers/smile/iconSmilePlanet.png` de ejemplo) y `assets/modules/` con `readme.txt`: "work in progress. Nothing to do here". El modding real (NML/BepInEx) usa `worldbox_Data/StreamingAssets/mods` en PC con "experimental mode" (strings: `mods_warning`, `option_description_experimental_warning`).

## Estructura de ficheros de este análisis

```
worldbox/
├── apk/worldbox-0.22.21.apk          (152.9 MB — NO commitear si repo >50MB)
├── decompiled/
│   ├── raw/                          (unzip del APK: lib/, assets/, dex, manifest binario)
│   ├── il2cpp/                       (dump.cs 24MB, il2cpp.h, script.json, stringliteral.json, DummyDll/91 assemblies)
│   ├── assetripper_out/ExportedProject/  (assets YAML + Scripts/ stubs C# 1.423 ficheros)
│   ├── worldbox-distillation/        (índice community PC 0.51.2 con IL — 原包/api/*.jsonl 331MB)
│   └── analysis/disasm-unitsmanager-update.txt   (aarch64 objdump)
├── scripts/
│   ├── il2pseudo.py                  (IL→pseudocódigo; la herramienta del análisis)
│   ├── dump_*.cs                     (19 clases clave extraídas de dump.cs)
│   └── pseudo/*.cs                   (10 ficheros: jobs, tasks, motor, targeting, batches, war/repro...)
└── docs/                             (ENGINE.md, NPC_AI.md, ARQUITECTURA.md, RESUMEN.md)
```

## Reproducibilidad del pipeline
1. `apkeep -a com.mkarpenko.worldbox -d apk-pure apk/` — FALLA silenciosamente (exit 0, sin fichero). Usado apksum vía curl (POST del form → redirect a dl.apksum.com con token `dv`/`st`).
2. Il2CppDumper 6.7.46 (net6) sobre `libil2cpp.so` arm64 + `global-metadata.dat` (metadata v29).
3. AssetRipper GUI.Free headless: `--headless --port 12700`; `POST /LoadFile (path)`; `POST /Export/UnityProject (path)`.
4. `aarch64-linux-gnu-objdump -d --start-address=... --stop-address=...` para métodos concretos (RVA desde dump.cs).
5. `scripts/il2pseudo.py Clase método` sobre `raw_game_api.types.jsonl` (PC) para cuerpos.
