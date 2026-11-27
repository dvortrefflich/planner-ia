# PROGRESO — Planner con IA

## Fase actual
Fase 0 · Planificación como PM

## Último paso completado
Repo `planner-ia` creado en GitHub (público, README + .gitignore VisualStudio) y clonado en C:\dev\planner-ia. PROGRESO.md movido dentro del repo (aún sin commit).

## Siguiente paso
Primer commit (git add + git commit) y primer push a GitHub (pedirá iniciar sesión) → PRD de una página.

## Dudas pendientes
- Repasar el PATH: explicar con mis palabras por qué git no funcionaba en VS Code y por qué se arregló al reiniciar.

## Conceptos aprendidos
- SDK (kit para fabricar software) vs runtime (solo para ejecutarlo).
- Git (historial local) vs GitHub (alojamiento en la nube + PRs, issues, Projects, Actions). Commit = Git; PR = GitHub.
- Git es una herramienta de línea de comandos; Git Bash/CMD/GUI son solo formas de acceder a ella.
- git config --global: nombre y email que firman los commits.
- Leer un log: fecha/hora + nivel ([info], [warn], [error]).
- Leer un error: la primera línea dice qué pasa; el nombre técnico es lo que se busca en Google.
- PATH: lista de carpetas donde Windows busca comandos; cada programa la copia al abrirse → reiniciar tras instalar.
- Repositorio = carpeta + historial. Remoto (GitHub, "origin") vs local (mi ordenador). clone = traer el repo por primera vez.
- La carpeta oculta .git ES el repositorio (historial, ramas, conexión con origin).
- git status: rama actual, si estoy al día con origin, y si hay cambios. "Working tree clean" = sin cambios. "Untracked" = archivo nuevo que Git aún no vigila.
- .gitignore: lista de archivos que Git ignora (como Library/ en Unity).
- Git también se puede usar de forma visual (panel Source Control de VS Code, Ctrl+Shift+G; o GitHub Desktop). Los botones ejecutan los mismos comandos por debajo. Plan: primera vez con comandos, mirando el panel a la vez.

## Decisiones tomadas
- Windows como sistema de desarrollo.
- Cloud: Azure (Azure Container Apps), porque es la que usa mi equipo en Publicis.
- Portátil personal → Docker Desktop gratis para uso personal.
- Proyecto en C:\dev (ruta sin espacios; mi carpeta de usuario tiene un espacio).
- Sin GitHub Copilot: el código lo escribo yo para aprender.
- Repo público: portfolio visible, protección de main gratis. Riesgo asumido: nunca subir secretos (→ futuro ADR).
