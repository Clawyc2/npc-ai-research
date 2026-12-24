# COMPARATIVA — Bonfire 1 / Bonfire 2 / Final Outpost / WorldBox / RimWorld

> Tercer, cuarto y quinto referente del género "supervivencia con aldeanos", analizados al mismo estándar que WorldBox (`worldbox/docs/`) y Final Outpost (`final-outposts/docs/`).
> Evidencia: `bonfire1/docs/NPC_AI.md` (RVAs iOS 2.2, binario limpio) · `bonfire2/docs/NPC_AI.md` (RVAs Android v1.64.0.8, ⚠️ menu mod) · WorldBox PC 0.51.2 + Android 0.22.21 · Final Outpost (zombies FSM + ruido, análisis previo de Luis) · **RimWorld Alpha 6 (0.6.532, 2014): 1.465 .cs decompilados con ILSpy en `rimworld-alpha6/csharp/` — análisis en `rimworld-alpha6/docs/NPC_AI.md`** (el RimWorld 1.x moderno conserva la misma arquitectura).

## 1. Tabla maestra de arquitecturas

| Dimensión | **Bonfire 1** (2018) | **Bonfire 2** (2020+) | **Final Outpost** | **WorldBox** (0.51) | **RimWorld** (Alpha 6) |
|---|---|---|---|---|---|
| Paradigma de decisión | **FSM patrón State** (41 estados = 41 objetos `Action*`, array indexado por enum) | **Cascada GOAP-light** (JobDetails con 1-6 acciones ordenadas + precondiciones por acción) | **FSM clásica** (zombies: wander→investigate→chase→attack, disparado por percepción de ruido) | **Motor jerárquico Job→Task→Action** (genérico, 3 niveles Actor/City/Kingdom) + **utility-based decision system** (127 decisiones, capas Maslow, softmax e^w, cooldowns) | **Cascada en árbol ThinkTree** (ThinkNode_Priority: primer-gana en orden, cero scoring) + **JobGivers** como hojas; árboles definidos en XML por raza con inyección por tag (`ThinkNode_SubtreesByTag.cs:13`) |
| Quién decide | La propia acción al terminar (corutina) + eventos de fase | El manager en batch (`CheckActions` cada 3 frames) | El propio NPC (percepción continua) | Motor central en lotes (BatchActors, Parallel.ForEach) + re-decisión al terminar task | **El pawn, SOLO al quedarse sin job** (`Pawn_JobTracker.cs:46-49`; `MindTick` vacío `Pawn_Thinker.cs:22-24`) |
| Cómo se evita el doble-trabajo | Pool/stacks implícitos | Manager asigna en batch | — | Cooldowns por decisión | **ReservationManager global** (lista plana; release-all-on-job-end `Pawn_JobTracker.cs:138`; 7 tipos `ReservationType.cs:3`) |
| Gate temporal | `DayPhase` 4 fases × `canWork[4]` por oficio | Igual + energía/estómago INT + reloj 300s/día con horas 19/21/02 | Ciclo día/noche con horarios de horda | Sin día/noche estructural en la decisión | **Las needs son nodos del árbol por encima del trabajo** (hambre <30 / cansancio dual día-noche `StatusLevel_Rest.cs:19-29`); sin reloj de decisiones |
| Hambre/energía | Enums (Hunger 5, Energy 5), +1 hambre/día al anochecer | INTs: stomach −1/día, energy −1/día (−3/día), +2 dormido | Sistema de hambre del superviviente | Stats float con decay por tick + capas de necesidades (NeuroLayer) | **Floats 0-100 con decay por tick y auto-freno** (×0.5/0.25/0.15 `StatusLevel_Food.cs:47-54`) + **mood de pensamientos → break mental** (umbral 10+traits, 12,5%/150 ticks `Pawn_PsychologyTracker.cs:95-98`) |
| Asignación de roles | Jugador asigna Job (árbol `upgradeFrom` profundidad 1, gate por edificio) | Jugador asigna Jobs (25) + edificio asignado + hogar | El jugador asigna guardias/trabajadores | Emergente: la utilidad elige; jobs por asset de criatura | **Jugador asigna prioridad 1-4 por OFICIO (WorkTab)** + emergencia flag; setup auto por skills (`Pawn_WorkSettings.cs:49-72`); designaciones por-target como órdenes puntuales |
| Ejecución del plan | Corutina por acción | 1-6 acciones secuenciales | Estados | Lista de Beh* con BehResult de 8 valores | **Job (datos) → JobDriver (receta de Toils atómicos)** con fail-conditions CADA tick y jumps (`JobDriver.cs:135-212`); 10 helpers Toils_* reutilizados en 41 drivers |
| Interrupciones | Fin de corutina | Re-check del manager | Percepción | Fin de task / cooldown | **De emergencia reales**: daño melee mata el job en el golpe (`Verb_MeleeAttack.cs:148-158`), break mental, prioridad a 0, squad brain — todas re-deciden el mismo tick |
| Amenaza nocturna | Enemigos pool, huyen al alba, 3 tipos | Barcos de asalto, PILLAGE de recursos, 19h aviso/21h ataque/02h fin | Hordas por horario + atracción por ruido | Guerra/diplomacia continua | Incidentes (raids) con **IA de grupo aparte: SquadAI Brain + StateGraph + Triggers** (`SquadAI/Brain.cs:11-241`) — estrategia de grupo vs táctica individual |
| Movimiento | WalkTowards clamped (carril 2.5D) | **Flow fields + Unity Jobs**, coste con TODAS las posiciones (flocking implícito) | Grid/waypoints | A* por tiles + path jerárquico por regiones | **A* 8-dir con coste en ticks + regiones para buscar objetivos** (BFS máx 30 regiones `GenClosest.cs:31`), repath solo por desviación (`Pawn_PathFollower.cs:370-393`) |
| Población objetivo | ~10-40 | ~30-60 + mazmorra (squad) | Un puñado | Miles (con paralelización) | Decenas (sin threading en A6 — no lo necesita) |
| Coste de replicar (JS vanilla) | **~1-2 semanas** | ~1 mes (flow fields + jobs de UI aparte) | ~1 semana | 2-3 meses (utility + batches) | **~2-3 semanas** el núcleo IA (`rimworld-alpha6/docs/LECCIONES.md §10`) + 1 semana el A* |

