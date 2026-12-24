# ARQUITECTURA — Final Outpost (v2.3.39 free)

## 1. Vista general

Unity 2022.3 IL2CPP, 2D pixel-art (URP), ARM32. Un solo Assembly-CSharp de juego (~880 clases propias)
+ librerías: A* Pathfinding Project, StateMachineLibrary propia, Realm (persistencia), Addressables
(contenido), Unity Localization, CloudOnce (achievements), Unity Purchasing/IAP, Google Play Games.

Organización de namespaces del juego (de dump.cs / DummyDll):
```
(sin namespace)      ← núcleo: Zombie, Citizen+subclases, Manager, Model, *ConfigSO, StateMachine tests
Game.UI.Components   75 clases (UI)
Game.Utilities       32 (ListTools: Shuffle/MaxBy usados por la IA)
Game.UI.Menus        24 · Game.Tips 9+17 · Map 11 · Game.Demo 11 (edición free)
Game.Classes         2 (KniferZombieAssignmentProcessor, CompleteCaravan)
Game.Classes.Environment 7 · Game.Behaviours 1 (DrivingBehaviour — camiones del trader)
Game.Services 4 · Game.Input 9 · ScriptableObjects.* (configs)
```

## 2. Patrón dominante: Manager (Singleton) + Model (Realm) + ConfigSO

Cada sistema sigue el trío:

| Sistema | Manager (escena) | Model (persistencia Realm) | Config (ScriptableObject) |
|---|---|---|---|
| Zombies | `ZombieManager : Singleton` | `ZombieModel`, `ZombieGroupModel`, `ZombieManagerModel` | `ZombieTypeSO`, `ZombieNightTypeSO`, `ZombieSystemConfigSO`, `CycleConfigSO` |
| Ciudadanos | `CitizenManager` | `CitizenModel` (con `JobModel`→`JobStepModel`) | `CitizensConfigSO`, `JobRolesConfigSO`, `SniperConfigSO` |
| Edificios | `BuildingsManager` | `BuildingModel` (+`TurretModel`) | `BuildingPrefabs`, `*Level` (Farm/Forge/Mine/Turret/Wall/Tower...) |
| Recursos | — | `ResourceStructModel` | `ResourcesConfigSO` |
| Skills | `SkillSystemManager` | `SkillSystemManagerModel` | `SkillBranchesConfigSO`, `SkillsConfigSO` |
| Estadísticas | `OutpostStats` (static) | diccionarios | `StatsConfigSO` |

- Los **Manager** son MonoBehaviours con eventos C# (`OnZombieKilledEvent`, `OnCompletedHordeNight`, `OnAnyWallUpgrade`...) — el bus de eventos es estático por clase (cadenas de add/remove generadas por compiler).
- Los **Model** son RealmObjects con atributos `[WovenProperty]/[Preserve]/[DoNotNotify]` — el savegame serializa posición, trabajo, pasos, inventario en mano y estado de cada NPC.
- Los **ConfigSO** viven en bundles Addressables con nombre (`essentials_assets_data_*.bundle`) — separación total de datos y código (hotfix de balance sin tocar el binario).

## 3. Edificios como proveedores de trabajo (patrón IJobLocation)

```
Building (abstract, con BuildingLevel[] por niveles)
  ├─ Farm : Building, IJobLocation, IDisplayJobRole     (Farmer)
  ├─ Forge : Building, IJobLocation                     (Blacksmith)
  ├─ Mine : Building, IJobLocation                      (Miner)
  ├─ Wall : Building, IJobLocation                      (Worker + KnifeFighters + Turrets)
  ├─ Turret : Building, IDisplayJobRole                 (Guard)
  └─ House/SleepBuilding/RadioTower/Tower...
```
`IJobLocation`: `HasJobVacancy(citizen) / CreateJob / LoadJob / OnKillJob / OnStartStep / OnFinishStep / CitizenHasFinishedJob`. Cada edificio genera sus `Job` con pasos (posiciones + ms) — p.ej. Mine tiene `entryPosition/outsidePosition/insidePosition/insidePosition2` serializadas y `GetLoopedJobSteps()`. La clase `Job` guarda el progreso (paso/loop/tiempo) y es persistible vía `JobModel`.

