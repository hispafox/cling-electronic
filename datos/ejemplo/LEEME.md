# Datos de ejemplo

Seis productos inventados, con todo lo que deja un proyecto por el camino. Productos, proveedores, precios y medidas son ficticios.

| Fichero | Una fila por… | Se une con |
|---|---|---|
| `proyectos.csv` | Producto, con su fase y su fecha de entrega | |
| `requisitos.csv` | Requisito, con su límite y su unidad | `Proyecto` |
| `ensayos.csv` | Medida de una muestra | `Requisito` |
| `componentes.csv` | Pieza, con precio, proveedor y existencias | `Proyecto`, `Proveedor` |
| `proveedores.csv` | Proveedor, con su plazo | `Proveedor` |
| `hallazgos.csv` | Hallazgo de una revisión | `Requisito` |
| `cambios.csv` | Petición de cambio de una pieza | `Pieza` |
| `no-conformidades.csv` | No conformidad, con su causa y su coste | `Referencia` |
| `entregas.csv` | Documento o hito que hay que entregar | `Proyecto` |

Separador `;`, coma decimal y fechas `dd/mm/aaaa`: se abren en Excel con doble clic. La fecha de «hoy» en los datos es el 11/12/2026.

Para volver a crearlos: `python scripts/generar_datos.py datos/ejemplo`. Siempre salen iguales.
