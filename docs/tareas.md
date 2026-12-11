# Tareas del cuaderno de proyecto

En orden. Cada una se puede revisar por separado y termina con sus pruebas en verde.

| N.º | Tarea | Funciones | Depende de |
|---|---|---|---|
| T-01 | Proyectos, requisitos y ensayos guardados en SQLite, con las reglas RN-01 a RN-04 | F-02, F-03 | |
| T-02 | Importar la matriz en CSV | F-01 | T-01 |
| T-03 | La pantalla con la lista, el recuento y los filtros | F-02 | T-02 |
| T-04 | La ficha: asignar ensayo, anotar resultado y cambiar la cobertura | F-03 | T-03 |
| T-05 | Descargar la matriz en Excel | F-05 | T-02 |
| T-06 | Apuntar y decidir hallazgos | F-04 | T-01 |
| T-07 | Descargar la revisión en Word | F-06 | T-06 |
| T-08 | Ver todos los productos a la vez | F-07 | T-07 |
| T-09 | Trabajar con la aplicación desde Claude | F-08 | T-08 |

T-05 y T-06 no se tocan entre sí: pueden ir a la vez, cada una con su agente y en su rama.
