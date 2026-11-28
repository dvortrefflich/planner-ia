# PROGRESO — Planner con IA

## Fase actual
Fase 1 · API + SQL en local (sin empezar)

## Último paso completado
✅ Fase 0 cerrada:
- Herramientas: Git, .NET 10 SDK, VS Code + C# Dev Kit.
- Repo público `planner-ia` con PRD (docs/PRD.md) y estrategia de ramas en el README.
- Proyecto `src/Planner.Api` con endpoint GET / funcionando en local.
- Backlog en GitHub Projects: issues por fase (épicas), milestones v1/v2, vistas Board/Table/Roadmap con Start/Target/Closing date.
- Primera rama + primera PR (#12) mergeada.

## Siguiente paso
Fase 1: instalar Docker Desktop y levantar PostgreSQL en un contenedor.

## Dudas pendientes
-

## Conceptos aprendidos
### Herramientas
- SDK (fabricar software) vs runtime (solo ejecutarlo).
- PATH: lista de carpetas donde Windows busca programas; cada programa la copia al abrirse → reiniciar tras instalar.
- Workspace de VS Code = carpeta abierta. Abrir siempre C:\dev\planner-ia.
- Ctrl+Shift+P (paleta de comandos), Ctrl+P (buscar archivos), Ctrl+Shift+V (vista previa Markdown).
- Prefiero aprender por la interfaz; los comandos solo para reconocerlos.

### Git y GitHub
- Git (historial local) vs GitHub (nube + PRs, issues, Projects, Actions).
- Repositorio = carpeta + historial; .git ES el repositorio. Remoto = origin. clone = traerlo por primera vez.
- add (staging) → commit (foto en local) → push (subir). Sin push, si se rompe el portátil, se pierde.
- Sync Changes = pull + push. Publish Branch = crear la rama en GitHub + push.
- Letras: U (untracked), A (added), M (modified). main* = cambios sin commit.
- Diff: mirarlo SIEMPRE antes de descartar o hacer commit. Discard Changes no se puede deshacer.
- Commit: corto, imperativo, qué cambia. Un commit = un cambio con sentido.
- .gitignore: nombres/patrones, no contenido. Comentarios (#) solo al inicio de línea. Solo afecta a archivos NO trackeados; si ya están en un commit → git rm --cached + .gitignore.
- Quitar un archivo de un commit: antes del commit (Unstage), commit sin push (Undo Last Commit), ya pusheado (fix forward). Un secreto subido se ROTA, no basta con borrarlo.
- Rama = línea de trabajo paralela. Merge = fusionarla de vuelta. Merge commit = punto de unión en el Graph.
- PR = petición para mergear una rama en main (base). NO es un deploy. La PR sigue a la rama: los nuevos push la actualizan solos.
- Conflicto de merge: dos ramas cambian las mismas líneas → hay que resolverlo a mano.
- Issues y PRs comparten numeración (#12).
- "Trackeado" = Git ya lo vigila (está en un commit).

### Gestión del proyecto
- PRD = qué y por qué (nunca cómo). Roadmap = versiones a alto nivel. Backlog = WBS viva y priorizada.
- Waterfall (plan grande y fijo) vs agile (documentos pequeños y vivos).
- GitHub: Issue = ticket; Milestone = release (v1/v2); Project = tablero (vista sobre los issues).
- Épicas al inicio; desglose en tareas al empezar cada fase.
- AuthN (autenticación: ¿puedes entrar?) vs AuthZ (autorización: ¿qué datos puedes ver?).

### .NET y la API
- Producto ≠ proyecto. Solution = producto (lista de proyectos). Proyecto = pieza compilada por separado.
- .sln/.slnx, .csproj, Program.cs, appsettings(.Development).json, launchSettings.json.
- bin/ y obj/: generados al compilar, no se suben. En Git va lo que escribe una persona.
- API = torre de control: front, Postman y Claude Desktop hablan con ella por endpoints; solo ella habla con la base de datos.
- app.MapGet("/", ...) = endpoint GET en la ruta "/". URL = protocolo + máquina + puerto + ruta. localhost = este ordenador. 404 = endpoint no existe.
- Connection string = dirección + credenciales de una base de datos. Nunca en el repo.

### Errores y logs
- Log: fecha/hora + nivel ([info], [warn], [error], fatal). Error: la primera línea dice qué pasa.
- Archivo bloqueado → un proceso lo usa. PID = DNI de un proceso. Proceso zombie → Administrador de tareas.
- "En mi máquina funciona" → "¿funciona en una build limpia / en el CI?"

### Docker
- Imagen = plantilla (prefab), se descarga de Docker Hub. Contenedor = instancia en marcha; se enciende/apaga (Docker Desktop → Containers).
- docker-compose.yml = configuración del entorno Dev como código: cualquiera lo levanta con "Compose Up".
- YAML: nombre: valor; la indentación indica jerarquía (como la Hierarchy de Unity).
- Puerto 5432 = puerta de Postgres. Volumen = "disco externo": los datos sobreviven aunque se borre el contenedor.
- Versión fija (postgres:17), nunca latest.
- Variables de entorno: ${...} en el compose, valores reales en .env (ignorado por Git).
- Docker en mi portátil = mi taller (Dev). Los usuarios nunca lo tocan: en Prod la API va en Azure y la BBDD en Neon.

### Git (lo aprendido hoy)
- Mi main local y el main de GitHub (origin/main) son copias distintas; solo se igualan con push/pull. Git es distribuido.
- Una rama es solo una etiqueta que señala un commit.
- Antes de crear archivos, comprobar que VS Code tiene abierta C:\dev\planner-ia (título de la ventana).
- Para crear una PR hay que tener la sesión iniciada en GitHub en el navegador.

### EF Core y base de datos
- ORM (EF Core) = traductor entre objetos C# y tablas SQL. Como serializar a JSON, pero a filas.
- Entidad = clase que representa una fila. Propiedades { get; set; } → columnas (los campos sin get/set no cuentan).
- Id = clave primaria (el DNI de cada fila). ProjectId = clave foránea (el puente entre tablas).
- ? = puede estar vacío (null) → columna opcional.
- No llamar Task/TaskStatus a mis clases: ya existen en C#.
- DbContext = el "responsable" de la base de datos; DbSet = cada tabla.
- Program.cs: builder (preparar/registrar herramientas) → app (funcionar). AddDbContext = inyección de dependencias.
- Connection string = dirección + credenciales. En Dev: User Secrets (fuera del repo). El código solo pide "Planner"; cada entorno la guarda en su sitio.
- NuGet = gestor de paquetes de .NET. "Latest" no siempre es lo correcto: versión compatible con mi .NET (10.x).
- Migración = control de versiones de la estructura de la BBDD. Up() aplica, Down() deshace. migrations add (escribe la receta) → database update (la ejecuta).
- Un "fail" en un log no siempre es un error real: leer qué falló y cómo termina.
- Si la interfaz y la fuente no coinciden, preguntar a la fuente (git status, SQL).
- Conocimiento general (clases, herencia) vs específico de una librería (se consulta en la documentación) → ramp-up al estimar.

## Decisiones tomadas
- Windows; cloud Azure (Container Apps); portátil personal → Docker Desktop gratis.
- Proyecto en C:\dev\planner-ia (ruta sin espacios).
- Sin GitHub Copilot.
- Repo público (portfolio + protección de main gratis). Riesgo: nunca subir secretos (→ ADR).
- FASES.md fuera del repo vía .gitignore.
- Código en src/; tests en otra carpeta (Fase 2).
- El Hola mundo es el primer endpoint real de la API.
- El PRD lo redacta el mentor; yo debo saber explicar sus decisiones clave (1 usuario sin login, LLM antes que front, criterio de terminado comprobable).
- Multiusuario con login → v2 (estimado +10-15 h, 30-40 % del proyecto; riesgo de seguridad).
- Estrategia de ramas: GitHub Flow. Prefijos feature/, fix/, docs/, chore/. Ramas cortas, se borran tras el merge.
- Backlog: épicas por fase, milestones v1/v2, Roadmap con Start/Target date (Closing date manual).
- StartingDate → v2 (toca filtros, IA y frontend).
- Nombres TaskItem / TaskItemStatus para evitar choques con C#.
- Paquetes EF Core en versión 10.x (compatibles con .NET 10 LTS).