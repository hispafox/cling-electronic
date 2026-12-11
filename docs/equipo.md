# El equipo de agentes

| Agente | Qué hace | Puede escribir | Cuándo entra |
|---|---|---|---|
| `analista` | Convierte una petición en requisitos | Sí, en `docs/peticiones/` | Llega algo sin analizar |
| `desarrollador` | Implementa una tarea con sus pruebas | Sí | La especificación está aprobada |
| `verificador` | Comprueba lo que ha hecho otro | No | El desarrollador ha terminado |
| `documentador` | Pone al día el manual | Sí, en `docs/` | La tarea está aprobada |
| `revisor-electronico` | Esquema, cálculos y protecciones | No | Cambia la electrónica |
| `revisor-mecanico` | Piezas móviles, materiales y calor | No | Cambia la mecánica |
| `revisor-calidad` | Requisitos, ensayos y evidencias | No | Antes de cerrar una versión |

| Habilidad | Qué entrega |
|---|---|
| `/matriz-trazabilidad` | La matriz en Excel |
| `/informe-revision` | La revisión en Word |
| `/revision-en-equipo` | La revisión de los tres especialistas, en un solo Word |
| `/issues-desde-prd` | Los issues de GitHub, desde la especificación |
| `/construir-tarea` | Una tarea hecha, comprobada y documentada |

## Lo que decide una persona

Aprobar la especificación, dar el visto bueno a un diseño, guardar un cambio y enviar un documento fuera del equipo.
