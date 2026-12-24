# LECCIONES.md — Qué robarle a RimWorld Alpha 6 para juegos JS/Canvas y Godot

> Patrones extraídos del C# verificado (`csharp/`, evidencia `archivo:línea`). Snippets en JS vanilla (para NEM) y GDScript. Complemento de `../../worldbox/docs/NPC_DESIGN_GUIDE.md` (cap. robos por referente) y `../../bonfire/docs/COMPARATIVA.md`.
> Jerarquía de robo recomendada: §1 (árbol ordenado) → §3 (reservas) → §2 (Job+Toils) → §4 (interrupciones) → §5 (needs+break) → §6 (escaneo) → §7 (pensar-al-terminar).

---

## §1. El árbol de decisión ORDENADO (lo primero que hay que robar)

RimWorld no puntúa opciones: **prueba en orden y se queda con la primera que funcione** (`Verse/AI/ThinkNode_Priority.cs:5-17`). Una lista de `tryIssueJob()` que devuelven `null` o un job. Sin pesos, sin normalización, sin softmax — el WorldBox-style utility queda para elencos de miles.

**Por qué funciona mejor de lo que suena**: cada nivel del árbol es legible como una frase ("primero lo que me ordenaron, luego no morir ardiendo, luego comer, luego el trabajo de emergencia, luego mi trabajo, luego pasear"). Debuggear = loguear qué nodo devolvió job (`MindState.lastJobGiver`, `Verse/AI/MindState.cs:13`). Y el A6 lo demuestra suficiente: 32 JobGivers cubren todo el juego.

```js
// NPC_AI.js — la cadena completa en ~40 líneas (patrón ThinkNode_Priority + JobGiver)
class ThinkTree {
  constructor(nodes) { this.nodes = nodes; }        // ORDEN = prioridad (ThinkNode_Priority.cs:5)
  think(npc) {
    for (const n of this.nodes) {
      const job = n.tryIssueJob(npc);              // null = "no me toca" (ThinkNode_JobGiver.cs:7)
      if (job) { npc.mind.lastGiver = n; return job; }
    }
    return new Job('wait', { ticks: 60 });          // fallback SIEMPRE (JobGiver_Wander.cs:19-41)
  }
}

class JobGiverNode {                                 // hoja terminal (ThinkNode_JobGiver.cs:3)
  constructor(fn) { this.fn = fn; }
  tryIssueJob(npc) { return this.fn(npc); }
}

class ConditionalNode {                              // gate (ThinkNode_ConditionalSanityState.cs:7)
  constructor(cond, ...children) { this.cond = cond; this.children = children; }
  tryIssueJob(npc) { return this.cond(npc) ? new ThinkTree(this.children).think(npc) : null; }
}

// El árbol del aldeano — se lee como una frase:
const colonistTree = new ThinkTree([
  new JobGiverNode(n => n.playerQueue.length ? n.playerQueue.shift() : null),      // JobGiver_JobQueue.cs:7
  new JobGiverNode(n => n.onFire ? new Job('extinguish') : null),                   // JobGiver_ExtinguishSelf.cs:12
  new JobGiverNode(n => n.hunger.shouldTrySatisfy ? giveFoodJob(n) : null),         // ThinkNode_SatisfyNeeds.cs:26
  new JobGiverNode(n => n.rest.shouldTrySatisfy ? giveRestJob(n) : null),           // :30
  new JobGiverNode(n => workRootJob(n)),                                            // JobGiver_WorkRoot.cs:27
  new JobGiverNode(n => wanderJob(n)),                                              // JobGiver_Wander.cs:19
]);
```

**Dato de diseño A6 que casi nadie copia**: el árbol se define como DATOS (XML) con puntos de **inyección por tag** (`ThinkNode_SubtreesByTag.cs:13-36`: árboles externos con `insertTag` + `insertPriority` se cuelan ordenados). En JS: árbol en JSON + registro de "mods" que se insertan por tag antes de armarlo. Añadir comportamiento = añadir entrada de datos, no tocar el motor.

