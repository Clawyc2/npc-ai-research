# NPC_AI — Análisis de la IA de NPCs de Final Outpost (v2.3.39 free)

> Todo lo documentado aquí proviene de: `decompiled/il2cpp/dump.cs` (firmas/campos con RVAs),
> desensamblado real de `libil2cpp.so` (`scripts/disasm/*.asm`, ARM) y configs serializados
> extraídos de los bundles Addressables (`assets/configs/*.json`). Nada inventado; cada cifra
> tiene fuente citada.

## 1. Reparto de responsabilidades

Hay DOS familias de NPC con arquitecturas distintas:

| Familia | Unidades | Enfoque |
|---|---|---|
| **Zombies** (enemigos) | Normal, Runner, Curious, Big, Armour (+ variantes BloodMoon) | Corrutinas simples, steering propio SIN pathfinding, dirigidos por "regiones" |
| **Ciudadanos** (aliados) | Worker, Guard, Sniper, KnifeFighter, Farmer, Lumberjack, Hunter, Miner, Blacksmith, Digger, Resident | FSM + **A* Pathfinding** (AIPath del Astar Pathfinding Project) + sistema de Jobs por pasos |

Los zombies NO usan A*: se mueven por vectores y geometría de muros (intersección recta-zombie). Los ciudadanos SÍ: `CitizenNavigation : AIPath` (`dump.cs` TypeDefIndex 5018) con `GoToPosition/GoPathfindingToPosition/GoDirectToPosition/LerpToPosition`.

## 2. IA de ZOMBIES — FSM por corrutinas

`class Zombie : MonoBehaviour` (dump.cs 579512, TypeDefIndex 5151). Estados = 4 corrutinas:

```
StartZombieBehaviour → StartWanderingBehaviour
  ├─ WanderRoutine()        deambular (velocidad/dirección aleatorias, ChanceToStop)
  ├─ AlertedRoutine()       alarmado (persigue objetivo/ruido)
  ├─ RetreatRoutine()       retirada (RetreatSpeed)
  └─ DamageWallRoutine()    atacando muro (WallDmgPerSecond)
```

Campos de estado clave: `alertedInfo (AlertedTarget)`, `NoiseTracker`, `BeingSniped`, `IsDamagingWall`, `IsRetreating`, `CurrentHealth`, `InitialWanderPos`, `CurrentMoveVector/TargetMoveVector`.

Métodos de comportamiento (con RVA real en dump.cs):
- `ExposeZombieToNoise(NoiseData)` (RVA 0x16C0E28) → delega en `NoiseTracker.HearNoise` (verificado en `scripts/disasm/Zombie.ExposeZombieToNoise.asm`: única llamada es `NoiseTracker$$HearNoise`).
- `GoToNoise(dir, out nextVectorTime)` — se dirige hacia el origen del ruido.
- `GenerateNewWanderDirectionOrStop(bias, out nextVectorTime)` (RVA 0x16C1174) — el desensamblado (`scripts/disasm/Zombie.GenerateNewWanderDirectionOrStop.asm`) muestra: aleatorización de dirección, **suma de vector bias** (`vadd`), **normalización** (`vsqrt`+`vdiv`), y cálculo de distancia a posición inicial.
- `MoveAlongWallToTryGetSuccessfulAttackPos` / `TryGetAttackPositionOnWall` / `WalkToWall` — al llegar a un muro busca posición de ataque caminando por el muro.
- `MoveZombieTowardsMainRegion(dir)`, `NaturallyDespawnZombie()`, `KillZombie(byPlayer, inflicter)`, `DamageZombie(baseDamage, armourPiercing)` (RVA 0x16C0B00 → llama `DrawDamagePopup`, `KillZombie`, `VisualDamageCoroutine`).

### 2.1 Stats reales por tipo (assets/configs/ZombieTypeSO.json)

| Tipo | HP | Armadura | Veloc. | DPS muro | Pausa | bias alerta | mult. atraído | retirada | Sensib. ruido | Sigue ruido |
|---|---|---|---|---|---|---|---|---|---|---|
| Normal | 10 | 0 | 0.04 | 1 | 0.2 (3-8s) | 0.15 | 1.1 | 0.10 | 0 | 2-4s |
| Runner | 35 | 0 | **0.08** | 2 | 0.2 (2-4s) | 0.10 | **1.6** | 0.10 | **0.45** | 5s fija |
| Curious | 30 | 0 | 0.06 | 1 | 0.1 (1-3s) | **0.80** | 1.1 | 0.12 | 0.10 | 5-8s |
| Big | 100 | 0 | 0.04 | 3 | 0.2 (3-8s) | 0.25 | 1.1 | 0.08 | 0 | 2-4s |
| Armour | 100 | **3** | 0.03 | **5** | 0.2 (3-8s) | 0.25 | 1.0 | 0.08 | 0 | 5-8s |
| *_BloodMoon | = base | = | = | = | = | **0.75-1.30** | = | = | 0-0.15 | = |

**Lectura de diseño:** las variantes BloodMoon NO son más fuertes — solo suben `ToAlertRegionBias` (0.15→0.75 en Normal) para que vayan directas a la base en vez de deambular. Runner = el " always-attracted" (AlwaysAttracted=true, sensibilidad 0.45) que castiga el ruido. Armour es el tanque lento anti-ametralladoras (armadura 3 resta daño plano; `DamageZombie(baseDamage, armourPiercing)`).

### 2.2 Sistema de RUIDO (el corazón de la IA)

