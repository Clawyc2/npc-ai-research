# WorldBox — Engine (evidencia técnica)

**Juego:** WorldBox — Sandbox God Simulator (Maxim Karpenko / SuperWorldBox)
**APK analizado:** `apk/worldbox-0.22.21.apk` — 152.9 MB, package `com.mkarpenko.worldbox`, versión **0.22.21** (free, Google Play build)
**Fuente de descarga:** apksum.com (`dl.apksum.com/download/com.mkarpenko.worldbox-0.22.21-free`), APK firmado, sin modificaciones.

## Veredicto: **Unity + IL2CPP** (no Godot, no engine C++ custom)

Contrario a la creencia popular ("WorldBox es un motor C++ custom porque mueve miles de agentes"), WorldBox es un juego **Unity**. El motor de simulación pesado está en C# compilado a nativo con **IL2CPP**, no en un .so propio.

### Cadena de evidencia (ficheros reales extraídos)

| Evidencia | Fichero | Detalle |
|---|---|---|
| libunity.so | `decompiled/raw/lib/arm64-v8a/libunity.so` (17.7 MB) | Runtime Unity completo |
| IL2CPP | `decompiled/raw/lib/arm64-v8a/libil2cpp.so` (59.5 MB) | Todo el C# del juego compilado a ARM64 nativo |
| Metadata IL2CPP | `decompiled/raw/assets/bin/Data/Managed/Metadata/global-metadata.dat` (11.5 MB) | Magic `AF 1B B1 FA`, versión de metadata 29 |
| Versión de Unity | `decompiled/raw/assets/bin/Data/00000000000000000000000000000000` | String `2022.3.11f1` en cabecera; también en `libunity.so` |
| DEX = sólo glue | `classes*.dex` (3) | SDKs Android (Firebase/IronSource/ads/IAP), cero gameplay |
| Dump exitoso | `decompiled/il2cpp/dump.cs` (24.3 MB, **6.939 tipos**, **148.720 métodos con RVA**) | Generado con Il2CppDumper 6.7.46 sobre libil2cpp.so + global-metadata.dat |
| Assembly-CSharp | `decompiled/il2cpp/DummyDll/Assembly-CSharp.dll` (+90 assemblies) | DLLs stub regenerados del metadata |

### Arquitectura por ABI
- `lib/arm64-v8a/` y `lib/armeabi-v7a/` — builds duales.
- Audio: **FMOD** (`libfmod.so`, `libfmodstudio.so`, `Master.bank`, `Master.strings.bank`).
- Audio espacial: `libresonanceaudio.so` (Resonance Audio de Google).
- Analytics/ads/IAP: Firebase C++ 11.6.0, IronSource, Google Ads, billing (`google-services.json` con project `worldbox-g` — configuración incluida por el dev).

### Anti-ingeniería inversa (IMPORTANTE)
El build Android **está ofuscado a nivel de nombres** (obfuscator tipo Beebyte): las clases *framework* del juego se llaman `dcbbbeddbbdeecbeddeceed`, `bbcddeeeebcdbcbcddbbebc`, etc. (sólo letras b-e, 24 chars). **PERO** las clases de dominio del gameplay (`Actor`, `ActorBase`, `BehGoToTileTarget`, `City`, `MapBox`, `Race`, `AStarFinder`…) y los métodos del pipeline de update (`b3_findEnemyTarget`, `u7_checkTraitEffects`…) **conservan sus nombres reales**. Eso hace el dump.cs perfectamente navegable.

Dato clave para comparar: la build **PC (Steam) es Mono SIN ofuscar** — `Assembly-CSharp.dll` con nombres limpios. La comunidad de modding (NeoModLoader/BepInEx/NCMS) trabaja sobre esa versión. Ver `NPC_AI.md` §fuentes.

