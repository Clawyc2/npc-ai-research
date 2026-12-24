# COMPARATIVA — Bonfire 1 / Bonfire 2 / Final Outpost / WorldBox

> Tercer y cuarto referente del género "supervivencia con aldeanos" (día-trabajo / noche-peligro), analizados al mismo estándar que WorldBox (`worldbox/docs/`) y Final Outpost (`final-outposts/docs/`).
> Evidencia: `bonfire1/docs/NPC_AI.md` (RVAs iOS 2.2, binario limpio) · `bonfire2/docs/NPC_AI.md` (RVAs Android v1.64.0.8, ⚠️ menu mod) · WorldBox PC 0.51.2 + Android 0.22.21 · Final Outpost (zombies FSM + ruido, análisis previo de Luis).

## 1. Tabla maestra de arquitecturas

| Dimensión | **Bonfire 1** (2018) | **Bonfire 2** (2020+) | **Final Outpost** | **WorldBox** (0.51) |
|---|---|---|---|---|
| Paradigma de decisión | **FSM patrón State** (41 estados = 41 objetos `Action*`, array indexado por enum) | **Cascada GOAP-light** (JobDetails con 1-6 acciones ordenadas + precondiciones por acción) | **FSM clásica** (zombies: wander→investigate→chase→attack, disparado por percepción de ruido) | **Motor jerárquico Job→Task→Action** (genérico, 3 niveles Actor/City/Kingdom) + **utility-based decision system** (127 decisiones, capas Maslow, softmax e^w, cooldowns) |
| Quién decide | La propia acción al terminar (corutina) + eventos de fase | El manager en batch (`CheckActions` cada 3 frames) | El propio NPC (percepción continua) | Motor central en lotes (BatchActors, Parallel.ForEach) + re-decisión al terminar task |
| Gate temporal | `DayPhase` 4 fases × `canWork[4]` por oficio | Igual + energía/estómago INT + reloj 300s/día con horas 19/21/02 | Ciclo día/noche con horarios de horda | Sin día/noche estructural en la decisión (hay día/noche cosmético) |
| Hambre/energía | Enums (Hunger 5, Energy 5), +1 hambre/día al anochecer | INTs: stomach −1/día, energy −1/fase (−3/día), +2 dormido | Sistema de hambre del superviviente | Stats float con decay por tick + capas de necesidades (NeuroLayer) |
| Asignación de roles | Jugador asigna Job (árbol `upgradeFrom` profundidad 1, gate por edificio) | Jugador asigna Jobs (25) + edificio asignado + hogar | El jugador asigna guardias/trabajadores | Emergente: la utilidad elige; jobs por asset de criatura |
| Progresión RPG | Traits (2 con efecto mecánico) | **XP por acción** (L×30), str/agi/int, Skills, buffs (bleeding/pinned/poisoned) | Sin RPG | Edades/genes/traits, sin XP |
| Combate | `max(daño−armadura,0)`; daño = `Range(min,max)+arma`; solo Guard/Warrior responden | `daño−armorBase−armorItem`; TowerGuard esquiva 50%; buffs | FPS/turret del jugador + zombies | Auto-batalla con stats/weapon + aggro/memory |
| Movimiento | WalkTowards clamped (carril 2.5D) | **Flow fields + Unity Jobs**, coste con TODAS las posiciones (flocking implícito) | Grid/waypoints | A* por tiles + path jerárquico por regiones |
| Riesgo/exploración | Dado 60/40 en corutina, primera garantizada, vuelta en +2 días | Mapa mundial 50×50 con A*, islas (trade/dungeon/quest/home), rutas con contador | — | Descubrimiento de mundo por expansión |
| Amenaza nocturna | Enemigos pool, huyen al alba, 3 tipos | Barcos de asalto, PILLAGE de recursos, 19h aviso/21h ataque/02h fin | Hordas por horario + atracción por ruido | Guerra/diplomacia continua |
| Población objetivo | ~10-40 | ~30-60 + mazmorra (squad) | Un puñado | Miles (con paralelización) |
| Coste de replicar (JS vanilla) | **~1-2 semanas** | ~1 mes (flow fields + jobs de UI aparte) | ~1 semana | 2-3 meses (utility + batches) |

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

## 3. Lecciones de diseño transversales (los 4)

1. **El gate temporal es un array, no código**: BF1 y BF2 usan `canWork[DayPhase]` idéntico 6 años después. La fase del día decide MÁS que cualquier scoring: primero comes/duermes, luego tu oficio, y solo si la fase lo permite. Para NEM: `canWork[job][phase]` + cascada hambre→sueño→oficio cubre el 90% del comportamiento creíble.
2. **Prioridad fija > scoring cuando el elenco es pequeño** (<50 agentes): la cascada de BF2 es más legible en debug (un log por intento) y determinista en test.
3. **El trabajo debe pagar XP** (BF2): cualquier acción completada da XP → el jugador nunca siente que "esperar" es tiempo muerto.
4. **El peligro debe tener HORARIO legible** (BF2 19/21/02; FO hordas): la anticipación es gameplay.
5. **Pools siempre**: nada de Instantiate/Destroy por aldeano; vivos/muertos/huesos en stacks (BF1) o listas por job con reciclaje (BF2).
6. **Dos interfaces, mundo entero**: `AIInterface` (todo lo que actúa) + `ICharacterManager` (todo lo que contiene) — BF1/BF2 swapean managers para convertir la aldea en mazmorra. En NEM: mismo truco para interiores/campamentos.
7. **Movimiento: del más simple al más caro**: carril clamped (BF1) → flow fields + coste dinámico (BF2, ~50 agentes) → A* individual + regiones (WorldBox, miles). Elegir por conteo de agentes, no por moda.

## 4. Recomendación concreta para NEM (vanilla JS canvas)

- **Copiar de BF2**: cascada `EatFood → Sleep → planDelOficio[1..6]` con `canWork[4]`; XP por acción; flow field simple por destino (BFS sobre el grid, recalcular 1/frame); horario de asalto.
- **Copiar de BF1**: action-array indexada por enum; pool de actores; dado de expedición con primera garantizada.
- **Copiar de FO**: percepción por ruido para los enemigos nocturnos.
- **NO copiar de WorldBox** (todavía): utility/softmax — coste alto y el elenco de NEM es pequeño.