**Umbral dual del descanso** (`RimWorld/StatusLevel_Rest.cs:19-29`): de noche duerme por debajo de 70; de día solo si VeryTired (<20). Una línea que produce ritmos circadianos creíbles sin timers ni relojes: el umbral de la need es función de la luz global.

## §2. Job (datos) + Toils (receta): el plan de ejecución

El segundo robo grande: separar **DECIDIR** (job: qué+contra qué, `Verse/AI/Job.cs:7-63`) de **EJECUTAR** (driver: secuencia de pasos, `Verse/AI/JobDriver.cs:93`). En JS, los toils son closures en cola con init/tick/finish y fail-conditions — el intérprete de JobDriver son ~60 líneas (`JobDriver.cs:135-212`).

```js
// Job.js — datos puros (Job.cs:7-63): targetA/B, deadline, params
class Job {
  constructor(def, targetA, targetB, opts = {}) {
    Object.assign(this, { def, targetA, targetB, maxDuration: opts.maxDuration ?? Infinity,
      moveSpeed: opts.moveSpeed ?? 'jog', carried: opts.carried, playerForced: !!opts.playerForced }, opts);
  }
}

// Toil.js — paso atómico (Toil.cs:6-24): initAction/tickAction/finishActions/endConditions
const T = (init, opts = {}) => ({
  init, tick: opts.tick ?? null, finish: [],
  endConditions: opts.fail ? [opts.fail] : [],          // evaluadas CADA tick (JobDriver.cs:141)
  completeMode: opts.mode ?? 'instant', duration: opts.dur ?? 0,
});
const Goto = (target, mode = 'touch') => T(n => { n.path.start(target, mode); },
  { mode: 'arrive', fail: () => target.destroyed && 'incompletable' });  // Toils_Goto.cs:9-20
const Reserve = (target, type) => T(n => {              // Toils_Reserve.cs:5-17
  if (!world.reservations.tryReserve(n, target, type)) n.jobs.endCurrent('incompletable');
});
const Wait = ticks => T(n => n.path.stop(), { mode: 'delay', dur: ticks });  // Toils_General.cs:5-15

// DriverHaulToContainer.js — la receta de 12 toils LITERAL (JobDriver_HaulToContainer.cs:20-39)
function* haulToContainerDriver(job) {
  yield Reserve(job.targetA, 'total');
  yield Goto(job.targetA, 'touch');
  yield T(n => { n.carry.pickUp(job.targetA); });       // StartCarryThing
  yield T(n => { if (n.carry.full) return; });          // JumpWithNextTargetInQueue → goto (bucle)
  yield Goto(job.targetB, 'touch');
  yield T(n => { n.carry.dropAt(job.targetB); });       // DepositHauledThingInContainer
}

// Driver.js — el intérprete (JobDriver.cs:135-212), versión mínima
tick(npc) {
  const t = this.toils[this.i];
  for (const f of [...t.endConditions, ...this.globalFails])   // fail-conditions CADA tick (:141-149)
    if (f(npc)) return this.end(f(npc));
  if (t.completeMode === 'delay' && --this.ticksLeft <= 0) return this.next();
  if (t.completeMode === 'arrive' && npc.path.arrived)  return this.next();
  t.tick?.(npc);
}
next() {                                              // BeginNextToil (:188-212)
  this.toils[this.i]?.finish.forEach(f => f(npc));    // finishActions SIEMPRE (Toil.cs:26-36)
  this.i++;
  this.toils[this.i]?.init?.(npc);
  if (this.i >= this.toils.length) this.end('succeeded');
}
```