## 2. Qué hace cada uno MEJOR (roba esto)

### Bonfire 1 — la arquitectura más barata que sostiene el género
- **Enum-indexed action array**: `actions[(int)state].OnStart(...)` — cero lookup, cero switch; añadir un estado = añadir un enum + una clase. (RVA 0xB0CE8: 2 llamadas virtuales.)
- **El gate temporal como ARRAY de bools**: `JobData.canWork[4]` — el designer marca con checkboxes cuándo trabaja cada oficio. Balance = datos.
- **Eventos narrativos desde stats**: trait≠Honest → thief-check nocturno; StudyingTexts → alquimista. Drama emergente de 2 corutinas.
- **El dado explícito de expedición** (60/40 con primera garantizada): la gestión de riesgo se LEE en la interfaz.
- **Pooling total** (vivo/muerto/huesos en stacks) — móvil 2018.

### Bonfire 2 — el mejor equilibrio expresividad/coste del género
- **Cascada de fallbacks por oficio** (`primaryAction...senaryAction`): el plan del oficio ES una lista ordenada y el mundo solo vetoa. Entre FSM y utility: 80% de la expresividad con 20% del coste.
- **XP por acción completada**: trabajar = progresar. Une economía y RPG en UN loop.
- **Flow fields con coste dinámico** (todas las posiciones de agentes + jobs en hilos): evitación/flocking gratis para decenas de agentes.
- **Tres juegos, un agente**: mismo `AIAgent` con `myManager` (pueblo) o `myDungeonManager` (roguelike por tap) + barco en mapa mundial A*. Composición por interfaz, no herencia.
- **Asalto con RELOJ** (19:00 aviso/21:00 ataque/02:00 fin, día 300s): el jugador puede anticipar; la tensión es legible.
- **Save a mitad de acción** (`isExecutingAction + currentActionType` serializados).

### Final Outpost
- **Percepción por ruido** (los zombies oyen, no ven): el jugador crea/distrae amenaza con su comportamiento — el mejor "stealth pressure" de los cuatro.

### WorldBox
- **Utility con capas Maslow + softmax + cooldowns** a escala de miles: el más rico en decisiones emergentes y el más caro de construir.
- **Motor genérico Job→Task→Action reutilizado en 3 niveles** de simulación (Actor/City/Kingdom).

