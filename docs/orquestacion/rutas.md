# Rutas y puertas

## Señales duras

Un cambio que toque algo de esto va por la ruta completa, aunque sea de una línea:

- Seguridad de las personas: protecciones, tensiones, temperaturas o piezas móviles.
- Un requisito aprobado, o el ensayo que lo comprueba.
- El modelo de datos o un documento que ya se ha entregado fuera.
- Una decisión que ya está escrita en `docs/decisiones/`.

## Ruta ligera

Para lo que se entiende y no tiene ninguna señal dura. Lo hace el `encargado`, lo cierra con sus pruebas y lo mira una persona.

## Ruta completa

Se entra por el primer paso cuya pregunta siga sin contestar. `<f>` es `docs/<funcionalidad>/`.

| Paso | Pregunta | Quién | Deja | Puerta | La abre | Si no se abre |
|---|---|---|---|---|---|---|
| Análisis | ¿Qué hace falta? | `analista` | `docs/peticiones/` | Las preguntas que bloquean tienen respuesta escrita | Una persona | Se pregunta a quien lo pidió, y se espera |
| Diseño | ¿Cómo se resuelve? | `arquitecto` | `<f>/diseno.md` y sus decisiones en Propuesta | Las decisiones pasan a Aceptada | Una persona | Vuelve al arquitecto, con lo que falta |
| Especificación | ¿Qué tiene que pasar, caso por caso? | `especificador` | `<f>/especificacion.md` | Aprobada | Una persona | Vuelve al especificador |
| Plan | ¿En qué orden? | `planificador` | `<f>/tareas.md` | Cada caso tiene una tarea | Automática | Se completa el plan |
| Issues | ¿Quién lo lleva? | `/issues-desde-prd` | Los issues en GitHub | Aprobados con el borrador delante | Una persona | Se corrige el borrador |
| Construcción | ¿Funciona? | `desarrollador` | Código y pruebas | Compila y pasan todas las pruebas | Automática | Corrige, con dos intentos como mucho |
| Verificación | ¿Hace lo que se pidió? | `verificador` | Un veredicto por condición | `Aprobado` | Otro agente | Vuelve al desarrollador, con las filas que fallan |
| Manual | ¿Se entiende? | `documentador` | `docs/manual.md` | Alguien lo sigue sin ayuda | Una persona | Se corrige el manual |
| Cierre | ¿Se guarda? | Una persona | El pull request | Revisado | Una persona | Se queda en borrador |

## Qué hace buena a una puerta

Que esté escrito qué se comprueba, quién lo mira y qué pasa si no se cumple. Una puerta que se abre siempre es un adorno.

## Ejemplos del proyecto

| Petición | Ruta | Por qué |
|---|---|---|
| Cambiar «Descargar» por «Descargar Excel» en un botón | Ligera | Se entiende y no toca nada más |
| Añadir la columna «Responsable» a la matriz | Completa, desde la especificación | Cambia el modelo de datos y el documento que se entrega |
| Subir la potencia de 900 a 1.100 W | Completa, desde el diseño | Es seguridad, y cambia los cálculos |