`NoiseEffects.CreateNoise(entity, pos, noiseConfig, dirOffset)` (estático, dump.cs 11594):
1. Crea `NoiseData` con radio animado por `RadiusTimeCurve` (el círculo visible en el juego).
2. Tras `AlertAtSeconds` (corrutina `AlertAfterSeconds`) aplica el ruido: `ApplyNoiseToZombies(noiseInfo)`.
3. Cada zombie lo oye vía `Zombie.ExposeZNoise` → `NoiseTracker.HearNoise(noiseData, zombieConfig)`.

`NoiseTracker` (dump.cs 5978): guarda `AttractedInfo` (origen+expiración), evento `OnAttractionExpired`, respeta `ZombieTypeSO.NoiseAttractionBehaviour` (0=siempre atraído por ruido más nuevo, 1=ignorar nuevos si ya atraído) y `NoiseSensitivity` [Range -1..1] que pondera la probabilidad de atraerse. El atractor dura `ZombieFollowNoiseForSeconds` (rango por tipo).

Configs reales (assets/configs/NoiseTypeSO.json):
| Ruido | Radio medio | Duración | AlertAt | Desviación radio | Chance atraer |
|---|---|---|---|---|---|
| Runner (gritos) | 0.1 | 1s | 0.5s | 25% | **1.0** |
| Sniper | 2.5 | 1s | 0.5s | 33% | 0 (via SkillVariable) |
| Crossbow | 0.7 | 1s | 0.5s | 10% | 0 (via SkillVariable) |
| MG (turret) | 0.8 | 1s | 0.5s | 1% | 0 (via SkillVariable) |
| Knifer | 0.5 | 1s | 0.5s | 33% | 0 |

`NoiseTypeSO` tiene `ChanceToAttractVariable` ([SkillVariable]) — el árbol de habilidades puede modificar la atracción de cada arma. El disparo del sniper es el MÁS ruidoso (2.5) — por eso snipers lejanos atraen hordas.

### 2.3 Regiones y grupos (ZombieRegions, dump.cs 6649)
Rects serializados: `alertRegion`, `attractedRecognitionRegion`, `zombieMaxMainRegion/zombieMinMainRegion`, `zombieSpawnBoundary`. Funciones: `IsInAlertRegion(pos, out biasDir)`, `IsInAttractedRecognitionRegion`, `TryGetWallToAttackInAlertRegion`, `NeedsToChangeZombieGroup` (8 checks Left/Right/TopLeft/...), `GetSpawnPositionOppositeWall(wallLoc, radius, distOverHour, widthMult)`, `IsZombieOutsideSpawnBoundary` → despawn natural.

**ZombieManager** (Singleton, dump.cs TypeDefIndex 5307): diccionario `WallLocation → ZombieGroup`; `HourlyZombieManagerFunction()` cada hora de noche llama `SpawnPoolZombies(hoursThroughNight)` (RVA 0x1719DBC, 467 instrucciones desensambladas). Flujo verificado por llamadas: `GenerateNightInstructions(cycle, cycleNight)` → filtra/encola tipos por `WithinHours` (cada tipo solo spawnea en ciertas horas de la noche) → `SpawnZombiesOfType` por grupo de muro. La noche de horda otorga puntos de skill: `SkillBranchesConfigSO.GetSkillsToAwardForHorde` + `SkillSystemManager.AwardSkillPoints` (verificado en `ZombieManager.HourlyZombieManagerFunction.asm`).