### RimWorld — el referente del TRABAJO (por qué es el quinto y pesa)
- **Gestión de trabajo por prioridades del jugador**: el WorkTab (1-4 por oficio) + emergencias flag + skills auto-setup. Ninguno de los otros cuatro deja al jugador dirigir la ECONOMÍA sin micro-gestionar targets: las designaciones ("tumbar ESTE", "minar ESTE") son órdenes puntuales que se convierten en trabajo escaneable y cancelable al instante (`JobGiver_WorkRoot.cs:27-104`, `DesignationManager.cs`).
- **Sistema de reservas**: exclusiones baratas y robustas (release-all-on-job-end) — resuelve EL problema de los aldeanos simultáneos que nadie más de la lista resuelve.
- **Job+Toils: planes declarativos con fallo garantizado**: cada paso lleva sus fail-conditions evaluadas cada tick — el mundo invalida planes en ≤1 tick sin re-planificación. La unidad "12 toils" de `JobDriver_HaulToContainer.cs:20-39` es la plantilla de todo trabajo multi-paso.
- **Interrupciones de emergencia**: el único donde "me golpearon" cambia el plan EN el golpe (mismo tick), sin polling ni timers.
- **Pensar-al-terminar**: cero coste de decisión mientras el NPC trabaja — la optimización estructural que ni WorldBox (batches) ni BF2 (re-check cada 3 frames) tienen.
- **Drama legible**: mood → alerta UI → break probabilístico con 3 conductas. El castigo llega con aviso y causa raíz visible.

## 3. Lecciones de diseño transversales (los 5)

1. **El gate temporal es un array, no código**: BF1 y BF2 usan `canWork[DayPhase]` idéntico 6 años después. La fase del día decide MÁS que cualquier scoring: primero comes/duermes, luego tu oficio, y solo si la fase lo permite. Para NEM: `canWork[job][phase]` + cascada hambre→sueño→oficio cubre el 90% del comportamiento creíble. **RimWorld lo confirma con la variante umbral**: la noche no bloquea el sueño, SUBE el umbral de cansancio (`StatusLevel_Rest.cs:19-29`).
2. **Prioridad fija > scoring cuando el elenco es pequeño** (<50 agentes): la cascada de BF2 y el ThinkTree de RimWorld son EL MISMO patrón (lista ordenada, primer-gana) a distinta escala; utility (WorldBox) solo paga con cientos+. RimWorld además demuestra que el árbol puede ser datos (XML+tags) y seguir legible.
3. **El trabajo debe pagar XP** (BF2): cualquier acción completada da XP → el jugador nunca siente que "esperar" es tiempo muerto. (RimWorld también sube skills por uso — skills `LearnRate` por trabajo.)
4. **El peligro debe tener HORARIO legible** (BF2 19/21/02; FO hordas): la anticipación es gameplay. RimWorld lo generaliza: la alerta UI ANTES del castigo (mood→break, "X necesita rescate").
5. **Pools siempre**: nada de Instantiate/Destroy por aldeano; vivos/muertos/huesos en stacks (BF1) o listas por job con reciclaje (BF2).
6. **Dos interfaces, mundo entero**: `AIInterface` (todo lo que actúa) + `ICharacterManager` (todo lo que contiene) — BF1/BF2 swapean managers para convertir la aldea en mazmorra. En NEM: mismo truco para interiores/campamentos.
7. **Movimiento: del más simple al más caro**: carril clamped (BF1) → flow fields + coste dinámico (BF2, ~50 agentes) → A* individual + regiones (WorldBox/RimWorld, más). Elegir por conteo de agentes, no por moda.
8. **Exclusión > coordinación** (RimWorld): los NPCs no se reparten el trabajo — se lo pisan por reservas y prioridad de oficio; la asignación EMERGE. La coordinación explícita solo para IA enemiga de grupo (SquadAI, capa aparte). Regla: si crees que necesitas un "manager de tareas", primero prueba reservas.
9. **El plan debe saber fallar** (RimWorld Toils): fail-conditions por paso + deadline por job + backoff tras error. Un aldeano jamás se congela: o el paso falla, o el reloj lo mata. Esto es lo que falta en las corutinas de BF1/BF2.

## 4. Recomendación concreta para NEM (vanilla JS canvas)

- **Copiar de BF2**: cascada `EatFood → Sleep → planDelOficio[1..6]` con `canWork[4]`; XP por acción; flow field simple por destino (BFS sobre el grid, recalcular 1/frame); horario de asalto.
- **Copiar de BF1**: action-array indexada por enum; pool de actores; dado de expedición con primera garantizada.
- **Copiar de FO**: percepción por ruido para los enemigos nocturnos.
- **Copiar de RimWorld** (nuevo, prioridad 1 dentro del AI): el esqueleto ThinkTree→JobGiver→Job→Toils (`rimworld-alpha6/docs/LECCIONES.md §1-3`): árbol ordenado con fallback wait, reservas con release-on-job-end, fail-conditions por toil, interrupción por daño con re-decide mismo tick. Sube el WorkTab simple (prioridad 1-3 por oficio) en cuanto haya 2+ aldeanos del mismo tipo.
- **NO copiar de WorldBox** (todavía): utility/softmax — coste alto y el elenco de NEM es pequeño.
- **NO copiar de RimWorld (todavía)**: SquadAI de grupo ni designaciones por-target — llegar cuando haya enemigos organizados o órdenes finas del jugador.
