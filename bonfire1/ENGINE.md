# Bonfire 1 — ENGINE y arquitectura (The Bonfire: Forsaken Lands, iOS 2.2, 2018)

> Fuente: `bonfire1/decompiled/dump.cs` (5.3MB, Il2CppDumper sobre IPA iOS 2.2, metadata v24 SIN cifrar), `script.json` (RVAs, 32.011 métodos), `stringliteral.json` (4.920 literales) y desensamblado ARM64 con capstone sobre `decompiled/thebonfire-arm64.bin` (Mach-O, base VA 0x100000000, RVA == file offset).
> Binario LIMPIO (sin mod). Todas las cifras de este doc vienen de este binario.

## 1. Qué es (inventario de clases)

| Métrica | Valor | Evidencia |
|---|---|---|
| TypeDefs totales | 3.351 | `grep -c 'TypeDefIndex' dump.cs` |
| Clases (class) | 1.530 | recuento del dump |
| Namespaces | 621 clases en namespace global | `/tmp/bf1_global_classes.txt` |
| Top namespaces NO-juego | Steamworks 364, UnityEngine 262, FMOD 176 | recuento |
| Motor | Unity IL2CPP, iOS ARM64, FMOD audio, DOTween | `DG.Tweening` y `FMODUnity` en dump.cs |

**Assembly-CSharp = namespace global.** Todo el gameplay vive sin namespace (estilo indie 2017-2018): `AI`, `EnemyAI`, `WorkerManager`, `EnemyManager`, `DayNightController`, `ResourceManager`, `JobManager`, `GameController`, `TradeManager`, `DungeonManager`, `FinalBattleController`, más ~40 clases `Action*` (una por estado del NPC) y decenas de enums.

## 2. Arquitectura general (visión de pájaro)

```
GameController (escena principal, input del jugador)
   ├── DayNightController ── reloj del mundo (4 fases exactas de 25% del ciclo)
   │       └── notifica OnDayPhaseChange a TODOS los subscriptores
   ├── WorkerManager (ICharacterManager) ── pool + spawn de aldeanos, eventos OnWorkerListUpdate
   │       └── cada aldeano = GameObject con: AI (cerebro FSM) + Character (stats/movimiento)
   │                                            + CharacterResources + CharacterItems + CharacterAudio
   ├── EnemyManager (ICharacterManager) ── pool de wolf/chupacabra/spider, corutina generateMonsters
   │       └── cada enemigo = EnemyAI (misma interfaz AIInterface que el aldeano)
   ├── ResourceManager ── stock global del poblado (madera, comida, hierro...)
   ├── JobManager ── tabla estática JobData[18] (requisitos de cada oficio)
   ├── TradeManager ── ciudades descubiertas por exploradores
   └── DungeonManager (ICharacterManager) ── mini-raid en mazmorra con guerreros
```

**No hay un "AI central"**: cada personaje es un componente Unity autocontenido (`AI`/`EnemyAI` implementan `AIInterface`) y los managers solo hacen spawn/pool/notificaciones. La inteligencia está distribuida en **41 acciones** (patrón State) y **corutinas**.

### Interfaces clave (contratos del engine)

`AIInterface` (dump.cs L136727-136769) — lo que implementan aldeano Y monstruo (polimorfismo total):
```
OnSpawn(manager, hunger, isInDungeon, leftMaxX, rightMaxX)
TakeDamage(int) · OnStateExit() · IsAlive() · ProcessStarted(state, duration)
ProcessEnded(state) · GetAllTargets() · RecieveCommand(action, target)
GetHealth() · GetMaxHealth() · AddHealth(int) · ResetHealth() · OnIdle()
```

`ICharacterManager` (dump.cs L142919-142955) — lo que implementan WorkerManager, EnemyManager, GameController y DungeonManager (el mundo se puede SWAPEAR: la mazmorra es otro manager):
```
OnActorDeath(go) · GetPlayerPosition() · ShowMessage(msg) · CanAttack()/CannotAttack()
ResetActions() · TaskStarted(action, time, ai) · TaskFinished(action, ai)
GetLeftMostXPoint()/GetRightMostXPoint() · GetAllWorkers()
```

## 3. El reloj día/noche — DayNightController (dump.cs L140551)

