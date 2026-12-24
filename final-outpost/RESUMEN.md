# Final Outpost — RESUMEN EJECUTIVO (para Luis)

**Juego:** Final Outpost free v2.3.39 (`com.ExabyteGames.FinalOutpost`) de Exabyte Games.
**Engine:** Unity 2022.3 IL2CPP + A* Pathfinding Project + Realm DB + Addressables.
**Qué se hizo:** APK descargado (vía APKPure, versión FREE legal — la "Definitive" es de pago y NO se tocó),
descompilado completo (Il2CppDumper + desensamblado ARM de funciones de IA con capstone + parseo binario
de configs desde bundles Addressables). TODO lo que sigue sale de archivos reales del juego.

## Cómo funciona la IA (lo que importa para tus juegos)

### Zombies — baratos y sin pathfinding
- 4 estados por corrutinas: **Wander / Alerted / Retreat / DamageWall**. Nada de A*: vectores + bias hacia la región de alerta + geometría de muro (buscan punto de ataque caminando por el muro).
- Deambulan con velocidad/dirección aleatorias (`ChanceToStop`, intervalos por tipo) — la base no es "atacada", es **descubierta**.
- El motor de la agresión es el **RUIDO**: cada disparo crea un círculo que crece (`RadiusTimeCurve`); los zombies con sensibilidad lo oyen y van al origen por N segundos. El sniper es el más ruidoso (radio 2.5), la MG casi nada (0.8, desviación 1%). El Runner grita (radio 0.1, chance 100%) y atrae a otros.
- Stats reales: Normal 10HP/1DPS · Runner 35HP/vel 0.08/sens 0.45/siempre atraído · Curious 30HP/bias 0.8 (el explorador) · Big 100HP/3DPS · Armour 100HP+3armadura/5DPS/vel 0.03.
- **Las noches de sangre no suben stats — solo el bias** (0.15→0.75): los mismos zombies dejan de deambular y van directos a ti. Barato y aterrador.

### Oleadas — progresión elegante
- Ciclos de 5 noches (4 normales + BloodMoon), **34 ciclos predefinidos** (ciclo 1: 10→19→32 zombies; ciclo 8: 84→140) + bucle infinito con +8.
- La dificultad escala con **lo que construyes**: +15% zombies por muro, y las "recetas" de noche cambian por umbral de muros (0+, 20+, 85+, 170+...). Cada tipo spawnea solo en ciertas horas (Runner 3-7h) y a ratio fijo (zombies/hora).
- Las hordas dan puntos de skill al sobrevivirlas.

### Ciudadanos — A* real + Jobs por pasos
- `CitizenNavigation : AIPath` (A* Pathfinding Project). Jobs = lista de (posición, milisegundos) que los EDIFICIOS generan (patrón IJobLocation): la mina, la granja, el muro. Progreso persistido paso a paso (Realm).
- Cada ciudadano lleva recursos en la mano (`woodHeld`) y los entrega en depósitos.
- Dormir con tokens de litera: sin cama → evento letal.

### Defensas — tres selecciones de objetivo distintas
- **Torreta:** candidatos = zombies de SU muro (+adyacente). `prioridad = 3·precisión(dist)² + mult·prioridadTipo − ángulo/180` (fórmula extraída del ensamblado; mult 0.5 alertado vs 0.1 dormido). Cambia de objetivo solo si el nuevo es "suficientemente mejor" (histéresis).
- **Sniper:** `Shuffle + MaxBy(2·prioridadTipo − mismoMuro?)`. Reload 2s, aim 1s. Prioriza Armour(5/6) y Big(4/5).
- **KnifeFighter:** FSM enum de 7 estados, se cuelga del muro, 1 puñalada/1.5s, y un **procesador de asignación por muro** empareja zombies↔cuchilleros.

## Las 5 ideas robables
1. **Ruido como aggro:** el jugador fabrica su propia horda; armas silenciosas = estrategia.
2. **Enemigos sin pathfinding, aliados con pathfinding** — cientos de zombies baratos, pocos ciudadanos caros.
3. **Dificultad por construcción, no por tiempo** (más muros = más zombies) — el jugador controla su curva de riesgo.
4. **Variantes "BloodMoon" = mismos stats, bias alto** — el terror con un solo número cambiado.
5. **Balance en ScriptableObjects + Addressables** con ratios legibles ("zombies/hora por tipo en franja horaria").

## Estructura del repo (final-outposts/)
```
apk/final-outpost-2.3.39-free.apk      67 MB (APK free, sin tocar el de pago)
raw/                                   descomprimido (assets, libs) [grande, no commitear entero]
decompiled/il2cpp/                     dump.cs 42MB, DummyDll/, script.json [idem]
scripts/                               clases extraídas, disasm/*.asm, parsers reutilizables
assets/configs/*.json                  STATS REALES (zombies, ruido, sniper, noches, progresión)
assets/sprites/                        70 PNGs únicos (de 774 objetos escaneados; colisión de nombres) — copyright, repo privado
docs/                                  ENGINE.md · NPC_AI.md · ARQUITECTURA.md · RESUMEN.md
```
Regla respetada: sin commits (el padre revisa y commitea). Nada fuera de final-outposts/.
