# Las pantallas

Tres pantallas diseñadas en Claude Design con los datos de `datos/matriz.csv` y `revisiones/diseno.md`. Son la referencia de las tareas T-03, T-04 y T-06.

| Pantalla | Imagen | Para copiar medidas y colores |
|---|---|---|
| Requisitos, con su recuento y sus filtros | `1-requisitos.png` | `1-requisitos.html` |
| Ficha de un requisito | `2-ficha.png` | `2-ficha.html` |
| Revisión y decisión de los hallazgos | `3-revision.png` | `3-revision.html` |

El HTML enseña el aspecto y no hace nada: los filtros y los botones se programan en React. Si el diseño y la especificación no coinciden, manda la especificación.

La aplicación cambia dos cosas de la ficha: su pestaña solo sale con un requisito abierto, y la tabla de ensayos lleva una columna más, «Anotar», con el botón para apuntar el resultado.

En la revisión, el número de cada hallazgo es un enlace que abre su detalle, y el detalle enseña también el tipo. Al decidirlo, la decisión ocupa el sitio del formulario.

La lista de productos no está en el diseño. Usa las mismas tablas, filtros y colores que las otras tres.
