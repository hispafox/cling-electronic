# Las habilidades y su orden

Una habilidad describe **cómo** se hace algo. No decide cuándo: eso lo hace un agente, o tú con `/nombre`. Este documento dice cuáles hay, qué necesita cada una y qué deja.

## 0. Agentes y habilidades

```mermaid
flowchart LR
    T([Tú]) --> C[coordinador]
    C --> D[desarrollador]
    C --> V[verificador]
    D -->|usa| H1[dominio]
    D -->|usa| H2[base-de-datos]
    D -->|usa| H3[rutas-de-api]
    D -->|usa| H4[documentos-office]
    D -->|usa| H5[pantalla-react]
    H1 & H2 & H3 & H4 & H5 --> K[(Código y pruebas)]
    V -->|lee| K
```

## 1. Catálogo

Con un ejemplo de cada una, en `GUIA-AGENTES-Y-SKILLS.md`.

Hay dos familias: las que hacen el trabajo de ingeniería y las que construyen la aplicación. Las primeras, proceso a proceso, están en `PROCESOS-DE-INGENIERIA.md`.

### Para el trabajo de ingeniería

| Habilidad | Lee | Deja |
|---|---|---|
| `/matriz-trazabilidad` | `docs/requisitos.md` y la sección 10 de `docs/diseno.md` | `datos/matriz.csv` y `entregables/matriz-trazabilidad.xlsx` |
| `/informe-revision` | El documento que le digas y los que cita | `revisiones/<documento>.md` y `entregables/<documento>-revision.docx` |
| `/revision-en-equipo` | Lo que ha cambiado y los tres revisores | Un solo informe, con quién vio cada cosa |
| `/requisitos-desde-documentos` | Los documentos del producto | `docs/requisitos.md` y su Word |
| `/protocolo-de-ensayo` | Un requisito y su sección del diseño | `entregables/ensayos/<requisito>-protocolo.docx` |
| `/gestion-de-cambios` | Una petición, en una frase | `cambios/C-NNN-<nombre>.md` y su Word |
| `/no-conformidades` | El registro de no conformidades | `entregables/no-conformidades.xlsx` |
| `/escandallo` | Piezas y proveedores | `entregables/<producto>-escandallo.xlsx` |
| `/seguimiento-de-entregas` | El calendario de entregas | Un aviso por responsable, sin enviar |
| `/memoria-de-calculo` | Qué hay que calcular y sus datos | `entregables/calculos/<nombre>.docx` |
| `/informe-de-producto` | El código del producto | `entregables/<código>-informe.docx` |
| `/control-documental` | Los documentos de `docs/` que han cambiado | El bloque con código, versión, fecha y cambio |

### Para decidir qué se construye

| Habilidad | Lee | Deja |
|---|---|---|
| `/issues-desde-prd` | `docs/especificacion-app.md` y `docs/tareas.md` | `docs/issues/` y los issues en GitHub |
| `/estimar-tareas` | `docs/tareas.md` | `entregables/estimacion.xlsx` |
| `/nueva-funcion` | La especificación | La lista de capas que toca, en orden |

### Para construir

| Habilidad | Lee | Deja |
|---|---|---|
| `dominio` | Las reglas de `docs/analisis-app.md` | Las clases con sus reglas, y sus pruebas |
| `base-de-datos` | El dominio | La configuración y la migración |
| `rutas-de-api` | La tabla de la API y el dominio | Las rutas y sus pruebas |
| `documentos-office` | F-05, F-06 y los datos | El Excel y el Word de la aplicación |
| `pantalla-react` | `docs/pantallas/` y las rutas | La pantalla y sus pruebas |
| `/construir-tarea` | `docs/tareas.md` | Una tarea construida, verificada y documentada |
| `/plan-pruebas` | Los criterios de `docs/issues/` | `entregables/plan-pruebas.xlsx` |
| `/mensaje-de-commit` | Los cambios sin guardar | El mensaje, para que lo apruebes |

Aparte están `docx`, `pdf`, `pptx` y `xlsx`, de Anthropic, que saben crear esos ficheros. Van en este repositorio con su licencia: mira `TERCEROS.md`.

