# Cuaderno de proyecto: análisis

Una aplicación pequeña para que un equipo de ingeniería lleve el diseño de sus productos: qué tiene que cumplir cada uno, con qué ensayo se comprueba y qué se ha decidido en cada revisión.

Este documento explica el porqué. Lo que hay que construir está en `especificacion-app.md`, y el orden, en `tareas.md`.

## El problema

Hoy esto se lleva con un Word para el diseño y un Excel para la matriz. Funciona con una persona y un producto. Con más gente aparecen tres preguntas que cuesta contestar:

- ¿Qué requisitos siguen sin ensayo, en todos los productos?
- ¿Quién decidió esto, cuándo y por qué?
- ¿Cuál es la última versión del Excel?

La aplicación guarda los datos una vez y sigue entregando el Word y el Excel, que es lo que pide el sistema de calidad.

## Lo que sabemos, lo que suponemos y lo que hay que preguntar

| Confirmado | Supuesto | Por preguntar |
|---|---|---|
| El equipo trabaja con Word y Excel | Cabe en un ordenador o en una red local | ¿Cuántas personas la usarían a la vez? |
| El sistema de calidad pide registrar y trazar | Un requisito pertenece a un solo producto | ¿Se comparten requisitos entre productos? |
| Hay mecánica, electrónica, software y calidad | Cualquiera del equipo puede decidir un hallazgo | ¿Quién firma una decisión? |
| La matriz se entrega en Excel y la revisión en Word | Basta con la última versión de cada requisito | ¿Hay que conservar las versiones anteriores? |

Las preguntas de la derecha no frenan la primera entrega. La de las versiones sí cambiaría el modelo, así que es la primera que hay que hacer.

## Quién la usa

| Persona | Qué necesita | Qué hace en la aplicación |
|---|---|---|
| Diseño, mecánico o electrónico | Saber qué le falta por cerrar | Mantiene requisitos y contesta hallazgos |
| Calidad | Demostrar que todo está comprobado | Asigna ensayos, anota resultados y saca los documentos |
| Responsable del producto | Decidir con los datos delante | Mira el estado y decide los hallazgos |

## El recorrido

```mermaid
flowchart LR
    A[Importar la matriz] --> B[Ver los huecos]
    B --> C[Asignar ensayos]
    C --> D[Anotar resultados]
    D --> E[Revisar y apuntar hallazgos]
    E --> F{Decide una persona}
    F -->|cambia el diseño| B
    F -->|se acepta| G[Entregar Excel y Word]
```

## Los datos

```mermaid
erDiagram
    PROYECTO ||--o{ REQUISITO : tiene
    PROYECTO ||--o{ HALLAZGO : recibe
    REQUISITO ||--o{ ENSAYO : "se comprueba con"
    REQUISITO |o--o{ HALLAZGO : "puede afectar a"
    PROYECTO {
        int Id
        string Codigo "P-101, único"
        string Nombre
        string Fase
    }
    REQUISITO {
        int Id
        string Numero "R-01, único en el proyecto"
        string Texto
        string Origen
        string Seccion
        string Componentes
        string Cobertura "Con ensayo, Parcial o Sin ensayo"
        string QueFalta
    }
    ENSAYO {
        int Id
        string Metodo
        date Fecha
        string Resultado "Pendiente, Cumple o No cumple"
        string Evidencia
    }
    HALLAZGO {
        int Id
        string Numero "H-01, único en el proyecto"
        string Frase
        string Tipo
        string Gravedad "Bloquea, Corregir u Observación"
        string Donde
        string QueSeVe
        string Pregunta
        string Requisito "R-08, si afecta a uno"
        string Decision
        string DecididoPor
        datetime DecididoEl
    }
```

**Cobertura y resultado son dos cosas.** La cobertura dice si hay un ensayo que comprueba el requisito, y la pone una persona, porque «Parcial» es un juicio. El resultado dice qué salió al hacerlo, y lo calcula la aplicación.

## Reglas

| N.º | Regla | Por qué |
|---|---|---|
| RN-01 | El número de un requisito o de un hallazgo es único en su proyecto y no se reutiliza | Los documentos ya entregados lo citan |
| RN-02 | «Con ensayo» y «Parcial» exigen al menos un ensayo | Es el error que hoy pasa desapercibido en el Excel |
| RN-03 | «Parcial» exige decir qué falta | Si no, nadie sabe cómo cerrarlo |
| RN-04 | El resultado de un requisito es «No cumple» si falla algún ensayo, «Pendiente» si queda alguno por hacer y «Cumple» si han salido todos bien. Sin ensayos no hay resultado | Se mira primero lo que falla |
| RN-05 | Decidir un hallazgo guarda la decisión, quién la toma y cuándo | Es lo que se pregunta en una auditoría |
| RN-06 | Una importación entra entera o no entra, y dice en qué línea está el error | Media matriz engaña más que ninguna |
| RN-07 | El Excel y el Word salen de los mismos datos que la pantalla, con la fecha en que se crearon | Para saber de cuándo es una copia |

## Las pantallas

