# Los procesos de ingeniería

En este repositorio hay dos equipos. Uno construye la **aplicación** y está en `ARQUITECTURA-AGENTES.md`. El otro hace el **trabajo de ingeniería** sobre el producto, y es el de este documento.

| | Trabajo de ingeniería | Construcción de la aplicación |
|---|---|---|
| Sobre qué trabaja | El electrodoméstico y sus documentos | El programa que los gestiona |
| Quién reparte | `jefe-de-proyecto` | `coordinador` |
| Qué entrega | Word, Excel y decisiones | Código y pruebas |
| Dónde lo deja | `docs/`, `datos/`, `cambios/`, `entregables/` | `src/` y `pruebas/` |

Hoy los procesos se hacen con habilidades. Según crezca la aplicación, los que se repiten igual pasarán a ser un botón.

## El recorrido de un producto

```mermaid
flowchart LR
    D[Documentos] --> R[1 · Requisitos]
    R --> M[2 · Trazabilidad]
    M --> E[3 · Ensayos]
    E --> V[4 · Revisión]
    V --> S{¿Se aprueba?}
    S -- Sí --> F[Fase siguiente]
    S -- No --> C[5 · Cambio]
    C --> R
    E --> N[6 · No conformidades]
    N --> C
    M -.-> K[7 · Coste y compras]
    F -.-> G[8 · Entregas]
```

## Proceso a proceso

| N.º | Proceso | Habilidad | Agente | Entra | Sale | Decide |
|---|---|---|---|---|---|---|
| 1 | Requisitos | `requisitos-desde-documentos` | `jefe-de-proyecto` lo encarga | Documentos del producto | `docs/requisitos.md` y su Word | Responsable del producto |
| 2 | Trazabilidad | `matriz-trazabilidad` | `revisor-calidad` la comprueba | Requisitos y ensayos | `datos/matriz.csv` y su Excel | Calidad |
| 3 | Ensayos | `protocolo-de-ensayo` | `ingeniero-de-ensayos` | Un requisito sin ensayo, o unas medidas | Protocolo en Word y resultados leídos | Calidad |
| 4 | Revisión | `informe-revision` o `revision-en-equipo` | Los tres revisores | Un documento o un cambio | `revisiones/` y su Word | El equipo |
| 5 | Cambios | `gestion-de-cambios` | `gestor-de-cambios` | Una petición | `cambios/C-NNN-….md` y su Word | Responsable del producto |
| 6 | No conformidades | `no-conformidades` | `ingeniero-de-ensayos` | El registro | Excel con causas y acciones | Calidad |
| 7 | Coste y compras | `escandallo` | `compras` | Piezas y proveedores | Excel con coste y riesgos | Compras |
| 8 | Entregas | `seguimiento-de-entregas` | `jefe-de-proyecto` | El calendario | Avisos escritos, sin enviar | Cada responsable |

Para apoyar a cualquiera de ellos: `memoria-de-calculo`, `informe-de-producto` y `control-documental`.

## Un cambio, de principio a fin

```mermaid
sequenceDiagram
    autonumber
    actor P as Quien lo pide
    participant J as jefe-de-proyecto
    participant G as gestor-de-cambios
    participant R as Revisores
    participant C as compras
    actor T as Responsable
    P->>J: subir de 900 a 1.100 W
    J->>G: encargo: estudiar el cambio C-001
    G->>R: ¿a qué afecta?
    R-->>G: hallazgos, cada uno de lo suyo
    G->>C: ¿qué piezas hay que volver a pedir?
    C-->>G: coste y plazo
    G-->>J: cambios/C-001-potencia.md
    J-->>T: aprobar, pedir más datos o rechazar
    T->>J: decisión, con nombre y fecha
    J->>J: si se aprueba, encarga requisitos y matriz
```

Lo que tiene que aparecer en ese cambio:

| Eslabón | Hoy | Con 1.100 W | Qué hay que hacer |
|---|---|---|---|
| R-07 | 900 W y 450 W | 1.100 W y 550 W | Cambiar el requisito |
| Corriente a 253 V | 4,30 A | 5,26 A | Rehacer la sección 8. S1 y F1, de 10 A, valen |
| Elemento central | 117,6 Ω | 96,2 Ω | Volver a pedirlo a medida |
| Toma de 18 V | 9,2 Ω | 7,5 Ω | Recalcular la alimentación del control |
| Ensayos | Potencia y calentamiento | | Repetirlos |
| Tiempos de 60 a 240 s | Ajustados para 900 W | | Volver a ajustarlos |

## Cómo se pide

```
Usa el jefe-de-proyecto: compras propone cambiar el cable de 0,75 mm² por uno de 1,5 mm². ¿Qué hay que hacer?
```

O directamente el proceso que ya sabes que toca:

```
/protocolo-de-ensayo R-05
/no-conformidades
/escandallo P-104
/informe-de-producto P-104
/seguimiento-de-entregas
```

## Lo que no decide ningún agente

- Aprobar un requisito, un cambio o un diseño.
- Dar por bueno un ensayo o firmar una evidencia.
- Enviar algo fuera del equipo: avisos, pedidos o documentos.
- Nada que afecte a la seguridad de las personas.