### Nota histórica
- Versiones antiguas de WorldBox (<0.12, ~2019, "Super WorldBox") sí fueron un proyecto propio con sprites custom — la base de datos de texturas custom (`assets/textures/texture_atlas0..3`, ficheros **zlib** con formato propio de atlas) es herencia de esa era y el juego Android aún la usa para unidades/edificios en vez de SpriteRenderers estándar de Unity.

## Herramientas usadas (pipeline reproducible)
1. **Descarga:** `apkeep` (falló silenciosamente) → apksum con `curl` (POST del form de descarga → redirect a `dl.apksum.com`).
2. **Unzip crudo:** `unzip apk/worldbox-0.22.21.apk -d decompiled/raw/`.
3. **Il2CppDumper 6.7.46** (build `net6`, corrige con `DOTNET_ROLL_FORWARD=LatestMajor` sobre dotnet 8):
   `dotnet Il2CppDumper.dll decompiled/raw/lib/arm64-v8a/libil2cpp.so decompiled/raw/assets/bin/Data/Managed/Metadata/global-metadata.dat`
   → `dump.cs`, `il2cpp.h`, `script.json`, `stringliteral.json`, `DummyDll/` (en `decompiled/il2cpp/`).
4. **AssetRipper** (`/opt/assetripper/AssetRipper.GUI.Free --headless --port 12700`, API HTTP: `POST /LoadFile`, `POST /Export/UnityProject`) → `decompiled/assetripper_out/ExportedProject/` (assets deserializados a YAML, scripts C# stub con campos/constantes reales, 1.423 .cs, escenas `World.unity`/`LoadingScreen.unity`).
5. **Desensamblado dirigido:** `aarch64-linux-gnu-objdump -d --start-address=<RVA> --stop-address=<RVA> libil2cpp.so` (RVAs tomados de dump.cs). Ej: `decompiled/analysis/disasm-unitsmanager-update.txt`.
6. **Decompilación IL desde índice de la comunidad** — ver `NPC_AI.md` §fuentes: `scripts/il2pseudo.py` traduce IL → pseudocódigo C#.

## Community work reutilizado (fase 1 research)
- **WorldBoxOpenMods/ModLoader (NeoModLoader)** — mod loader C# para WorldBox; su README documenta que "standard mobile versions are IL2CPP and can't be modded" (confirma IL2CPP en Android) y que PC es Mono.
- **Wiki oficial de modding** (fandom) — confirma `Assembly-CSharp.dll` (Mono) en PC, clases `Actor`, `ActorBase`, `MapBox`, `ActorTraitLibrary`, `PowerLibrary`, y los atlas `WorldAtlas`/`SpriteAtlas`.
- **peigu666/worldbox-distillation** (clonado en `decompiled/worldbox-distillation/`) — índice JSONL del `Assembly-CSharp.dll` **PC v0.51.2 build 719 (Unity 2022.3.60f1)** con firma SHA-256 del DLL, que incluye **cuerpos IL completos de cada método** (2.906 tipos del juego). Es el "distillado" que la comunidad de mods chinos usa para AI-assisted modding. License MIT, repo público.

## Addendum: APK 0.51.4 (dic-2026)

Luis aportó `/root/worldbox/WorldBox0_50.apk` (versionCode 725, versionName
**0.51.4**, 157MB): trae `global-metadata.dat` (12.8MB) pero CERO .so
(split arm64 no incluido). El metadata NO está cifrado por completo: solo
los primeros ~6.9MB (entropía 8.000); desde 0x6a0000 al final hay ~6MB de
tablas EN CLARO (entropía 3.4-5.9). De ahí se extrajeron 22.743 nombres
únicos — incluidos BehMakeDecision (x2), DecisionsLibrary,
UtilityBasedDecisionSystem, NeuroLayer: la capa de decisiones SÍ existe en
Android 0.51.4. Lista completa: `worldbox/scripts/names_0_51_4_android.txt`
(647 Beh*, 534 IDs snake_case de decisiones/behaviors).
Nota: no hizo falta fuerza bruta — la "protección" es cifrado parcial.