| Pantalla | Qué contesta | Acción principal |
|---|---|---|
| Requisitos | ¿Qué falta por comprobar? | Filtrar por cobertura y por origen |
| Ficha de un requisito | ¿Con qué se comprueba y qué salió? | Asignar un ensayo y anotar el resultado |
| Revisión | ¿Qué hay que decidir? | Decidir un hallazgo |
| Productos, en la tercera entrega | ¿Cómo va cada uno? | Entrar en un producto |

Las tres primeras están diseñadas en `docs/pantallas/`, hechas con Claude Design.

## La API

| Método y ruta | Para qué | Si algo va mal |
|---|---|---|
| `GET /api/proyectos` | Lista con su recuento por cobertura | |
| `POST /api/proyectos/{codigo}/importar` | Cargar la matriz en CSV | 400, con la línea y el motivo |
| `GET /api/proyectos/{codigo}/requisitos` | Lista, con filtros `cobertura` y `origen` | 404 si no existe el proyecto |
| `GET /api/proyectos/{codigo}/requisitos/{numero}` | La ficha, con ensayos y hallazgos | 404 |
| `PUT /api/proyectos/{codigo}/requisitos/{numero}` | Cambiar cobertura y qué falta | 400 si incumple RN-02 o RN-03 |
| `POST /api/proyectos/{codigo}/requisitos/{numero}/ensayos` | Añadir un ensayo | 400 |
| `PUT /api/ensayos/{id}` | Anotar resultado y evidencia | 404 |
| `GET /api/proyectos/{codigo}/hallazgos` | Lista por gravedad | 404 |
| `POST /api/proyectos/{codigo}/hallazgos` | Apuntar un hallazgo | 400 |
| `PUT /api/hallazgos/{id}/decision` | Decidirlo | 400 si falta la persona |
| `GET /api/proyectos/{codigo}/matriz.xlsx` | La matriz en Excel | 404 |
| `GET /api/proyectos/{codigo}/revision.docx` | La revisión en Word | 404 |

## Cómo se construye

```
src/Cuaderno.Api/        servidor en .NET 10, con una carpeta por función
src/cuaderno-web/        pantalla en React con TypeScript y Vite
pruebas/Cuaderno.Pruebas/  pruebas del servidor con xUnit
```

| Decisión | Por qué | Qué se descarta |
|---|---|---|
| API mínima, con una carpeta por función | Son doce rutas y se leen de un vistazo | Capas separadas en proyectos |
| SQLite con EF Core y migraciones | Es un fichero: se copia y se prueba sin instalar nada | Un servidor de base de datos, hasta que la usen varios equipos |
| Las reglas, en las clases del dominio | Se prueban sin base de datos ni pantalla | Ponerlas en las rutas o en React |
| CsvHelper para leer la matriz | Entiende las comillas y dice en qué línea está el error | Partir cada línea por el punto y coma |
| Scalar para ver y probar la API | Lee la descripción que genera el propio .NET, así que está siempre al día | Escribir la documentación a mano |
| Serilog para el registro | Escribe en la consola y en un fichero por día, y se configura sin tocar el código | El registro de .NET, que no guarda en fichero |
| Servidor MCP dentro de la propia API | Usa el mismo código que las rutas, así que las reglas son las mismas | Un programa aparte, que tendría que repetirlas |
| Claude no decide los hallazgos | Una decisión lleva el nombre de quien la toma (RN-05) | Dejar que los cierre con el nombre que le digan |
| ClosedXML para el Excel y Open XML SDK para el Word | Funcionan en el servidor, sin tener Office instalado | Automatizar Word y Excel |
| React Router para ir de una pantalla a otra | Cada ficha tiene su dirección y se puede enlazar | Guardar la pantalla abierta en una variable |
| La pantalla no repite las reglas | El servidor contesta con el motivo y la pantalla lo enseña | Validar dos veces |

## Qué se prueba

- **Las siete reglas**, una a una, con un caso que pasa y otro que no.
- **La importación** con `datos/matriz.csv`: 15 requisitos, 8 con ensayo, 3 parciales y 4 sin ensayo.
- **Los documentos**: se crean, se vuelven a abrir y se comparan con los datos.
- **Una lista vacía, un número repetido y un texto con punto y coma**, que es donde suelen fallar los CSV.

## Lo que puede salir mal

| Riesgo | Qué hacemos |
|---|---|
| Que crezca hasta ser un gestor de proyectos completo | La lista de lo que queda fuera se revisa antes de cada tarea |
| Que el Excel y la aplicación digan cosas distintas | El Excel sale de la aplicación y no se vuelve a importar a mano |
| Que se suban datos reales en una prueba | El repositorio solo lleva productos inventados |
| Que se dé por buena una revisión de un agente | Ningún agente puede decidir un hallazgo |

## Por entregas

1. **Primera**: importar, ver, filtrar y editar (T-01 a T-04).
2. **Segunda**: el Excel, los hallazgos y el Word (T-05 a T-07).
3. **Después**, si sirve: cargar los seis productos de `datos/ejemplo`, el coste de las piezas, los cambios, las no conformidades y el aviso de entregas.

La aplicación arranca con el P-101, sin requisitos, y con los cuarenta productos de `datos/cartera`. La matriz de `datos/matriz.csv` es la del P-101 y se importa desde la pantalla. Los datos de `datos/ejemplo` son para los laboratorios de Excel y no entran en la aplicación.