- Fases: `enum DayPhase { Night=0, Dawn=1, Day=2, Dusk=3 }` (dump.cs L140540).
- **Cada fase dura exactamente el 25% del ciclo** — `Start()` RVA 0xC7ED0:
```
quarterDay = dayCycleLength * 0.25f;   // 0xC7ED4: fmul s0, 0.25
dawnTime = 0; dayTime = quarterDay; duskTime = 2*quarterDay; nightTime = 3*quarterDay;
```
- `Update()` RVA 0xC7F04: compara `currentCycleTime` contra cada umbral CON guard de fase previa (Night→Dawn→Day→Dusk→Night) y llama `SetNight/SetDusk/SetDay/SetDawn`; luego `UpdateWorldTime()`, `updateRotation()` (sol), `updateSkycolor()`; al final `currentCycleTime = fmod(currentCycleTime + deltaTime, dayCycleLength)` (0xC7FD8).
- `dayCycleLength`, `hoursPerDay` (24) y `dawnTimeOffset` son campos serializados de escena (no están en el binario).
- Los handlers Set* notifican a todos los subscriptores → así reaccionan AI, EnemyManager, WorkerManager, GameController, EnemyAI a la vez.

## 4. Managers = POOLS de objetos (no hacen lógica de decisión)

`WorkerManager` (dump.cs L148721): `liveActorsList`, `deadActorsList`, `recycledActorsStack`, `recycledBonesStack`, `bonesList` — **el aldeano muerto se recicla, no se destruye**. Spawn de nuevos wanderers solo entre `startSpawning`/`stopSpawning` (campos DayPhase serializados) con delay aleatorio `Random.Range(minSpawnDelay, maxSpawnDelay)`.

`EnemyManager` (dump.cs L141113): 3 stacks de reciclaje — `recycledWolfStack`, `recycledChupacabraStack`, `recycledSpiderStack`. `spawnTonight` (EnemyType) decide qué sale. `spawn()` RVA 0xD4F0C: pop del stack si hay ≥1, si no `Instantiate` del prefab (wolf 0x80 / chupacabra 0x88 / spider 0x90) en `spawnPoint.position`, push a `liveActorsList`, y `OnSpawn(this, spawnPos, leftEdge.position)` (tail call a 0xD0868).

`EnemyType` (dump.cs L141103): `Wolf=0, Chupacabra=1, Spider=2`.

## 5. Persistencia — SaveData (dump.cs L148355)

```
gameDays, isHardCore, lastPlayed
isBuilt[17]            (Building enum: Bonfire=0 ... RestoreTemple=17)
resourceQuantity[], hasResourceBeenDiscovered[], itemQuantity[], hasItemBeenDiscovered[]
taskButtonAvailable[], isUIOptionUnlocked[]
dayExplorerReturnsList (List<int> — días en que vuelve cada explorador)
workerSaveData (List<WorkerData>) — cada aldeano serializado
capturedAreas[], discoveredCities (List<CityData>)
titanSwordUpgradeLevel, titanArmorUpgradeLevel
workersDied, numberOfTheives, strangersHelped, numberOfInsaneWorkers,
wolvesKilled, chupacabraKilled, spidersKilled, dungonesCleared   // métricas de final de partida
```
`WorkerData` (dump.cs L148314): mName, mJob, mHunger, mEnergy, mTrait, xPos/yPos, hasSlotItems[], slotItems[], mHatIndex/mBodyIndex/mShoulderIndex (apariencia). `CityData` (L148338): cityName, buy, buyQuantity, sell, sellQuantity.

## 6. Audio/tweening

- FMOD: `CharacterAudio.PlayHitSound/PlayAttackSound/StartWalkSound/StopWalkSound` (RVAs 0xC31C0/0xC327C/0xC31BC/0xC31C0, llamados desde `AI::TakeDamage` 0xB0B84 y `ActionAttack` 0xA1CA4).
- DOTween para el barco del explorador: `DOMoveX(shipDest.x, <dur 0x12FCCB8>, ease)`, `SetEase`, `TweenCallback` en `WorkerManager::TaskStarted` 0x10FD6C.

## 7. Cómo se hizo este análisis (pipeline reproducible)

1. `dump.cs` + `script.json` de Il2CppDumper sobre el IPA (metadata sin cifrar, dump directo).
2. Desensamblado dirigido: `disasm2.py 1 <Método|RVA> [n]` (capstone ARM64, anota `bl` con nombres de script.json; RVA == file offset en este Mach-O).
3. Extracción de clases completas: `extract_class.py dump.cs <Clase>`.
4. Corutinas: el dump.cs incluye las clases `<Nombre>c__IteratorN` con TODOS los campos locales y su `MoveNext()` — se desensambla el `MoveNext` y se reconstruye la máquina de estados.
5. Constantes float en lit pools: `adrp x8, ...; ldr s0, [x8, #off]` → leer 4 bytes en ese file offset del binario.
