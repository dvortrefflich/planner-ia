# PRD — Planner con IA (v1)

## Problema
Gestionar tareas personales es tedioso, y lo más difícil es el primer paso: dividir un objetivo grande ("preparar un portfolio") en tareas concretas.

## Usuario
Una sola persona (yo). Sin login, sin multiusuario.

## Objetivos
- **Producto:** crear y gestionar tareas agrupadas en proyectos, y pedir a una IA que proponga tareas a partir de un objetivo.
- **Aprendizaje (el objetivo real):** recorrer el ciclo completo del software —API, base de datos, tests, CI/CD, cloud, LLM y MCP— para entender cómo encaja todo y comunicarme con ingenieros.

## Historias de usuario
1. Como usuario, quiero crear, editar, completar y borrar tareas para llevar el control de lo que tengo que hacer.
2. Como usuario, quiero agrupar las tareas en proyectos para separar los distintos ámbitos.
3. Como usuario, quiero filtrar las tareas por hoy, esta semana o atrasadas para saber qué es urgente.
4. Como usuario, quiero escribir un objetivo y que la IA me proponga tareas, para no empezar desde cero.
5. Como usuario, quiero revisar las tareas que propone la IA y guardarlas todas con un clic.
6. Como usuario, quiero preguntarle a Claude Desktop qué tengo atrasado sin abrir la app.

## Fuera de alcance (v2)
- **Producto:** calendario, drag & drop, tareas recurrentes, notificaciones, multiusuario, diseño visual.
- **Técnico (solo se explica, no se construye):** login real (OAuth), Kubernetes, microservicios, API gateway, caché, RAG, bases de datos vectoriales.

## Requisitos no funcionales
- **Coste:** 5–15 € en total, máximo absoluto de dos cifras. Solo capas gratuitas. Alerta de presupuesto de 5 € en Azure. Ningún recurso con coste fijo mensual. LLM con crédito prepagado y límite de gasto.
- **Seguridad:** API protegida con API key. Secretos nunca en el código (GitHub Environments + Azure).
- **Entornos:** Dev (local, Docker), Staging (automático al hacer merge a main), Prod (al crear una release, con aprobación manual).
- **Calidad:** main protegida; solo entra código por PR con los tests en verde.
- **IA:** salida en JSON validada, límite de tokens por llamada, gestión de errores (timeout, JSON inválido, proveedor caído) y evals con 10 objetivos de prueba.

## Criterio de terminado
1. Abro la URL de producción, pido a la IA que planifique un objetivo, guardo las tareas y le pregunto a Claude Desktop "¿qué tengo atrasado?". Todo funciona.
2. Puedo explicar sin notas el recorrido completo de una tarea, desde el botón hasta la base de datos.

## Riesgos
| Riesgo | Mitigación |
|---|---|
| Coste inesperado en cloud o LLM | Solo capas gratuitas, alerta de 5 €, límite de gasto en el LLM, avisar antes de cada paso con coste |
| Scope creep (ir añadiendo cosas) | Todo lo nuevo va al backlog como v2 |
| Filtrar un secreto en el repo público | Secretos solo en GitHub Environments y Azure; revisar el diff antes de cada commit |
| Bloquearme en lo técnico y abandonar | Pasos pequeños, sesiones que cierran algo, PROGRESO.md para retomar |

## Flujo de trabajo
- Estrategia de ramas: **GitHub Flow**.
- `main` siempre funciona y se despliega automáticamente a Staging.
- Cada cambio se hace en una rama corta (`feature/`, `fix/`, `docs/`, `chore/`) y entra en `main` mediante Pull Request.
- Producción se despliega al crear una release (v1.0, v1.1…), con aprobación manual.