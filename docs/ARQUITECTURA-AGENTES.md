# El equipo de agentes de cling-electronic

Llevar un cambio a mano son cuatro sombreros en la misma cabeza: pensar qué hace falta, hacerlo, comprobarlo y guardarlo. Aquí cada sombrero es un agente, y tú decides en los puntos que importan.

Este documento cuenta cómo está montado el equipo que construye la **aplicación**, y por qué. El que hace el trabajo de ingeniería sobre el producto está en `PROCESOS-DE-INGENIERIA.md`. Para saber si un cambio necesita al equipo entero, mira `orquestacion/rutas.md`.

## 1. El mapa, de un vistazo

Hablas con uno. Ese uno reparte.

```mermaid
flowchart LR
    U([Tú]) -->|petición| C[coordinador]
    U -.->|día a día| G[encargado]
    C --> A[analista]
    C --> Q[arquitecto]
    C --> S[especificador]
    C --> P[planificador]
    C --> D[desarrollador]
    C --> V[verificador]
    C --> M[documentador]
    Q -.-> R[revisores de producto<br/>electrónico · mecánico · calidad]
    A -.deja.-> FA[/docs/peticiones/]
    Q -.deja.-> FQ[/diseño y decisiones/]
    S -.deja.-> FS[/especificación/]
    P -.deja.-> FP[/tareas/]
    D -.cambia.-> FD[/src y pruebas/]
    V -.lee.-> FD
    M -.deja.-> FM[/docs/manual.md/]
```

Hay dos familias. Los de arriba construyen la **aplicación**. Los tres revisores miran el **producto**: el electrodoméstico y sus documentos.

## 2. Quién hace qué

| Agente | ¿Cambia ficheros? | Herramientas | Lo que deja |
|---|---|---|---|
| `coordinador` | No | `Read, Grep, Glob, Agent` | El siguiente paso, y qué decisión te toca |
| `encargado` | Sí | Todas las de trabajar, y `Agent` | Un cambio pequeño, terminado |
| `analista` | Solo en `docs/peticiones/` | `Read, Grep, Glob, Edit, Write` | Requisitos y preguntas |
| `arquitecto` | Solo en `docs/` | Las de arriba, y `Agent` | Diseño y decisiones en Propuesta |
| `especificador` | Solo en `docs/` | `Read, Grep, Glob, Edit, Write` | Casos: qué hay, qué se hace y qué se ve |
| `planificador` | Solo en `docs/` | `Read, Grep, Glob, Edit, Write` | Tareas, en orden |
| `desarrollador` | Sí | Las de arriba, y `Bash` | Código y pruebas |
| `verificador` | No | `Read, Grep, Glob, Bash` | `Aprobado` o `Devuelto` |
| `documentador` | Solo en `docs/` | `Read, Grep, Glob, Edit, Write` | El manual, al día |
| `revisor-electronico`, `revisor-mecanico`, `revisor-calidad` | No | `Read, Grep, Glob` | Cinco hallazgos como mucho |

El otro equipo tiene cuatro agentes más: `jefe-de-proyecto`, `gestor-de-cambios`, `ingeniero-de-ensayos` y `compras`. Los revisores trabajan para los dos.

El verificador señala y no arregla. El que arregla es siempre el desarrollador. Quien pone el examen no puede ser quien lo aprueba.

«Solo en `docs/`» es una instrucción de su fichero. Lo que no se puede saltar son las herramientas: un revisor no tiene con qué escribir.

## 3. El ciclo completo

Desde que pides una tarea hasta que está guardada. Lo lanza `/construir-tarea T-05`.

```mermaid
sequenceDiagram
    autonumber
    actor T as Tú
    participant C as Coordina
    participant D as Desarrollador
    participant V as Verificador
    participant M as Documentador
    participant G as Git
    T->>C: /construir-tarea T-05
    C->>C: ¿están hechas las tareas de las que depende?
    C-->>T: qué se va a hacer y cómo sabremos que está bien
    T->>C: adelante
    C->>D: encargo: objetivo, rutas, límites y qué devuelve
    D-->>C: ficheros y resultado de las pruebas
    C->>V: la función de la especificación y el cambio
    alt Devuelto
        V-->>C: las filas que fallan
        C->>D: corrige solo esas filas
        D-->>C: corregido
        C->>V: otra vez
    end
    V-->>C: Aprobado
    C->>M: pon al día el manual
    M-->>C: docs/manual.md
    C-->>T: ficheros, pruebas y lo que queda abierto
    T->>G: commit
```

| # | Paso | Quién | Qué hace exactamente |
|---|---|---|---|
| 1 | Comprobar | Coordina | Lee la tarea en `docs/tareas.md` y mira sus dependencias |
| 2 | Visto bueno | Tú | Lees tres líneas y dices que sí, o corriges |
| 3 | Construir | `desarrollador` | Escribe la prueba, escribe el código y lanza `dotnet test` y `npm test` |
| 4 | Verificar | `verificador` | Una fila por condición: la prueba que la demuestra y su resultado |
| 5 | Documentar | `documentador` | Actualiza el manual con lo que se ve en la pantalla |
| 6 | Guardar | Tú | Revisas el cambio y haces el commit |