**Por qué esto es superior a una FSM para trabajo multi-paso**: los estados de FSM se acoplan (goto→carry→deposit comparten contexto); los toils son pasos con SU cleanup garantizado (`Toil.cs:26-36` finishActions corren siempre) y su propio fail (`ToilFailConditions.cs:20-106`: FailOnDestroyed/Despawned/Forbidden/Burning/DesignationMissing). Añadir un paso = añadir un `yield`. RimWorld reutiliza 10 helpers de toils (`Toils_Goto/Haul/Reserve/Recipe/Jump/...`) para construir los 41 drivers.

**Salvado a mitad de job gratis**: el driver serializa `curToilIndex` + `ticksLeftThisToil` (`JobDriver.cs:95-104`). En JS: `{ jobDef, targetA, i, ticksLeft }` en el savegame.

## §3. Reservas: 30 líneas que eliminan el trabajo duplicado

El sistema anti-colisión de RimWorld es una lista y tres bucles (`Verse/AI/ReservationManager.cs`). El contrato real: **todo job libera TODAS sus reservas al morir** (`Pawn_JobTracker.cs:138` — en el `EndCurrentJob`, incondicional). Reserva≠propiedad: es un alquiler por job.

```js
// Reservations.js — patrón ReservationManager.cs:11,42-58,111-114
class ReservationManager {
  constructor() { this.list = []; }                    // ThingReservation {reserver, type, target}
  canReserve(pawn, target, type = 'total') {
    return !this.list.some(r => r.target === target && r.type === type && r.reserver !== pawn);
  }
  tryReserve(pawn, target, type = 'total') {
    if (this.list.some(r => r.target === target && r.type === type && r.reserver !== pawn)) {
      console.error(`${pawn} no pudo reservar ${target} — bug de IA`);   // ruido a propósito (:71-75)
      return false;
    }
    this.list.push({ reserver: pawn, target, type });
    return true;                                       // idempotente si ya es tuya (:62-65)
  }
  releaseAllClaimedBy(pawn) { this.list = this.list.filter(r => r.reserver !== pawn); }  // :111-114
}
// Y en JobTracker.endCurrent(): world.reservations.releaseAllClaimedBy(npc) SIEMPRE.  (Pawn_JobTracker.cs:138)
```

**Detalle que lo hace jugable**: 7 TIPOS de reserva (`ReservationType.cs:3-11`: Total/Store/Use/Sow/Interpersonal/Feed/Heal) — la mesa puede estar reservada para USO (trabajar) mientras la comida de encima está reservada en TOTAL (comer). Reservar celdas, no solo cosas: `Sow` y `Store` son celdas (`WorkGiver_GrowerSow.cs:79`, `GenHaulAI.cs:139`). En Godot, un `Dictionary<Vector2i, Dictionary<String, Node>>` da lo mismo en O(1).

Extras del A6 que valen la pena: reservar **destinos de wander** para que dos aldeanos no se crucen en la misma celda (`JobGiver_Wander.cs:37,138`), y el chequeo combinado `canReserveAndReach` como estándar de validez de objetivo (`ReservationUtility.cs:10-13`, `GenHaulAI.cs:22`).

## §4. Interrupciones de emergencia: el job muere HOY

La interrupción no es un mensaje a la FSM: es **matar el job y dejar que el árbol re-decida en el mismo tick** (`Pawn_JobTracker.cs:126-163`). El mecanismo entero del "aldeano reacciona al golpe":

```
melee hit → victim.mind.closeThreat = attacker          (RimWorld/Verb_MeleeAttack.cs:148-158)
          → victim.jobs.endCurrent('forcedInterrupt')   (mismo golpe, :155-157)
          → re-think inmediato → JobGiver_SelfDefense gana (arriba del árbol)
          → job AttackMelee(closeThreat, 1 ataque, límite 200 ticks)
             (RimWorld/JobGiver_SelfDefense.cs:14-34, válido solo si ≤3 celdas + LOS + daño <400 ticks)
```

