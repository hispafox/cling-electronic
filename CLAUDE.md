# cling-electronic: línea de pequeño electrodoméstico

Proyecto ficticio de formación. El producto en marcha es el P-101, una tostadora de dos ranuras, 230 V y 900 W, de Clase I.

## Dónde está cada cosa

- `docs/requisitos.md`: lo que el producto tiene que cumplir. Manda sobre el diseño.
- `docs/diseno.md`: el diseño eléctrico base, con sus cálculos, componentes y ensayos (sección 10).
- `docs/escandallo.md`: las piezas, sus proveedores y sus precios.
- `datos/matriz.csv`: una fila por requisito, con su ensayo y su estado. Separador `;`, UTF-8 con BOM.
- `datos/ejemplo/`: los seis productos de la línea, con sus requisitos, ensayos, piezas y hallazgos. Empieza por su `LEEME.md`.

## Cómo se trabaja aquí

- Cada requisito tiene un número fijo, `R-01`, `R-02`… Un número retirado no se reutiliza.
- Cada afirmación lleva su sección: «diseño, 7.2». Sin sección, es una suposición y se escribe como tal.
- Lo marcado `[sin verificar]` sigue marcado hasta que una persona lo confirme contra la norma o la hoja de datos.
- Si un dato falta, escribe «a definir por el equipo». No lo rellenes.
- Los documentos no se corrigen sin preguntar: primero se enseña el hallazgo y después se decide.
- Una revisión de Claude ayuda a encontrar cosas. El visto bueno lo da una persona del equipo.

## Estados de la matriz

- `Con ensayo`: hay un ensayo en la sección 10 que comprueba ese requisito.
- `Parcial`: el ensayo comprueba solo una parte.
- `Sin ensayo`: no hay ninguno.
