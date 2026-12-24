# ENGINE — Final Outpost (versión free 2.3.39)

## Identificación del juego
- **Juego:** Final Outpost (Luis lo llama "Final Outposts") — survival/estrategia pixel-art de base-building con zombies. La versión de pago es "Final Outpost: Definitive Edition" (`com.ExabyteGames.FinalOutpostDE`); la **free** analizada aquí es `com.ExabyteGames.FinalOutpost` (misma versión de código 2.3.39, edition-free con bloques de demo: namespace `Game.Demo` → `BlockAreaIfDemo`, `WishlistButton`, `DemoBeatenMenu`).
- **Developer:** Exabyte Games (exabytegames.com), estudio indie. Disponible en Play Store, App Store y Steam. Web oficial: finaloutpostgame.com.
- **Paquete:** `com.ExabyteGames.FinalOutpost`, versionName **2.3.39**, versionCode 21546, minSdk 24, targetSdk 36.

## Engine: **Unity IL2CPP**
Evidencia (carpetas `raw/`):
| Firma | Archivo | Conclusión |
|---|---|---|
| `lib/armeabi-v7a/libunity.so` (16,9 MB) | split `config.armeabi_v7a.apk` | Unity |
| `lib/armeabi-v7a/libil2cpp.so` (92,5 MB) | ídem | Backend **IL2CPP** (no Mono) |
| `assets/bin/Data/Managed/Metadata/global-metadata.dat` | base APK | Metadatos IL2CPP → dumpable |
| `lib_burst_generated.so` | ídem | Unity Burst (jobs nativos) |
| `librealm-wrappers.so` + `Realm.dll` | ídem | Persistencia con **Realm DB** (no SQLite/PlayerPrefs) |
| `assets/aa/Android/*.bundle` (73) | base APK | **Addressables** para el contenido (configs/sprites en bundles con nombre) |
| `AstarPathfindingProject.dll` | DummyDll | **A* Pathfinding Project** (Aron Granberg) para el pathfinding |
| `ExabyteGames.StateMachineLibrary.dll` | DummyDll | FSM propia del dev |
| Unity 2D Animation / SpriteShape / URP | DummyDll | Juego 2D pixel-art |

- **Versiones de Unity:** 2022.3.72f1 (extraída de globalgamemanagers / instalación en VPS).
- **Arquitectura del APK:** XAPK = base.apk + split armeabi-v7a (las librerías nativas están en el split, no en el base).

## Pipeline de descompilación ejecutado
1. **Descarga**: `apkeep -a com.ExabyteGames.FinalOutpost -d apk-pure apk/` → XAPK 107 MB.
2. **Unzip del contenedor** → `base.apk` (67,5 MB) + `config.armeabi_v7a.apk`.
3. **Unzip del base** → `raw/` (assets, manifest binario).
4. **Il2CppDumper** (v6.7.46 net7, corriendo con `DOTNET_ROLL_FORWARD=Major` sobre .NET 8) sobre `libil2cpp.so` + `global-metadata.dat` → `decompiled/il2cpp/`:
   - `dump.cs` (42 MB): TODAS las clases/campos/firmas con RVAs (Il2Cpp v31, sin protección: "This file may be protected" es solo aviso; dummpeó completo).
   - `DummyDll/` (DLLs stub para ILSpy), `script.json` (RVA→método, para símbolos), `stringliteral.json`, `il2cpp.h`.
5. **Desensamblado dirigido** (capstone, modo **ARM** — el .so es ARM puro, no Thumb) de funciones clave de IA con símbolos resueltos → `scripts/disasm/*.asm`.
6. **Assets**: UnityPy 1.25 + `TypeTreeGeneratorAPI` instalado; los MonoBehaviour del build no traen typetree, así que los configs se parsearon **a mano** con layouts binarios derivados de dump.cs (`scripts/parse_configs_final.py`) sobre los bundles Addressables. Sprites extraídos con `scripts/extract_assets.py` (70 PNGs únicos (774 objetos, deduplicados por nombre) → `assets/sprites/`).

## Tools del VPS usadas
`apkeep`, `dotnet` (.NET 8 + roll-forward), Il2CppDumper (`/opt/il2cppdumper`), `capstone` + `UnityPy` (pip `--break-system-packages`, python3.12 del sistema), unzip.

## Notas técnicas importantes
- El RVA de dump.cs **coincide** con el offset de archivo del .so (primer LOAD vaddr=0) y el código es **ARM mode** (no Thumb) — 2 pitfalls que hacen fallar el desensamblado ingenuo.
- Los cuerpos de método NO están en dump.cs (stubs vacíos): la lógica real se obtiene desensamblando libil2cpp.so en los RVA listados.
- El balance numérico (stats de zombies, oleadas, prioridades) vive en **ScriptableObjects dentro de los bundles Addressables** con nombre descriptivo (`essentials_assets_data_zombiesystemconfig_*.bundle` etc.).