```js
// El hook de daño (Pawn.cs:341-345 + JobDriver.cs:250-260 + Job.cs:186-205)
function onDamage(npc, attacker, dmg) {
  npc.mind.closeThreat = attacker;
  npc.mind.lastHarmTick = world.tick;
  if (npc.jobs.current && interruptible(npc, dmg) && !npc.drafted)
    npc.jobs.endCurrent('forcedInterrupt');             // re-think este mismo tick
}
// En el árbol, ENCIMA del nodo de trabajo:
new JobGiverNode(n => {
  const t = n.mind.closeThreat;
  if (!t || t.dead || n.mind.lastHarmTick < world.tick - 400
      || dist2(n, t) > 9 || !lineOfSight(n, t)) return null;    // JobGiver_SelfDefense.cs:21
  return new Job('attackMelee', t, { maxAttacks: 1, maxDuration: 200 + world.tick });
}),
```

**Los timeouts son parte del contrato de emergencia**: todo job lleva `maxDuration` y el JobTracker lo ejecuta cada tick (`Pawn_JobTracker.cs:39-43`); los givers de emergencia se autolimitan (selfDefense 200 ticks, psychotic 420-900). Un aldeano jamás queda atrapado en un loop: o el toil falla, o el reloj mata el job. **Backoff tras error**: PatherFailed/Errored → `Wait(250)` antes de re-pensar (`:143-146`) — un objetivo inalcanzable no produce storm de re-thinks.

## §5. Needs con umbral + break mental (el drama barato)

- Decay **por tick con auto-freno** (hambre ×0.5/0.25/0.15 según nivel: `StatusLevel_Food.cs:47-54`): la emergencia se desespara sola, no hay espiral de muerte.
- `ShouldTrySatisfy` es un bool por need (`:18`) — lo único que el árbol consulta. SatisfyNeeds además **ordena las needs activas por nivel real** (más bajo primero, `ThinkNode_SatisfyNeeds.cs:30-40`).
- **Mood como acumulador lento**: target = 50 + Σ pensamientos, el mood persigue el target a 0.00025/tick (`StatusLevel_Mood.cs:34,42-45`). Los eventos no cambian el mood: cambian el TARGET.
- **Break probabilístico con aviso**: mood < umbral (10+traits) → cada 150 ticks, 12,5% de break (`Pawn_PsychologyTracker.cs:87,95-98`). La UI enseña la alerta Critical antes de que pase (`Alert_MentalBreakImminent.cs:39-43`). El break sortea 1 de 3 conductas (rampage / abandonar mapa / deambular) y **sustituye el subárbol entero** vía gate de cordura (`ThinkNode_ConditionalSanityState.cs:7-14`).

```js
// El break en 15 líneas (PsychologyUtility.cs:33-66 + Pawn_PsychologyTracker.cs:95-98)
if (world.tick % 150 === npc.tickOffset) {                       // staggering por pawn (:87)
  npc.mood.approach(npc.thoughtsTotal());
  if (npc.mood.level < npc.breakThreshold && !npc.sanity !== 'normal'
      && Math.random() < 0.125 && npc.awake) {
    npc.sanity = pickWeighted(['psychotic', 'giveUpExit', 'dazed']);
    npc.drafted = false;
    npc.jobs.endCurrent('forcedInterrupt');                      // :63-64
  }
}
// El árbol solo deja pensar al subárbol de locura cuando sanity !== 'normal':
new ConditionalNode(n => n.sanity !== 'normal', psychoticGiver, exitMapGiver, dazedGiver);
```

**Qué robar exacto**: pensamientos con decay (stacks que se van), umbral 10-50 modificable por traits, stagger del cálculo (offset por NPC), y la alerta UI ANTES del castigo — el jugador siempre pudo evitarlo. Eso convierte el colapso en gameplay y no en frustración.

## §6. Escanear trabajo: listas indexadas + BFS por regiones + prioridad del jugador

`JobGiver_WorkRoot` (`RimWorld/JobGiver_WorkRoot.cs:27-104`) en receta:

