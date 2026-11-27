# PROGRESO — Planner con IA

## Fase actual
Fase 0 · Planificación como PM

## Último paso completado
- Primer ciclo completo add → commit → push.
- FASES.md (chuleta personal) ignorado vía .gitignore, tras corregir dos errores (contenido pegado en .gitignore; comentario a mitad de línea).
- Proyecto Planner.Api creado en src/ (plantilla ASP.NET Core Empty) con un endpoint GET / que responde un saludo. Funciona en local (F5) y está subido a GitHub.

## Siguiente paso
PRD de una página → backlog en GitHub Projects → estrategia de ramas.

## Dudas pendientes
- Explicar con mis palabras: solution vs proyecto vs endpoint.

## Conceptos aprendidos
### Herramientas
- SDK (kit para fabricar software) vs runtime (solo para ejecutarlo).
- PATH: lista de carpetas donde Windows busca programas; cada programa la copia al abrirse → reiniciar tras instalar.
- Workspace de VS Code = la carpeta abierta. Abrir siempre C:\dev\planner-ia (File → Open Folder) para que panel y terminal apunten al repo.
- Paleta de comandos: Ctrl+Shift+P. Buscar archivos: Ctrl+P.
- Prefiero aprender por la interfaz (UX); los comandos solo para reconocerlos, no para memorizarlos.

### Git y GitHub
- Git (historial local) vs GitHub (nube + PRs, issues, Projects, Actions). Commit = Git; PR = GitHub.
- Repositorio = carpeta + historial. La carpeta oculta .git ES el repositorio. Sin .git → "fatal: not a git repository".
- Remoto (GitHub, "origin") vs local. clone = traer el repo por primera vez.
- add (staging: elegir qué entra en la foto) → commit (guardar la foto en local) → push (subirla a GitHub). Sin push, si se rompe el portátil, se pierde.
- Sync Changes = pull (bajar lo nuevo) + push (subir lo mío).
- git status: "ahead of origin/main by 1 commit" = commits sin subir; "up to date" = igual que GitHub; "working tree clean" = sin cambios.
- Letras del panel: U (untracked), A (added), M (modified). main* = cambios sin commit.
- Historial: sección Graph, Timeline, "X commits" en GitHub. Hash = DNI de un commit. Una versión del historial es de solo lectura.
- Diff: comparación antes/después (rojo = quitado, verde = añadido). Mirarlo SIEMPRE antes de descartar o hacer commit.
- Discard Changes borra cambios sin commit para siempre: no se puede deshacer.
- Mensaje de commit: corto, imperativo, qué cambia ("Añade…", "Corrige…"). Un commit = un cambio con sentido.
- .gitignore: lista de NOMBRES/patrones de archivos que Git ignora, no contenido. Comentarios (#) solo al inicio de línea.
- Fix forward: corregir con un commit nuevo. Lo que se sube a un repo público queda en el historial.

### .NET y la API
- Producto ≠ proyecto. Solution = el producto entero (lista de proyectos). Proyecto = pieza que se compila por separado (Api, Web, Tests, Mcp), como cliente/servidor de un juego multijugador.
- Archivos: .sln/.slnx (solution), .csproj (ficha del proyecto: versión de .NET, tipo, paquetes NuGet), Program.cs (punto de entrada y endpoints), appsettings.json (configuración), appsettings.Development.json (ajustes solo de Dev), launchSettings.json (cómo arrancar en local: puerto, entorno).
- bin/ (programa compilado) y obj/ (archivos intermedios): se generan al compilar, no se suben. Regla: en Git va lo que escribe una persona, no lo que genera una máquina.
- Compilar (build) + ejecutar (run) = el Play de Unity (F5). Parar con Shift+F5.
- API = programa que espera peticiones. Endpoint = una "ventanilla" con dirección y función. Front, Postman y Claude Desktop hablan con la API; nunca con la base de datos directamente.
- URL = protocolo (http/https) + máquina (localhost = este ordenador) + puerto (:5139, la "puerta") + ruta (/ = endpoint).
- 404 = ese endpoint no existe.

### Leer errores y logs
- Log: fecha/hora + nivel ([info], [warn], [error], fatal).
- Error: la primera línea dice qué pasa; el nombre/código técnico es lo que se busca en Google. En bloques largos, separar errores (severity 8) de avisos y reintentos (severity 4).
- Archivo bloqueado ("is open in another program" / "locked by"): un proceso lo está usando. PID = DNI de un programa en marcha. Proceso zombie = ejecución vieja que sigue viva → Administrador de tareas (Ctrl+Shift+Esc) → Finalizar tarea. Plan B para mover: copiar en vez de cortar.
- "En mi máquina funciona" → preguntar: "¿funciona en una build limpia / en el CI?"

## Decisiones tomadas
- Windows como sistema de desarrollo.
- Cloud: Azure (Azure Container Apps), porque es la que usa mi equipo en Publicis.
- Portátil personal → Docker Desktop gratis para uso personal.
- Proyecto en C:\dev\planner-ia (ruta sin espacios; mi carpeta de usuario tiene un espacio).
- Sin GitHub Copilot: el código lo escribo yo para aprender.
- Repo público: portfolio visible, protección de main gratis. Riesgo asumido: nunca subir secretos (→ futuro ADR).
- FASES.md es una nota personal: fuera del repo vía .gitignore.
- Estructura: código en src/ (src/Planner.Api); los tests irán en otra carpeta (Fase 2).
- El "Hola mundo" es el primer endpoint de la API real, no un experimento aparte: se queda y evolucionará en la Fase 1.