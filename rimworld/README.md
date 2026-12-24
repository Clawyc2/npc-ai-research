# RimWorld Alpha 6 (0.6.532, 2014) — código C# decompilado

Fuente: build DRM-free de la época (de archive.org, item rimworld-alpha-5-6).
Mono sin ofuscar → decompilado con ILSpy: 1,465 archivos .cs + Assembly-CSharp.dll.

CAVEAT de versión: Alpha 6 (2014). El RimWorld moderno (1.x) evolucionó
mucho el contenido, pero la ARQUITECTURA de IA es la misma base:
ThinkTree/JobGiver, WorkGivers con prioridades, Job system, needs.
Marcar diferencias conocidas de versión en los docs.

Archivos clave esperados: Verse.AI (Job, JobGiver, ThinkNode),
WorkGivers, Pawn, Needs, Toils.
