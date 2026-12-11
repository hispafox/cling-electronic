# La cartera grande

Cuarenta electrodomésticos inventados, de P-201 a P-240, con todo su historial. Sirve para probar con volumen: filtrar, agrupar, comparar y hacer informes.

| Fichero | Filas | Una fila por… | Se une con |
|---|---|---|---|
| `productos.csv` | 40 | Producto, con su fase, su responsable y su coste objetivo | |
| `requisitos.csv` | 1.400 | Requisito, con su límite, su cobertura y lo que falta | `Producto` |
| `ensayos.csv` | 3.614 | Medida de una muestra, con su informe | `Producto` y `Requisito` |
| `componentes.csv` | 1.200 | Pieza, con precio, proveedor y existencias | `Producto`, `Proveedor` |
| `proveedores.csv` | 38 | Proveedor, con su plazo y su valoración | `Proveedor` |
| `hallazgos.csv` | 906 | Hallazgo, con su pregunta y su decisión si la tiene | `Producto` y `Requisito` |
| `cambios.csv` | 425 | Petición de cambio | `Referencia` |
| `no-conformidades.csv` | 373 | No conformidad, con su causa y su coste | `Referencia` |
| `entregas.csv` | 280 | Documento o hito que hay que entregar | `Producto` |

Separador `;`, coma decimal y fechas `dd/mm/aaaa`. La fecha de «hoy» es el 11/12/2026.

Los números de requisito se repiten de un producto a otro: para unir tablas hacen falta las dos columnas, `Producto` y `Requisito`.

Los laboratorios usan `datos/ejemplo/`, que tiene seis productos y resultados conocidos. Esta cartera es para practicar por tu cuenta.

Para volver a crearla: `python scripts/generar_cartera.py datos/cartera`.