1. **El jugador asigna prioridad 1-4 por OFICIO** (Firefighting, Doctor, Cooking...), no por tarea (`Pawn_WorkSettings.cs:15-33`; setup inicial automático por skills top-6: `:49-72`). El árbol recorre oficios en ese orden.
2. **Dentro del oficio, WorkGivers por `priorityInType`** — y corta en cuanto baja la prioridad habiendo ya target (`JobGiver_WorkRoot.cs:54-57`).
3. **Cada WorkGiver declara QUÉ escanear**: `scanThings` (lista global del tipo de cosa, p.ej. `HaulableAlways`) o `scanCells` (celdas de zonas) (`WorkGiver.cs:11-21`, `WorkGiverDef.cs:18-20`). Nunca "todas las cosas".
4. La búsqueda real: **BFS por regiones con tope de 30** (`GenClosest.cs:31`) + validador que YA construye el job de prueba (`:62`).
5. **Las designaciones del jugador son la fuente de trabajo**: marcar "tumbar" crea una Designation que el WorkGiver correspondiente encuentra en su escaneo (`DesignationManager.cs:22-36`, `WorkGiver_HaulGeneral.cs:18-24`). Cancelar la designación mata el job al tick siguiente (`FailOnThingMissingDesignation`, `ToilFailConditions.cs:80-84`).

```js
// WorkRoot.js — el bucle de JobGiver_WorkRoot.cs:29-102
function workRootJob(npc) {
  for (const workType of npc.workSettings.activeByPriority()) {       // prioridad jugador 1-4
    let best = null, bestGiver = null;
    for (const g of WORK_GIVERS) {                                    // orden priorityInType DESC
      if (g.workType !== workType) continue;
      if (best && g.priorityInType < bestGiver.priorityInType) break; // early-exit :54-57
      const target = g.scanThings
        ? closestReachable(npc.pos, g.things(npc), 30 /*regiones*/)   // GenClosest.cs:31
        : nearestCell(g.cells(npc), npc.pos);
      if (target && (best = target)) bestGiver = g;
    }
    if (best) { npc.mind.lastWorkType = workType; return bestGiver.jobFor(npc, best); }
  }
  return null;
}
```

**Prioridad del jugador como interrupt**: bajar a 0 el oficio que el NPC hace ahora lo mata al instante (`Pawn_WorkSettings.cs:94-97` → `MindState.cs:121-127` → ForcedInterrupt). El WorkTab de RimWorld es una interfaz de EMERGENCIA, no solo de preferencia.

## §7. Pensar solo al terminar (la optimización que no es optimización)

`MindTick` vacío (`Verse/AI/Pawn_Thinker.cs:22-24`); el árbol corre solo cuando `curJob == null` (`Pawn_JobTracker.cs:46-49`); tras éxito, un `Wait(1)` de separación (`:153-158`). Guardas anti-thrash: 10 jobs en 10 ticks → wait forzado con log (`:50-63`); toil instantáneo congelado >300 ticks → break (`JobDriver.cs:163-168`).

```js
// jobsTick — la disciplina completa (Pawn_JobTracker.cs:34-64)
jobsTick(npc) {
  npc.jobsGivenThisTick = 0;
  if (npc.jobs.current) {
    if (world.tick > npc.jobs.current.maxDuration) return npc.jobs.endCurrent('succeeded');  // :39-43
    npc.jobs.driverTick();
  }
  if (!npc.jobs.current) this.findAndStart(npc);
  if (++npc.jobsGivenRecent >= 10) npc.jobs.start(new Job('wait', { maxDuration: 300 }));     // :60-63
}
```

Regla práctica: **si tu NPC piensa cada N ticks, tienes un bug de diseño**: o tus jobs son demasiado cortos (deberían ser toils largos con fail-conditions), o estás re-decidiendo cosas que no cambiaron. Piensa-en-evento (job terminado / daño / designación cancelada), no en reloj.

## §8. A* con presupuesto y repath por desviación (pathfinding sin lágrimas)