## 4. El bucle de verificación

Un control que solo dice «mal» sirve de poco. Este devuelve el trabajo con las filas que fallan.

```mermaid
flowchart TD
    I([Tarea construida]) --> B{¿Compila y pasan<br/>todas las pruebas?}
    B -- No --> F
    B -- Sí --> Q{¿Cada condición<br/>tiene su prueba?}
    Q -- Sí --> OK[Aprobado] --> H[Tú decides si se guarda]
    Q -- No --> F[Devuelto,<br/>con las filas que fallan]
    F --> N{¿Es la segunda vez?}
    N -- No --> D[El desarrollador<br/>corrige esas filas] --> B
    N -- Sí --> P[Se para y te pregunta]
```

Dos vueltas y no más. Si a la segunda sigue fallando, casi siempre es porque la especificación se entiende de dos maneras, y eso no lo arregla otra vuelta.

## 5. Los estados de un cambio

```mermaid
stateDiagram-v2
    [*] --> Pedido
    Pedido --> Analizado: preguntas contestadas
    Analizado --> Diseñado: decisiones aceptadas
    Diseñado --> Especificado: especificación aprobada
    Especificado --> Construido: pruebas en verde
    Construido --> Verificado: veredicto Aprobado
    Construido --> Construido: Devuelto, una vez
    Construido --> Parado: Devuelto dos veces
    Verificado --> Guardado: lo decides tú
    Guardado --> [*]
    Parado --> [*]: con la lista de lo que falta
```

Hay dos finales y los dos valen: guardado, o parado con lo que falta por escrito.

## 6. Los revisores de producto

No están en el ciclo de la aplicación. Los lanza `/revision-en-equipo` cuando cambia el electrodoméstico.

```mermaid
flowchart LR
    K[Cambio propuesto<br/>900 → 1.100 W] --> E[revisor-electronico<br/>cálculos y protecciones]
    K --> M[revisor-mecanico<br/>calor y piezas móviles]
    K --> Q[revisor-calidad<br/>requisitos y ensayos]
    E --> J[Se juntan:<br/>repetidos, desacuerdos<br/>y sección comprobada]
    M --> J
    Q --> J
    J --> W[entregables/…-revision.docx]
    W --> T([El equipo decide])
```

Trabajan a la vez y ninguno ve lo que dicen los otros. Si lo vieran, el segundo acabaría dando la razón al primero.

## 7. De un issue a un cambio guardado

| | Sin issue | Con issue |
|---|---|---|
| Cuándo | Trabajas solo y es pequeño | Lo revisa otra persona |
| Rama | La que tengas abierta | `tarea/t-05-excel` |
| Commit | «Descargar la matriz en Excel» | El mismo, con `Closes #5` |
| Se junta | Directamente | Con un *pull request* |

```mermaid
gitGraph
    commit id: "T-04"
    branch tarea/t-05-excel
    commit id: "prueba del Excel"
    commit id: "Excel · Closes #5"
    checkout main
    merge tarea/t-05-excel
    commit id: "manual al día"
```

Un *pull request* es pedir que alguien mire tu rama antes de juntarla. `Closes #5` cierra el issue solo, cuando se junta.

## 8. Dónde está cada cosa

| Carpeta | Qué guarda |
|---|---|
| `CLAUDE.md` | Las normas del proyecto. Se leen siempre |
| `.claude/agents/` | Un fichero por agente |
| `.claude/skills/` | Una carpeta por habilidad, con su `SKILL.md` |
| `docs/` | Lo que decide el equipo: análisis, especificación, tareas y decisiones |
| `docs/orquestacion/` | Rutas, puertas y encargos |
| `revisiones/` y `entregables/` | Los hallazgos en texto, y el Word y el Excel |
| `src/` y `pruebas/` | La aplicación |

## 9. Cómo se usa

```
/construir-tarea T-05
```

O un agente suelto, por su nombre:

```
Usa el planificador para partir docs/especificacion-app.md en tareas.
Usa el verificador para comprobar la tarea T-05.
```

## 10. Cuando algo no va

| Lo que ves | Lo que suele ser | Qué hacer |
|---|---|---|
| Claude hace el trabajo él mismo | La `description` del agente no dice cuándo usarlo | Nómbralo en la petición y arregla la descripción |
| No encuentra un agente recién creado | Aún no lo ha cargado | Espera unos segundos; si sigue, abre una sesión nueva |
| Dos agentes dicen lo mismo | Sus encargos se pisan | Di en cada fichero qué es trabajo del otro |
| El verificador aprueba algo que falla | Mira el código antes que la especificación | Ponle la especificación como primer paso |
| Se gasta mucho en algo pequeño | Era para el `encargado` | Mira las señales duras en `orquestacion/rutas.md` |