### 2.4 Sistema de oleadas (assets/configs/ZombieSystemConfigSO.json + CycleConfigSO.json)
- `ZOMBIE_CYCLE_LENGTH = 5` (const en dump.cs): ciclo = 4 noches normales + BloodMoon.
- `MinAlertEntryAngle = 45°`, `ZombieCountMultiplierPerWall = 0.15` (+15% zombies por muro construido), `AdditionalZombiesPerLoop = 8`.
- **Progression: 34 ciclos** + 1 looped (tras el ciclo 34 se repite el último con +8 zombies/bucle). Conteos por noche (ciclo → N1/N2/N3/N4/BloodMoon):
  - C1: 10/13/16/19/**32** · C2: 13/20/24/28/**45** · C3: 23/27/32/37/**59** · C4: 36/42/48/54/**77** · C6: 49/54/59/64/**90** · C7: 69/77/84/92/**125** · C8: 84/92/100/108/**140** …
- **Elección de noche según tamaño de la base** (CycleConfigSO "N+"): 0+, 5+, 10+, 20+, 25+, 50+, 55+, 60+, 85+, 95+, 125+, 140+, 155+, 170+ — cada una define `PossibleNights` por noche del ciclo (BloodMoon elige entre 4 variantes en 95+).
- **ZombieNightTypeSO (22 noches, assets/configs/ZombieNightTypeSO.json)**: cada noche define composición tipo × ratio (zombies/hora) × ventana horaria. Ejemplos reales:
  - `0+Normal`: Normal 1.0/h (horas 1-4)
  - `20+Horde`: **Curious 5.0/h** (1-6h) + Big 1.0/h (2-6h)
  - `95+Horde_Runner`: Runner 4.0/h (3-7h) + Curious 1.0 + Big 0.8 + Armour 0.25
  - `155+Normal`: Normal 1.55 + Curious 1.0 + Big 0.7 + Runner 0.25 (3-7h) + Armour 0.125

**Lectura de diseño:** la curva de dificultad NO depende solo del día — depende de cuánto CONSTRUYES (muros). Construir más base = más zombies (0.15/muro). El "terror" de las hordas se compone: Curious masivo como carne de cañón que descubre la base (bias 0.8), Runner como amenaza anti-ruido en horas 3-7, Armour como rompe-muros.

## 3. IA de CIUDADANOS (aliados)

### 3.1 Base común `Citizen` (abstract, dump.cs 576640)
- Constantes: `CHARACTER_RADIUS = 0.022`, `JOB_MOVE_SPEED = 0.1`.
- `JobRole` serializado; componentes: `ResidentBehaviour` (dormir) + `CitizenNavigation` (AIPath).
- Ciclo de vida: `Initialisation → Work()/GoToSleep(SleepToken) → FinishJob → Kill/Emigrate/Unassign (LethalEventInfo)`.
- Sistema de **Jobs por pasos**: `Job` (dump.cs 4835) = lista de `Tuple<Vector2, int>[]` (posición + ms por paso), con `refreshStepsCallback` (regenera pasos al subir nivel), `LoopNum`, `StepsCompleted`. Los edificios implementan `IJobLocation` (HasJobVacancy/CreateJob/LoadJob/OnStartStep/OnFinishStep).
- Persistencia total en Realm: `CitizenModel` (posición, trabajo actual con pasos, recursos que carga —scrap/wood/meat—, `isUpLadder`, `isReturningHome`, `citizenState`).

### 3.2 Guard + torretas — FSM de librería propia
`ExabyteGames.StateMachineLibrary`: `StateMachine<TStateMachine, TData>` con estados-clase (`OnEnter/UpdateState/OnExit`), `queuedState` y `ChangeToState<T>()`.

`GuardBehaviour : StateMachine<GuardBehaviour, GuardData>` con 6 estados (dump.cs 573400+):
```
GoingHome_Ground → GoingToLadder_Ground → ClimbingLadder → DescendingLadder
                                     → GoingToPos_Platform → GoingToLadder_Platform
```
El guard hace matching de torreta (`TryAssignTurretIfDoesntHaveOne`), sube a la plataforma y opera la torreta. Las torretas tienen guardas asignadas que las recargan.

### 3.3 Torretas — selección de objetivo (FÓRMULA EXTRAÍDA DEL ENSAMBLADO)
`Turret.TryGetZombieTarget` (RVA 0x160D984, desensamblado): candidatos = `GetAllZombiesInWallGroup(muro propio + muro pequeño adyacente si también es pequeño)` → `Concat → ToList` → filtros Where (rango) → **`MaxBy(priority)`** (util `Game.Utilities.ListTools`).

`Turret.CalculateZombiePriority(turretCfg, z, dist, angularDist)` — reconstruida desde `scripts/disasm/Turret.CalculateZombiePriority.asm` (RVA 0x160E998) con literales del pool:

```csharp
float CalculateZombiePriority(TurretLevel cfg, Zombie z, float dist, float angularDist) {
    // stateMult: 0.5 si el zombie está atraído-por-ruido-en-región o alertado; si no 0.1
    float stateMult = z.IsAttractedToNoiseAndInAttractionRegion ? 0.5f
                    : (z.IsAlerted ? 0.5f : 0.1f);
    // prioridad por tipo: diccionario cfg.ZombiePriority[TypeNameID].Priority(z.IsDamagingWall)
    // (comprobado: el byte en offset 0x45 del Zombie = IsDamagingWall)
    float typePriority = cfg.ZombiePriority.TryGetValue(z.ZombieConfig.TypeNameID, out var item)
                       ? item.Priority(z.IsDamagingWall) : 0f;
    float accuracy = cfg.AccuracyOverDistance.Evaluate(dist);   // curva por nivel de torreta
    return 3f * accuracy * accuracy        // peso máximo 3
         + stateMult * typePriority        // 0.1-0.5 × prioridad de tipo
         - angularDist / 180f;             // penalización por ángulo de giro (máx −1)
}
```

**Verificación v2 (re-auditada línea a línea): la fórmula es CORRECTA — sin error de signo.** El punto trampa: la operación final es `vadd` (`0x0160EB08: vadd.f32 s0, s2, s0`), NO una resta; el signo negativo lo aporta el **literal −180.0f del pool** (palabra `0xC3340000` en 0x160EB24, cargada por `0x0160EAEC: vldr s0, [pc, #0x30]` = 0x0160EAEC+8+0x30 → 0x160EB24). La secuencia exacta:
```
0x0160EAF4:  vmov.f32 s4, #3.0           ; s4 = 3.0
0x0160EAF8:  vmul.f32 s2, s2, s2         ; accuracy²
0x0160EAFC:  vdiv.f32 s0, s20, s0        ; angularDist / (−180.0)
0x0160EB00:  vmul.f32 s2, s2, s4         ; 3·accuracy²
0x0160EB04:  vmla.f32 s2, s16, s18       ; + stateMult·typePriority
0x0160EB08:  vadd.f32 s0, s2, s0         ; + angularDist/(−180)  ≡  − angularDist/180
```
Los demás literales del pool también verificados: `0.1f` (0x3DCCCCCD @ 0x160EB1C, stateMult base), `0.0f` (@ 0x160EB20, prioridad si el tipo no está en el diccionario). El `stateMult` (0.5/0.5/0.1) y el `TryGetValue→Priority(z.IsDamagingWall)` coinciden con lo documentado.

**TryGetZombieTarget (RVA 0x160D984) — verificado con el mismo método, ampliado:** también consulta `FireModeManager.Instance.CurrentTurretFireMode` (enum `Halted=0 / AlertedTargetsOnly=1 / FreeFire=2`, campo 0x18 leído en `0x0160DE1C`):
- `Halted` → guarda null y devuelve false (`0x0160DE28: mov r1,#0` → `0x0160E1D8`).
- `AlertedTargetsOnly` → rama `0x160DFA4` con un `Where` EXTRA: `z.IsAlerted || z.IsAttractedToNoiseAndInAttractionRegion` (lambda `b__64_4`, RVA 0x160F65C).
- `FreeFire` → rama directa (`0x0160DE2C: cmp r0,#2`).

En ambas ramas: candidatos = `GetAllZombiesInWallGroup(muro propio + muro pequeño adyacente si también es pequeño)` → `Concat → ToList` → `Select(Zombie→ZombieDistanceInfo)` → `Where(dist ≤ maxRange)` → `Select(→Turret.ZombieTarget)` → **`MaxBy(z.Priority)`** (lambda `b__64_3`/`b__64_8`, RVA 0x160F640/0x160F6B8: `return z.Priority`, campo 0xC). `Turret.ZombieTarget..ctor` (RVA 0x160F524) llama a `CalculateZombiePriority` (bl verificado en `0x0160F570`) y guarda el resultado en `Priority` (0xC). **maxRange real = tiempo de la ÚLTIMA key de la curva AccuracyOverDistance** (`0x0160DB28-0x0160DB88`: lee `keys` del curve y su último `time`) — el alcance de adquisición es el dominio de la curva de precisión.

**Lectura de diseño:** la torreta dispara a lo que puede acertar (accuracy² domina), prioriza zombies atacando muros y zombies ya "activados" (×5 de peso entre dormido y alertado), y evita girar 180° (penalización lineal hasta −1). Solo vigila SU muro (+adyacente si muros pequeños) — obliga a repartir torretas.

Ciclo de torreta: `ReloadRoutine → SearchRoutine (idle: rotaciones aleatorias TimeBetweenIdleSearchNewLookRotation, IdleSearchChanceToStopLook, IdleSearchRange ≤180°) → AimAndShootRoutine → Shoot(dist)` con `SecondsBetweenShots`, `NumberOfShotsPerReload`, recarga consume recurso (`ReloadResourceToConsume`), y `TryGetZombieTargetIfSufficientlyGreaterPriority` para cambiar de objetivo solo si el nuevo es "suficientemente mayor" (histéresis anti-thrashing).

### 3.4 Snipers — FSM tabla de transiciones + desirability
`Sniper : Citizen` con FSM de tabla (`Dictionary<StateTransition, State>`) y estados:
```
GOING_HOME · GOING_TO_POS · UP_LADDER_GOING_TO_POS · UP_LADDER_IN_POS · UP_LADDER_GOING_HOME
Comandos: GO_HOME · GO_TO_POS · REACH_POS · REACH_TOP_OF_LADDER
```
Sube/baja la torre por escalera (PathfindToLadderBottom → LerpToLadderTop → ClimbLadder), laser sight con opacidad, AimAndFireRoutine (AimTime → Shoot), `secondsThroughReload`, `AlertZombieNoLongerTargeting`.

**Selección de objetivo** (`TryGetZombieTarget`, RVA 0x1627540, desensamblado): primero consulta el **modo de fuego** del jugador — `FireModeManager.Instance.CurrentSniperFireMode` (enum `Halted=0 / StrongTargetsOnly=1 / FreeFire=2`, dump.cs 602874; campo 0x1C leído en `0x01627644`):
- `Halted` → devuelve null (`0x01627650: mov r1,#0` + salto a `0x016278B0`, out zombie = null → false).
- `StrongTargetsOnly` → `Where(<>9__61_2)` (slot estático +8, `0x016277C4`): `(z.ZombieConfig.Health > 99 || z.ZombieConfig.Armour >= 1) && !z.BeingSniped && (z.IsAlerted || z.IsAttractedToNoiseAndInAttractionRegion)` (`0x01628628: cmp r0,#0x63` + `0x01628644: cmp r0,#1`). Con las configs reales esto deja **solo Big y Armour**.
- `FreeFire` → `Where(<>9__61_1)` (slot +4, `0x016276DC`): `!z.BeingSniped && (z.IsAlerted || z.IsAttractedToNoiseAndInAttractionRegion)` (`0x016285C0`).

Después: `ZombieManager.GetAllZombies() → Where(filtro de modo) → ListTools.Shuffle() → MaxBy(CalculateDesirability)`. Nótese que **ni en FreeFire se dispara a cualquier zombie**: solo a los "activados" (alertados o atraídos por ruido en región) que ningún otro sniper esté abatiendo (`BeingSniped`).

`CalculateDesirability(z)` (local func, RVA 0x16281E4, desensamblado). **CORREGIDO (v2)** — la versión anterior tenía el signo del ajuste de muro INVERTIDO; el ensamblador penaliza el muro DISTINTO, no el mismo:

```csharp
float CalculateDesirability(Zombie z) {
    float p = SniperConfig.ZombiePriority.TryGetValue(z.ZombieConfig.TypeNameID, out var item)
            ? item.Priority(z.IsDamagingWall) * 2f   // 0x01628370: lsl r4, r0, #1
            : 0f;
    // Comparación "lifted" de Nullable<WallLocation>: cierta si NO hay último objetivo
    // o si el muro del zombie NO coincide con el del último objetivo.
    bool differentWall = z.Group.WallLocation != wallLocationOfLastZombie;
    return p - (differentWall ? 1f : 0f);   // −1 al CAMBIAR de sector, no al quedarse
}
```

Evidencia literal del ensamblador (cada línea de `scripts/disasm/Sniper_CalculateDesirability.asm`):
```
0x01628374:  ldr   r5, [r5, #0x3c]     ; r5 = z.Group (dump.cs: <Group>k__BackingField // 0x3C)
0x01628384:  ldr   r0, [r8, #0x80]     ; wallLocationOfLastZombie.Value (Nullable, dump.cs 0x7C/0x80)
0x01628388:  ldr   r1, [r5, #0x14]     ; z.Group.WallLocation (dump.cs: // 0x14)
0x0162838C:  ldrb  r2, [r8, #0x7c]     ; wallLocationOfLastZombie.HasValue
0x01628390:  subs  r0, r1, r0          ; resta lifted: Value vs Value
0x01628398:  movwne   r0, #1           ; (muro != último) → 1
0x0162839C:  lsr   r1, r1, #5          ; clz(HasValue)>>5 → 1 si NO hay último objetivo
0x016283A0:  orr   r0, r1, r0          ; penalización = distinto-muro O sin-último
0x016283A4:  sub   r0, r4, r0          ; desirability = 2×Priority − penalización
0x016283AC:  vcvt.f32.s32 s0, s0       ; a float
```
La clave del error anterior: la `sub final (0x016283A4)` RESTA la penalización, y esa penalización es 0 solo cuando `HasValue && WallLocation == último` — es decir, el sniper conserva el 2×Priority completo en SU muro y pierde 1 punto al apuntar a otro (o en su primer disparo, sin último objetivo).

Config real (assets/configs/SniperConfigSO.json): ReloadTime **2s**, ActionCooldown **1s**, AimTime **1s**. Prioridades: Armour 5/6, Big 4/5, Runner 4/3, Curious 2/1 (notAtWall/atWall).

**Lectura de diseño:** el sniper va a por tanques y Bigs (mata lo que las torretas no); el ×2 junto con la **penalización de −1 por cambiar de muro** (corregida: antes documentada al revés) hace que persista en su sector. El `Shuffle()` antes del MaxBy reparte snipers entre objetivos equivalentes.

### 3.5 KnifeFighters — FSM enum explícita + asignador central
`KnifeFighter.KnifeFighterState` (dump.cs 3951):
```
IDLE_AT_HOME=0 · IDLE_AT_WALL=1 · MOVING_TO_WALL=2 · MOVING_TO_ZOMBIE=3
ATTACKING_ZOMBIE_AT_WALL=4 · GOING_HOME=5 · MOVING_TO_ZOMBIE_AT_WALL=6
```
`KNIFE_PERIOD = 1.5s` entre puñaladas; `DamageZombieCoroutine` con cooldown min/max (campos del iterador); `HitZombie(out zombieIsDead)`. Se "cuelga" del muro (`AttachToWall`) y el **muro** le asigna zombies vía `KniferZombieAssignmentProcessor` (dump.cs, namespace Game.Classes): clase con `Pair` y `PairSeparation` — resuelve el emparejamiento zombies↔knifeFighters minimizando separaciones (asignación tipo hungariano simplificado por muro). El muro mantiene `knifeFighterTarget` (cuántos KFs querer), `maxNumKFsToDistribute`, y redistribuye (`DetachRandomKnifeFighterToReserves`/`AttachRandomReserveKnifeFighter`).

### 3.6 Trabajadores de recursos — Jobs con pasos y entregas
Patrón común (Farmer/Lumberjack/Hunter/Miner/Blacksmith/Digger): `Work()` → navega con `CitizenNavigation.GoToPosition` → ejecuta `Job.NextStep(citizen)` (posición+tms) → acumulan carga (`woodHeld/meatHeld/scrapHeld`) → `LeaveForestAndDropOffWood/Meat` → `GoToDropOff*` → depósito (`GoToNearestDepot`). Hunter/Lumberjack usan `ForestFadeComponent` (se ocultan al entrar al bosque) y vuelven a casa al anochecer (`GoToSleep(SleepToken)`). La granja acumula trigo por segundo con modificadores (`FarmingConfig`, valores reales ahora extraídos en `assets/configs/FarmingConfig.json`: 0.2 trigo/granjero/s, lluvia ×1.5, sequía ×0.666, invierno ×0.55, cosecha cada 3 días a las 10:00, decae tras 6 h durante 18 h) — decaimiento si no cosechas.

### 3.7 Dormir y supervivencia
`ResidentBehaviour` (dump.cs 672): flags `sleepsWhenNight / sleepsWhenDayAndNotSafe / sleepsWhenDayAndSafe`, `IncludedInStaggerRelease` (despertar escalonado para no congelar el frame). Gestiona `SleepToken` (litera en `SleepBuilding`) con eventos OnWakeUp/OnGoToSleep/OnNoSleepPos — **sin cama → CitizenManager.LethalEventInfo → posible muerte ("starved outside")**. `CitizenManager` gestiona nacimientos (`BirthProgressInfo`) y eventos letales.

## Vida diaria: hambre, nacimientos y comercio

> Requisito de revisión: contenido REAL extraído (dump.cs + desensamblados + configs de los
> bundles). Todo lo de abajo tiene RVA/asm/config citado; lo que NO existe se dice explícitamente.

### El reloj: una hora = 15 s reales

`TimeController : Singleton<TimeController>` (dump.cs 586290 aprox.) mantiene `currentDay/currentHour` y expone `OnNewHour_BeforeTickOver / OnNewHour / OnNewHour_AfterTickOver`. Constantes reales de `GlobalVariables` (dump.cs 580992+):
- `HOUR_DURATION_MILLISECONDS = 15000` → 1 hora de juego = 15 s reales (día completo ≈ 6 min).
- `DAY_HOUR = 7`, `NIGHT_HOUR = 20`, `SAVE_HOUR = 20`, `ZOMBIE_RETREAT_HOUR = 6`.
- `GOD_MODE` (bool estático): cuando está activo, `CitizenManager.CalculateCitizensToFeed` devuelve una struct vacía (check en `0x016EE3C4-0x016EE3D0`) y `AccumulateDeficit` no ejecuta `StarveRandomCitizens` (`0x016EEA38-0x016EEA44`) — comida y hambruna desactivadas (flag de debug).

### Hambre: los ciudadanos comen cada hora (carne y trigo)

El driver horario es `CitizenManager.OnNewHour_BeforeTickOver` (RVA 0x16F20AC, desensamblado en `scripts/disasm/CitizenManager.OnNewHour_BeforeTickOver.asm`):
```
0x016F20B4:  bl  UpdateBirthProgress   ; nacimientos primero
0x016F20C0:  b   ConsumeFood           ; tail-call: después se come
```
`ConsumeFood` (RVA 0x16EE5C4, `CitizenManager.ConsumeFood.asm`) hace: `CalculateCitizensToFeed → FeedCitizens → AccumulateDeficit → (si población 0 y sin outsiders reclutables) GameOverByStarvation → RecalculateCitizensNotGoingToBeFed → evento OnConsumeFood`.

**¿Quién come?** `CalculateCitizensToFeed` (RVA 0x16EE2E0): `numAwake = CitizenCount − GetNumberOfSleepingCitizens()` — SOLO comen los despiertos. "Dormido" = `!citizen.ResidentBehaviour.ShouldBeAwake` (lambda `b__222_0`, RVA 0x16F39B4: `bl ResidentBehaviour$$get_ShouldBeAwake; eor r0, r0, #1`). Del inventario (`InventoryManager.resourceStock`, ResourceStruct: `meat` float @0x0, `wheat` float @0x4, leídos en `[inv+0x10]/[inv+0x14]`):
- **Carne**: alimenta a `meat / 0.1` ciudadanos → **1 carne = 10 ciudadanos** (`0x016EE42C: vdiv.f32 s18, s18, s20` con s20 = 0.1f literal).
- **Trigo**: alimenta a `wheat × 2` ciudadanos → **1 trigo = 2 ciudadanos** (`0x016EE4B8: vadd.f32 s16, s16, s16`).
- `CitizensToFeedWithMeat = Min(carnePosible, despiertos)`; `CitizensToFeedWithWheat = Min(trigoPosible, despiertos − carneAlimentados)` (dos `bl 0x15BC3AC` = Math.Min en `0x016EE544`/`0x016EE558`).

La struct `CitizensToFeedInfo` (ctor RVA 0x16F3434, desensamblado) computa el resto:
```
MeatToConsume  = CitizensToFeedWithMeat  × 0.1   // 0x016F346C: vmul con literal 0.1f
WheatToConsume = CitizensToFeedWithWheat × 0.5   // 0x016F3444: vmov.f32 s0, #0.5
TotalFed   = carne + trigo                       // 0x016F3440: add ip, r2, r1
TotalUnfed = TotalCitizensAwake − TotalFed       // 0x016F3450: sub
```
`FeedCitizens` (RVA 0x16EE738) gasta: `InventoryManager.UseResources(MEAT=0, carne×0.1)` (`mov r1,#0` + `bl UseResources` en `0x016EE7D8`, literal 0.1f en 0x16EE848) y `UseResources(WHEAT=1, trigo×0.5)` (`mov r1,#1`, `vmov.f32 s0,#0.5`, tail `b UseResources` en `0x016EE844`). Coincide con las constantes de `GlobalVariables`: **`CITIZEN_MEAT_CONSUMPTION = 0.1`, `CITIZEN_WHEAT_CONSUMPTION = 0.5`** (dump.cs 581046-581047). Con `HOUR_DURATION_MILLISECONDS = 15000`, un ciudadano despierto consume 1 carne cada 10 horas (o 1 trigo cada 2 horas).

**Hambruna y muerte por inanición** — `AccumulateDeficit` (RVA 0x16EE858, `CitizenManager.AccumulateDeficit.asm`) con `NumHoursBeforeStarvationBegins = 6` (const de CitizenManager):
- Si `TotalUnfed > 0`: durante las primeras 6 horas solo cuenta (`HoursNotAllFed++`, `cmp r0,#5; ble` en `0x016EE8B4`). A partir de la 7ª: `CitizenStarvationBuildup += Math.Max(TotalUnfed, 5)` (const `MINIMUM_DEFICIT_PER_HOUR = 5`; `bl 0x15BC3BC` = Math.Max en `0x016EE8E8` + `vadd` en `0x016EE8F4`).
- Si todos comieron: `HoursNotAllFed = 0` y el buildup **se recupera** restando `3 × CitizenCount / 50` (divisor **−50.0f**, palabra 0xC2480000 @ 0x16EEAFC) con clamp a 0 (`bl 0x2584A90` = Math.Max): se recupera un 6% de la población por hora.
- Cada hora: `killAmount = (int)(buildup / 50.0f)` (literal **+50.0f**, 0x42480000 @ 0x16EEB00, `vdiv` en `0x016EE9D4`). Si `killAmount ≥ 1` → `StarveRandomCitizens(killAmount)` y `buildup −= 50 × killAmount` (× −50.0f, `vmla` en `0x016EEA78`). Es el umbral `STARVATION_DEFICIT_KILL_THRESHOLD` (propiedad estática de GlobalVariables).
- `StarveRandomCitizens` (RVA 0x16EEB38): elige a las víctimas con `SelectRandomAwakeCitizenByDistribution` → distribución de jobs despiertos ponderada (`GetAwakeJobStarvationDistribution` + `STARVATION_CHOICE_WEIGHT`, dump.cs 582812) → `KillCitizen(citizen, new CitizenManager.StarvationInfo())` / `KillAnyUnassignedCitizen` (bls verificados en `0x016EECAC`/`0x016EED1C`). Notificación `CitizensDiedOfStarvation` (NotificationChannel = 1).
- `GameOverByStarvation()` (RVA 0x16EDFF8) se dispara desde `ConsumeFood` **solo si `CitizenCount ≤ 0` Y `OutsiderGatherArea.NumOutsidersRecruitable ≤ 0`** (`0x016EE688-0x016EE6F4`): sin ciudadanos ni reclutas posibles → fin de partida.

**Producción de comida (configs reales extraídas de los bundles):**
- Trigo — `assets/configs/FarmingConfig.json` (nuevo, extraído con `scripts/parse_daily_life_configs.py` sobre `raw/assets/aa`): **0.2 trigo/granjero/segundo**, lluvia ×1.5 (+50%), sequía ×0.666 (−33%), invierno ×0.55 (−45%), cosecha **cada 3 días a las 10:00** (`HarvestCycleDays=3, HarvestHour=10`), el trigo maduro decae tras 6 h sin cosechar durante 18 h (`HoursBeforeDecay=6, HoursOfDecay=18`). Uso verificado en `Farm.AccumulateWheatEverySecond` (RVA 0x1601BB4): `cfg[0x14] (AccumulationPerFarmerPerSecond) × granjeros`, luego `SeasonsController.IsWinter` (×0.55) y `WeatherController.CurrentWeatherType` (Raining=1 → ×1.5, Drought=3 → ×0.666; enum dump.cs 586560).
- Carne — cazadores: `Hunter` acumula `meatHeld` y hace `LeaveForestAndDropOffMeat → DropOffMeat` (sección 3.6). La carne NO tiene config de producción por hora: depende de la caza.

### Nacimientos: solo con comida en el inventario y aforo libre

`CitizenManager.UpdateBirthProgress` (RVA 0x16F16F8, `CitizenManager.UpdateBirthProgress.asm`) corre cada hora ANTES de comer:
1. `IsAtCapacity = (CitizenCount >= citizenCapacity)` (campo 0x48; `cmp r8, r5; movwge r0, #1` en `0x016F1814-0x016F1820`, guardado en `BirthProgressInfo.IsAtCapacity` 0x18).
2. `NoFood = (InventoryManager.meat + wheat <= 0)` (`vadd s16,s18` @ `0x016F1810` + `vcmp s16, #0; movwle` @ `0x016F1834`, campo 0x19).
3. **Si capacity o NoFood → el progreso de nacimiento SE REINICIA A 0** (`0x016F1884: str 0,[r5,#0x10]; str 0,[r5,#8]`) y se dispara `OnBirthProgressChange`. Sin comida o sin hueco no solo se pausa: se pierde lo acumulado.
4. Si no: `ProgressDelta = round(citizenBirthrateCurve.Evaluate(numAsleep))` — la **curva de natalidad** es un `AnimationCurve` serializado del CitizenManager (campo 0x44, `citizenBirthrateCurve`; `bl 0x2583BAC` = `Evaluate` con r0=[this+0x44] en `0x016F1908`) evaluada sobre el **número de ciudadanos DORMIDOS** (`GetNumberOfCitizensContributingToTheBirthRate` RVA 0x16F1434 es literalmente `b GetNumberOfSleepingCitizens` — desensamblado de 1 instrucción: los bebes nacen de quienes duermen). El valor pasa por f32→f64→redondeo (`vcvt.f64.f32` + `bl 0x25840F8`) y se guarda en `ProgressDelta`.
5. `BirthProgress += ProgressDelta` (`vadd` @ `0x016F19D4`, almacenado en 0x8 del BirthProgressInfo). **Bucle de nacimientos**: mientras `BirthProgress >= 1.0` (`vcmp s0, #1.0; blt` en `0x016F1A00-0x016F1A08`): `RecruitNewCitizen(1, false)` (bl en `0x016F1A18` — `BirthCitizen` RVA 0x16F1B28 es exactamente `mov r1,#1; mov r2,#0; b RecruitNewCitizen`), `NumBirths++` (0x14), `OutpostStats.IncrementCurrentValue` (estadística de nacimientos, `0x016F1A3C`), `BirthProgress −= 1.0` (`vmov.f32 s18,#−1.0` @ `0x016F19DC`). Al final, si `NumBirths ≥ 1` → notificación pooled (`0x016F1AF0`).
- `CitizenManager.BirthProgressInfo` (dump.cs 582502) expone exactamente: `BirthProgress, NumAsleepCitizens, ProgressDelta, NumBirths, IsAtCapacity, NoFood` — el resumen que ve la UI (`BirthProgressSummaryOnLastHour`, campo 0xA4).
- La curva concreta `citizenBirthrateCurve` está serializada en la escena (no en un bundle de datos), así que sus puntos exactos no son extraíbles desde Addressables; lo que sí está verificado es el campo (dump.cs 582790: `citizenBirthrateCurve; // 0x44`) y su uso.
- **La población TAMBIÉN crece por outsiders**: `OutsiderGatherArea` (dump.cs 578421, COMPLETAMENTE compilado) genera forasteros entre las horas 8-16 (`OUTSIDER_HOUR=8, OUTSIDER_MAX_HOUR=16`), máximo 3 por día (`OUTSIDER_SPAWN_COUNT_MAX=3`), que esperan 4 horas (`OUTSIDER_WAIT_HOURS=4`) junto a la puerta; `Outsider.OnTouch` los recluta (mismo `RecruitNewCitizen`). Nacimientos y reclutas compiten por el mismo `citizenCapacity`.

### Comercio: existe el sistema en el binario, pero NO funciona en el APK free 2.3.39

Lo que SÍ está (metadatos + constantes, dump.cs):
- `Trader` (579512+): constantes `TRADER_HOUR = 8` (llega 8:00), `TRADER_LEAVE_HOUR = 20` (se va 20:00), `TRUCK_SPEED = 0.35`, `NUM_NORMAL_TRADES = 3`, `NUM_EXTRA_TRADES_WITH_RADIO_TOWER = 1` (+1 oferta con torre de radio); `ActiveTraders` estático. Tipos de oferta: `Trader.ResourceTrade` / `Trader.PartTrade`.
- `TraderManager : Singleton` (602985): `TRADER_INTERVAL = 3` (un trader cada 3 días), `HIGH_LEVEL_TRADER_DAY_OFFSET = 1`.
- `TradePeriod : ScriptableObject` (598451): `PeriodStartDay`, listas `Resources/ResourceConfigs` y `Parts/PartConfigs`; `TradePeriodResourceTypeConfig` = `IsAvailable, SlotAvailability[], SlotAvailability_HighLevel[], ProbabilityRatio, ResourceAmount, BuyPrice_Good/Normal/Bad, SellPrice_Good/Normal/Bad` (precios según "honestidad" del trader); enum `TraderAvailability {AllTraders, NormalOnly, HighLevelOnly}`.
- Persistencia Realm completa: `TradeModel` (`TradeType, RightType, BuyPrice, SellPrice, BuyAmount, SellAmount`), `TraderModel` (`IsHighLevel, State, AvailableTrades, HasGeneratedTrades, ProgressThroughDrive, Spawn/Spot/Leave X/Y`), `TraderManagerModel.ActiveTraders`.
- Strings EN en los bundles de localización: "A trader has arrived", "Honest Traders", "Sleazy Traders", "Trader prices are ...", "Traders".

Lo que NO está (verificado, y por eso el comercio NO funciona en este build):
1. **La lógica no está compilada**: en dump.cs, `TraderManager`, `TraderMenu` (611303), `TradeCell` (616615) y `CaravanPrestigeManager` (582493) solo tienen `.ctor` con RVA — ni spawn de traders, ni generación de ofertas, ni compra/venta. `Trader` solo compila `get_DrivingBehaviour/.ctor/.cctor`. El resto del flujo (truck visual: `DrivingBehaviour` 6194, `TraderTruckSpot` 6191, tip `FollowTraderTipScript`) sí existe, pero sin el manager que lo invoque.
2. **No hay configs de trade en los Addressables**: `catalog.bin` contiene 0 assets de trade/caravan/prestige (grep sobre el catálogo); los bundles de datos son solo citizensconfig, farmingconfig, jobrolesconfig, noiseconfig, resourcesconfig, skill*, sniperconfig, statsconfig, walltowerconfig y zombiesystemconfig. No hay ningún bundle `TradePeriod`/`TradingAndPrestige` (que sí existen como clases C#).
3. **No hay comercio entre ciudadanos**: no existe ninguna clase/mechanica de trueque ciudadano↔ciudadano en dump.cs (buscado Trade/Market/Shop/Sell/Buy: solo el sistema de traders de arriba). La única transferencia de recursos entre ciudadanos es indirecta: cada trabajador entrega su carga en los depósitos (`LeaveForestAndDropOffWood/Meat`, `GoToNearestDepot`, sección 3.6) al inventario común.

**Conclusión honesta del FIX 3 (comercio): el sistema está diseñado y sus tipos/constantes/strings persisten en el binario free, pero sin lógica compilada ni datos en bundles nunca llega a ejecutarse.** Documentar precios reales de TradePeriod no es posible desde este APK (no se envían los assets).

## 4. Esquema unificado del bucle de IA (reconstrucción verificada)

```
DÍA:    ciudadanos Work() → Jobs por pasos (A* pathfinding) → entregan recursos
        zombies: WanderRoutine (velocidad/pausa/dirección aleatorias, bias hacia región alerta)

NOCHE:  ZombieManager.HourlyZombieManagerFunction (cada hora)
          → GenerateNightInstructions(ciclo, noche) [34 ciclos × 5 noches, +0.15×muros]
          → SpawnPoolZombies: cola por tipo según WithinHours → grupos por muro
        zombie: oye ruido (NoiseTracker) → AlertedRoutine → GoToNoise / a muro → DamageWallRoutine
        defensa: Turret (MaxBy priority=3·acc²+mult·tipo−ang/180) · Sniper (Shuffle+MaxBy desirability)
                 · KnifeFighter (FSM 7 estados + assignment processor por muro)
        guardias: StateMachine 6 estados (suelo↔plataforma por escalera)
HORDA:  5ª noche del ciclo (BloodMoon): variantes con bias alto + premios de skill al sobrevivir
```

## 5. Ficheros de evidencia
- `scripts/game_classes_full.cs` — volcado completo de las clases del juego (43.585 líneas).
- `scripts/class_*.cs` y `scripts/npc_classes_key.cs` — clases clave de IA.
- `scripts/disasm/*.asm` — desensamblado ARM con símbolos de las funciones citadas. **Nuevos (vida diaria)**: `CitizenManager.OnNewHour_BeforeTickOver.asm`, `CitizenManager.CalculateCitizensToFeed.asm`, `CitizenManager.ConsumeFood.asm`, `CitizenManager.FeedCitizens.asm`, `CitizenManager.AccumulateDeficit.asm`, `CitizenManager.StarveRandomCitizens.asm`, `CitizenManager.UpdateBirthProgress.asm`, `CitizenManager.BirthCitizen.asm`, `CitizenManager.GetNumberOfCitizensContributingToTheBirthRate.asm`, `CitizenManager.GetNumberOfSleepingCitizens.asm`, `CitizenManager.CitizensToFeedInfo.ctor.asm`, `CitizenManager.b__222_0.asm` (generados con `scripts/disasm_daily_life.py`, capstone sobre libil2cpp.so con símbolos de script.json).
- `assets/configs/*.json` — stats reales (ZombieTypeSO, NoiseTypeSO, SniperConfigSO, ZombieNightTypeSO, CycleConfigSO, ZombieSystemConfigSO) + **nuevos**: `FarmingConfig.json` y `CitizensConfigSO.json` (extraídos con `scripts/parse_daily_life_configs.py` reutilizando el parser binario de `parse_configs_final.py` sobre `raw/assets/aa`).
- `assets/sprites/` — 70 PNGs únicos (774 objetos escaneados, deduplicados por nombre).