Del `PathFinder.cs` y `Pawn_PathFollower.cs`, lo roble:

1. **Coste = tiempo, no casillas**: 13/18 ticks por paso + coste de la celda + coste de puertas (`:45-47, 349-377`); heurística Manhattan×10 (`:386`). Con Map/door costs, los pawns PREFIEREN rodear por pasillo abierto.
2. **Grid persistente + truco de estado**: en vez de limpiar el array de nodos por búsqueda, "versionar" los estados (`statusOpenValue += 2`, `:175-177`). En JS: `Int32Array` de g/f/parent + un `Int32Array` de status que incrementas — cero GC.
3. **Tope de nodos cerrados** (100k, `:231`) y `CanReach` barato ANTES del A* (`:156-159`): rutas imposibles descartadas sin calcular.
4. **PathMode.Touch**: llegar ADYACENTE ya es éxito (`:217-230`) — nadie camina "hasta dentro" del árbol que tala.
5. **Repath solo si el destino se movió > umbral (0,5-10 celdas según distancia) o si las próximas 20 celdas fallan** (`Pawn_PathFollower.cs:370-393`). Seguir un animal que se mueve no recalcula el path entero cada tick.

Para NEM (<100 NPCs, mapa 200×200): A* con estas 5 reglas + regiones simples (rectángulos de celdas caminables) para el `closestReachable`. Godot: `AStar2D`/`AStarGrid2D` ya da 1-4; falta el 5 y el BFS de búsqueda.

## §9. Anti-patrones que el A6 destierra

- **Scoring todo**: RimWorld demuestra que con ≤50 NPCs, orden fijo + primer-gana > utility (más legible, determinista, debug-eable: `MindState.lastJobGiver`).
- **Coordenar NPCs entre sí**: no hay "manager de colonos" que reparte tareas; hay exclusión por reservas + prioridad por oficio. La asignación EMERGE. (La única coordinación real es la IA enemiga, capa aparte: `SquadAI/Brain.cs`.)
- **Percepción continua cara**: los pawns A6 no "ven": escanean listas indexadas por solicitud (`FoodUtility.cs:41-47`) cuando el árbol lo pide.
- **Estados que comparten contexto**: los toils encapsulan paso+limpieza+fallo; una FSM de "carry" con 6 estados y flags compartidos es la versión mala del mismo patrón.

## §10. Cheat sheet final (qué copiar, en orden)

| # | Patrón | Evidencia | Coste |
|---|---|---|---|
| 1 | Árbol ordenado primer-gana + fallback wait | `ThinkNode_Priority.cs:5-17` | horas |
| 2 | Reservas con release-on-job-end | `ReservationManager.cs:42-114`, `Pawn_JobTracker.cs:138` | horas |
| 3 | Job datos + driver de toils con fail-conditions/tick | `Job.cs:7`, `JobDriver.cs:135-212` | días |
| 4 | Interrupción por daño con closeThreat + re-think mismo tick | `Verb_MeleeAttack.cs:148-158` | horas |
| 5 | Needs por tick con auto-freno + umbral dual nocturno | `StatusLevel_Food.cs:47-54`, `StatusLevel_Rest.cs:19-29` | horas |
| 6 | Break mental probabilístico con alerta previa | `Pawn_PsychologyTracker.cs:87-98` | día |
| 7 | WorkRoot: oficios 1-4 del jugador + workgivers escaneando | `JobGiver_WorkRoot.cs:27-104` | días |
| 8 | Designaciones del jugador → trabajo cancelable | `DesignationManager.cs:22-36` + `ToilFailConditions.cs:80` | día |
| 9 | Pensar solo al terminar + anti-thrash | `Pawn_Thinker.cs:22-24`, `Pawn_JobTracker.cs:46-63` | horas |
| 10 | A* presupuesto + repath por desviación | `PathFinder.cs:175-231`, `Pawn_PathFollower.cs:370-393` | semana |