## 2. El orden

```mermaid
flowchart TD
    A[Análisis y especificación<br/>docs/analisis-app.md · docs/especificacion-app.md] --> I[issues-desde-prd<br/>docs/issues]
    I --> D[dominio<br/>Requisito.cs · Hallazgo.cs]
    D --> B[base-de-datos<br/>BaseDeDatos.cs · Migraciones]
    B --> R[rutas-de-api<br/>…Rutas.cs]
    R --> O[documentos-office<br/>matriz.xlsx · revision.docx]
    R --> P[pantalla-react<br/>src/cuaderno-web]
    O --> C[mensaje-de-commit]
    P --> C
```

`documentos-office` y `pantalla-react` no dependen una de otra: pueden ir a la vez. Las demás van en fila, porque cada una lee lo que dejó la anterior.

## 3. Si falta lo anterior

Ninguna habilidad rellena el hueco. Para y lo dice:

| Habilidad | Se para si no hay… |
|---|---|
| `dominio` | Una regla con su número en el análisis |
| `base-de-datos` | La clase en el dominio |
| `rutas-de-api` | La fila en la tabla de la API |
| `pantalla-react` | El diseño en `docs/pantallas/` |
| `issues-desde-prd` | La especificación aprobada |

## 4. Las capas que resultan

```mermaid
flowchart LR
    subgraph Web[cuaderno-web · React]
        P[Pantallas] --> L[Llamadas a la API]
    end
    subgraph Api[Cuaderno.Api · .NET 10]
        R[Rutas] --> D[Dominio<br/>reglas RN]
        R --> E[EF Core]
        R --> O[Documentos]
    end
    L -->|/api| R
    E --> S[(SQLite)]
    O --> X[/Excel y Word/]
```

Las reglas están en un solo sitio, el dominio. La pantalla no las conoce: enseña el motivo que le llega.

## 5. Un ejemplo completo

Alguien marca «Con ensayo» en R-05, que no tiene ninguno:

```mermaid
sequenceDiagram
    actor P as Persona
    participant W as Pantalla
    participant R as Ruta
    participant D as Dominio
    participant S as SQLite
    P->>W: marca «Con ensayo» en R-05
    W->>R: PUT /api/proyectos/P-101/requisitos/R-05
    R->>S: busca R-05 con sus ensayos
    S-->>R: R-05, sin ensayos
    R->>D: CambiarCobertura(Con ensayo)
    D-->>R: no cumple RN-02
    R-->>W: 400, con el motivo
    W-->>P: «R-05 no tiene ningún ensayo. Añade uno antes…»
    P->>W: añade un ensayo y repite
    W->>R: POST …/ensayos y otra vez PUT
    R->>D: CambiarCobertura(Con ensayo)
    R->>S: guarda
    R-->>W: la ficha al día
```

## 6. ¿Cuál uso?

```mermaid
flowchart TD
    Q{¿Qué cambia?} -->|el electrodoméstico| A{¿Una sola especialidad?}
    A -- Sí --> A1[informe-revision]
    A -- No --> A2[revision-en-equipo]
    Q -->|un documento| B[control-documental]
    Q -->|la aplicación| C{¿Está en la<br/>especificación?}
    C -- No --> C1[Primero se especifica]
    C -- Sí --> D{¿Tiene tarea?}
    D -- Sí --> D1[construir-tarea]
    D -- No --> D2[nueva-funcion]
```

## 7. Cómo se llaman las cosas en el código

| Qué | Forma | Ejemplo |
|---|---|---|
| Clase del dominio | Lo que es, en singular | `Requisito`, `Hallazgo` |
| Método con una regla | Lo que hace la persona | `CambiarCobertura`, `Decidir` |
| Rutas de una función | `<Función>Rutas` | `RequisitosRutas` |
| Lo que sale por la API | Para qué se usa | `RequisitoEnLista`, `FichaDeRequisito` |
| Lo que entra por la API | Lo que pide | `CambioDeCobertura`, `EnsayoNuevo` |
| Prueba | Lo que tiene que pasar | `Parcial_exige_decir_qué_falta` |