## 4. Núcleo de simulación temporal

- `TimeController` (horas/día/noche: `get_CurrentDayHour`, `get_IsNight`, `PreviousNight`, `DayHour.GetHoursUntil`) — los Managers se enganchan por hora (`HourlyZombieManagerFunction`).
- Clima: modificadores de granja (Rain/Drought/Winter), rayos (`LightningStrikeArea` + `RadioTower.RollToInterceptLightningStrike`), renderizado de invierno (`WinterRenderer`, `WinterRendererController`).
- Caravanas de tradeo: `CompleteCaravan`, `TraderTruckSpot`, `CaravanExitSpot`, `DrivingBehaviour.DriveTo(from,to,speed,...)` con `TradePeriod`/`TradingAndPrestigeConfigSO`.
- Skill tree alimentado por matar zombies: `SkillSystemManager.AwardSkillPoints` (hordas dan skills: `SkillBranchesConfigSO.GetSkillsToAwardForHorde`).

## 5. Mapa de datos estáticos de balance (todo en Addressables)

```
raw/assets/aa/Android/
  essentials_assets_data_zombiesystemconfig_*.bundle   → ZombieSystemConfigSO (progresión 34 ciclos)
  ..._data_citizensconfig / jobrolesconfig / sniperconfig / noiseconfig / walltowerconfig
  ..._data_skills / skillbasevalues / skillbranchesconfig / farmingconfig / resourcesconfig / statsconfig
  ..._data_buildinfo / miscicons / soundscontainer / localesettings
  edition-free_assets_all_*.bundle                     → sprites/escenas de la edición free
```

## 6. Flujo de datos de la IA (quién lee qué)

```
ZombieSystemConfigSO (progresión global)  ─┐
CycleConfigSO (noches por nº de muros)     ─┤→ ZombieManager.HourlyZombieManagerFunction
ZombieNightTypeSO (composición ×ratio ×hora)─┤     └→ ZombieGroup.SpawnPoolZombie(type, spawnInfo)
ZombieTypeSO (stats por tipo)              ─┘          └→ Zombie.InitialiseZombie(cfg, spawnInfo, grupo)
                                                          └→ corrutinas (wander/alert/retreat/damage-wall)
NoiseTypeSO (radios/chance) ─→ NoiseEffects.CreateNoise ─→ Zombie.ExposeZombieToNoise ─→ NoiseTracker
TurretLevel.zombiePriority + AccuracyOverDistance ─→ Turret.CalculateZombiePriority ─→ MaxBy
SniperConfigSO.ZombiePriority ─→ Sniper.CalculateDesirability ─→ Shuffle+MaxBy
```

## 7. Observaciones de ingeniería (aprendible para juegos propios)

1. **Dos motores de IA según la unidad:** enemigos baratos sin pathfinding (steering geométrico + regiones), aliados caros con A* real. Escalabilidad: puedes tener 300 zombies + 30 ciudadanos.
2. **El balance en ScriptableObjects + Addressables** permite retuning sin release. Los ratios "zombies/hora" y ventanas horarias hacen el tuning de oleadas legible.
3. **FSM minimalista reutilizable** (StateMachineLibrary: 2 clases) en vez de Behaviour Trees — suficiente para 7 roles.
4. **Utilidades de IA compartidas** (`Game.Utilities.ListTools.Shuffle/MaxBy`) — selección de objetivo = filtro + shuffle + MaxBy(puntuación). Con histéresis para no cambiar de objetivo constantemente (turrets).
5. **Eventos estáticos por clase** (OnAnyWallUpgrade...) como bus global — desacopla UI de simulación.
6. **Persistencia Realm** con Models espejo de las entidades runtime — el estado completo de cada NPC (incluso el paso del job y los recursos que lleva en la mano) sobrevive a un cierre de app.
7. **Dificultad adaptativa por construcción, no por tiempo:** nº de zombies escala con muros construidos (0.15/muro) y la elección de "tipo de noche" por umbral de muros (0+…170+).
8. **Diseño por "descubrimiento":** zombies deambulan con bias bajo; el ruido de tus armas los alerta (Runner sensibilidad 0.45) — el jugador genera su propia horda.
