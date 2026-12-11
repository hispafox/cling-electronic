# El equipo de agentes

| Agente | Qué hace | Puede escribir | Cuándo entra |
|---|---|---|---|
| `encargado` | Hace los cambios del día a día | Sí | Por defecto |
| `coordinador` | Reparte la ruta completa y para en cada puerta | No | Hay una señal dura o algo por decidir |
| `analista` | Convierte una petición en requisitos | Sí, en `docs/peticiones/` | Llega algo sin analizar |
| `arquitecto` | Diseña y registra decisiones | Sí, en `docs/` | El análisis está cerrado |
| `especificador` | Escribe qué tiene que pasar, caso por caso | Sí, en `docs/` | Las decisiones están aceptadas |
| `planificador` | Parte la especificación en tareas | Sí, en `docs/` | La especificación está aprobada |
| `desarrollador` | Implementa una tarea con sus pruebas | Sí | La especificación está aprobada |
| `verificador` | Comprueba lo que ha hecho otro | No | El desarrollador ha terminado |
| `documentador` | Pone al día el manual | Sí, en `docs/` | La tarea está aprobada |
| `jefe-de-proyecto` | Lleva el trabajo de ingeniería y para en cada decisión | No | La petición es sobre el producto |
| `gestor-de-cambios` | Estudia a qué afecta un cambio | Sí, en `cambios/` | Alguien quiere cambiar algo |
| `ingeniero-de-ensayos` | Escribe protocolos y lee resultados | Sí | Falta un ensayo o llegan medidas |
| `compras` | Coste, plazos y proveedores | Sí, en `entregables/` | Cambia una pieza o se lanza una serie |
| `revisor-electronico` | Esquema, cálculos y protecciones | No | Cambia la electrónica |
| `revisor-mecanico` | Piezas móviles, materiales y calor | No | Cambia la mecánica |
| `revisor-calidad` | Requisitos, ensayos y evidencias | No | Antes de cerrar una versión |

Un ejemplo de uso de cada agente y cada habilidad: `GUIA-AGENTES-Y-SKILLS.md`. Cómo está montado y por qué: `ARQUITECTURA-AGENTES.md`. Las habilidades, con lo que lee y deja cada una: `skills-orquestacion.md`. Los procesos de ingeniería, de los requisitos a las entregas: `PROCESOS-DE-INGENIERIA.md`. Cuándo hace falta el equipo entero: `orquestacion/rutas.md`.

## Lo que decide una persona

Aprobar la especificación, dar el visto bueno a un diseño, guardar un cambio y enviar un documento fuera del equipo.
