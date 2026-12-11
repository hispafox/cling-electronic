# 🧪 Laboratorio 5 · Las pantallas, en Claude Design

La matriz en Excel va bien hasta que la tocan tres personas a la vez. Ahí compensa una aplicación pequeña. Antes de programarla, la dibujas: cambiar un dibujo cuesta un minuto.

> ⏱️ 30 min · **Cuenta:** cualquiera, también la gratuita · **Carpeta:** ninguna

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Sistema de trazabilidad | Ejercicio 1 |
| Artefacto y Claude Design | Ejercicio 2 |
| Del diseño al código | Ejercicio 3 |

## Punto de partida

| Entra | Para qué |
|---|---|
| `matriz-v1.xlsx`, del laboratorio 2 | Ver qué columnas usas de verdad y cuál te falta |
| `revisiones/diseno.md`, del laboratorio 3, si lo tienes | Los hallazgos de la pantalla de revisión |

| Sale | Qué es |
|---|---|
| Un diseño con cinco pantallas | Requisitos, ficha, revisión, vacía y con error |
| `docs/pantallas/` | Las pantallas descargadas, para construirlas el lunes |

---

## Ejercicio 1 · Qué tiene que contestar

> 📘 **Concepto: sistema de trazabilidad.** Una aplicación que guarda qué tiene que cumplir un producto, con qué ensayo se demuestra y quién decidió cada cosa.

```mermaid
erDiagram
    PRODUCTO ||--o{ REQUISITO : "tiene que cumplir"
    REQUISITO ||--o{ ENSAYO : "se demuestra con"
    PRODUCTO ||--o{ HALLAZGO : "recibe en cada revisión"
```

### Tarea 1.1 · Tu columna

Mira el Excel. Si tuvieras que usarlo mañana en tu trabajo, ¿qué columna le falta? Apunta una, con un ejemplo de lo que llevaría dentro.

### Tarea 1.2 · Las preguntas primero

Una pantalla buena contesta una pregunta. Escribe las tuyas:

| Pantalla | La pregunta que contesta |
|---|---|
| Requisitos | ¿Qué me falta por comprobar? |
| Ficha de un requisito | |
| Revisión | |

Después decide qué se puede **hacer** en cada una. Una acción principal por pantalla, y como mucho dos secundarias.

---

## Ejercicio 2 · Dibújalas

> 📘 **Concepto: artefacto.** Algo que Claude crea al lado de la conversación y que puedes usar, retocar y compartir. Claude Design hace artefactos que son pantallas.

### Tarea 2.1 · Pide las tres

En una conversación nueva:

```
Diseña con Claude Design tres pantallas de una aplicación de escritorio para llevar el diseño de un producto. La usan un equipo de ingeniería y calidad.

1. Requisitos: una tabla con número, qué tiene que cumplir, ensayo, estado y evidencia. Arriba, el recuento de «Con ensayo», «Parcial» y «Sin ensayo», que también sirve para filtrar.
2. Ficha de un requisito: sus datos, el ensayo que lo comprueba y los hallazgos abiertos.
3. Revisión: los hallazgos ordenados por gravedad, con la decisión, quién la tomó y la fecha.

Añade además esta columna: [la tuya, con su ejemplo].

Dos botones: descargar la matriz en Excel y la revisión en Word. Aspecto sobrio, letra legible y mucha información a la vista.

Datos de ejemplo:
R-04 · Al terminar suenan tres pitidos · Con ensayo
R-05 · Al terminar se enciende una luz · Sin ensayo
R-06 · El botón de cancelar suelta el carro de inmediato · Sin ensayo
R-08 · Ningún ciclo pasa de 240 s · Parcial
R-12 · La carcasa metálica está puesta a tierra · Con ensayo

Hallazgos para la pantalla de revisión:
H-01 · El varistor no tiene un fusible de corriente delante · Bloquea · Sin decidir
H-04 · El nivel 7 con pan grande choca con el tiempo máximo · Corregir · Sin decidir
H-08 · El relé del escandallo no es el del diseño · Observación · Se acepta, Compras, 11/12/2026
```

→ **Qué esperar:** un lienzo con tres pantallas. Repásalas con esta lista:

| Pantalla | Tiene que verse |
|---|---|
| Requisitos | Los cinco requisitos, el recuento (2 con ensayo, 1 parcial, 2 sin ensayo) y tu columna |
| Ficha | Un requisito con su ensayo, su estado y los hallazgos que le afectan |
| Revisión | H-01 el primero, por gravedad, y H-08 con su decisión, su persona y su fecha |

🔎 **Por qué le das los datos.** Sin ellos inventa nombres y cifras que quedan bonitos, y la pantalla parece mejor de lo que es. Con los tuyos se ve si cabe lo que de verdad hay que enseñar.

### Tarea 2.2 · La prueba de los tres segundos

Enséñale la primera pantalla a alguien durante tres segundos y tápala. ¿Sabe decir cuántos requisitos no tienen ensayo? Si no, el recuento no destaca lo suficiente.

### Tarea 2.3 · Retoca de tres maneras

1. **Hablando:** «El estado se tiene que distinguir también sin color».
2. **Con un comentario** sobre una parte del lienzo, para un cambio concreto.
3. **A mano:** mueve o estira algo tú.

⚠️ **Error común.** Pedir diez cambios seguidos. Haz uno, mira el resultado y sigue. Con diez a la vez no sabrás cuál lo ha estropeado.

---

## Ejercicio 3 · Que sirva para construir

> 📘 **Concepto: del diseño al código.** El diseño es el plano. Claude Code lo lee y construye la pantalla de verdad, con datos que se guardan.

```mermaid
flowchart LR
    I[Lo que pide<br/>el equipo] --> D[Claude Design<br/>las pantallas]
    D --> R[(Repositorio<br/>docs/pantallas)]
    R --> C[Claude Code<br/>la aplicación]
    C -. lo que aprendes .-> D
```

### Tarea 3.1 · Los estados que nadie dibuja

```
Añade dos versiones de la pantalla de requisitos: una sin ningún requisito todavía, que explique cómo importar la matriz, y otra con un error al importar. El mensaje de error es este: «Línea 9: R-08 tiene un estado que no existe: "A medias". No se ha importado ningún requisito».
```

🔎 **Por qué.** El primer día, la aplicación está vacía. Es la primera pantalla que verá todo el mundo y la que siempre se olvida.

### Tarea 3.2 · Guárdalas

Descarga las pantallas. Si tienes la carpeta del laboratorio 3, déjalas en `docs/pantallas/` con estos nombres: `1-requisitos`, `2-ficha`, `3-revision`, `4-vacia` y `5-error`.

---

## ✅ Cuándo está terminado

- [ ] Cada pantalla contesta una pregunta.
- [ ] Tu columna está en la tabla, con su ejemplo.
- [ ] El estado se distingue sin mirar el color.
- [ ] Los datos son los que has dado.
- [ ] Hay una versión vacía y otra con error.
- [ ] Las has descargado.

## Compara con la referencia

Rama `paso-4-especificacion`, carpeta `docs/pantallas/`: tres imágenes con los quince requisitos y los ocho hallazgos. ¿Qué se ve mejor en la tuya?

## Reto

Pide la versión para leer en el móvil, en el taller y con guantes. ¿Qué quitas?

## Lo que has practicado

Decidir qué contesta una pantalla antes de hacerla. **En el laboratorio 6** lo escribes de manera que se pueda construir: con criterios que se contestan con sí o no.
