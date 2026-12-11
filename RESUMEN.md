# Claude para ingeniería: tres días, un proyecto

Empezamos con dos documentos de un producto, una tostadora, y acabamos con una aplicación que dice qué falta por comprobar en él. Por el camino, Claude escribe los Word y los Excel, revisa el diseño y construye el programa. Tú compruebas y decides.

## De qué va

De cada requisito hay que poder contestar cuatro preguntas:

1. ¿De dónde sale?
2. ¿Qué parte del diseño lo resuelve?
3. ¿Con qué ensayo se demuestra?
4. Si algo falla, ¿quién decidió qué?

Seguir esa cadena se llama **trazabilidad**. Donde falta una respuesta, hay un hueco, y la aplicación enseña los huecos.

```mermaid
flowchart LR
    A[Dos documentos] --> B[Requisitos<br/>en Word]
    B --> C[Matriz<br/>en Excel]
    C --> D[Revisión<br/>con agentes]
    D --> E[Pantallas<br/>dibujadas]
    E --> F[La aplicación]
    F --> G[Excel, Word<br/>y Claude]
```

## Los tres días

| Día | Qué hacemos | Qué te llevas |
|---|---|---|
| **Viernes 11**, de 12:00 a 14:00 | Del documento al diseño. Laboratorios 1 a 5 | Los requisitos en Word, la matriz en Excel, un equipo de revisores y las pantallas |
| **Lunes 14**, de 15:00 a 17:30 | La aplicación. Laboratorios 6 a 8 | Las tareas en GitHub y la aplicación funcionando |
| **Martes 15**, de 15:00 a 17:30 | El equipo completo. Laboratorios 9 a 12 | El Excel y el Word con un botón, un cambio estudiado de principio a fin y la aplicación conectada a Claude |

## Qué hace la aplicación

- Guarda los requisitos de cada producto, con su ensayo y su resultado.
- Enseña cuáles están sin ensayo y cuáles no cumplen.
- Guarda los problemas que salen al revisar, con quién decidió qué y cuándo.
- Entrega la matriz en Excel y la revisión en Word.
- No deja saltarse las reglas: sin ensayo, un requisito no se puede dar por comprobado.

## Las palabras que más vas a oír

| Palabra | Qué es |
|---|---|
| Proyecto | Un espacio con tus documentos. Claude parte siempre de ahí |
| Skill, o habilidad | Los pasos de una tarea, escritos una vez para repetirla igual |
| Agente | Un especialista con su encargo y sus permisos |
| Orquestación | Decidir qué se hace, en qué orden y quién, y juntar los resultados |
| Servidor MCP | Lo que permite a Claude usar un programa: qué puede pedirle y con qué datos |

## Tres costumbres

- **Comprueba dos datos** contra el documento del que salen, antes de dar algo por bueno.
- **Lo que falta se pregunta.** Si un valor no está en los documentos, queda como pregunta para el equipo.
- **La decisión la firma una persona**, con su nombre y la fecha.

Trabajamos solo con datos inventados. No subas planos, clientes ni documentos reales.

## Dónde está todo

| Qué | Dónde |
|---|---|
| El proyecto | https://github.com/hispafox/cling-electronic |
| Qué instalar y cómo descargarlo | https://github.com/hispafox/cling-electronic/blob/main/INSTALACION.md |
| Los laboratorios, día a día | https://github.com/hispafox/cling-electronic/blob/main/labs/PLAN-POR-DIAS.md |
