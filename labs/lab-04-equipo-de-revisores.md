# 🧪 Laboratorio 4 · Un equipo de revisores

Llega un cambio: subir la potencia de 900 a 1.100 W. ¿A qué afecta? La electrónica ve una cosa, la mecánica otra y calidad una tercera. En este laboratorio montas ese equipo y lo pones a trabajar a la vez.

> ⏱️ 35 min · **Cuenta:** Claude Code, plan de pago. Si no la tienes, sigue la demostración con esta hoja · **Carpeta:** la del laboratorio 3

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Agente | Ejercicio 1 |
| Contexto propio | Ejercicio 2 |
| Orquestación | Ejercicio 2 |
| Encargo | Ejercicio 3 |

## Punto de partida

| Entra | Qué usarás |
|---|---|
| La carpeta del laboratorio 3 | `CLAUDE.md`, `docs/`, `datos/matriz.csv` |
| `docs/diseno.md` | Secciones 2.1, 7, 8, 9 y 10 |
| `docs/escandallo.md` | Sección 1 |

| Sale | Qué es |
|---|---|
| `.claude/agents/revisor-electronico.md`, `revisor-mecanico.md` y `revisor-calidad.md` | El equipo |
| `.claude/agents/revisor-<el tuyo>.md` | El especialista que faltaba |
| `revisiones/cambio-1100w.md` | El efecto del cambio, con quién vio cada cosa |
| `.claude/skills/revision-en-equipo/SKILL.md` | El recorrido, guardado |

---

## Ejercicio 1 · Crea el equipo

> 📘 **Concepto: agente.** Un especialista con su encargo, sus permisos y su modelo, escrito en un fichero de `.claude/agents/`. La habilidad dice **cómo** se hace algo; el agente dice **quién** lo hace y qué puede tocar.

| Lo que necesitas | Qué creas |
|---|---|
| Solo un procedimiento distinto | Una habilidad |
| Que no pueda modificar nada | Un agente |
| Otro modelo | Un agente |
| Que no vea lo que opinan los demás | Un agente |

### Tarea 1.1 · Los tres a la vez

```
Crea tres agentes de este proyecto que solo puedan leer:
- revisor-electronico: esquema, cálculos, protecciones y componentes
- revisor-mecanico: piezas que se mueven, materiales y calor
- revisor-calidad: requisitos, ensayos y datos que se contradicen

Cada uno con cuatro cosas concretas que mirar en este diseño, en orden, y cinco hallazgos como mucho. Enséñame los tres encargos antes de guardarlos.
```

→ **Qué esperar:** tres ficheros con esta forma. Antes de aceptar, busca dos que miren lo mismo.

```
---
name: revisor-electronico
description: Revisa esquema, cálculos, protecciones y control sin modificar nada. Úsalo cuando cambien el esquema, los cálculos o los componentes.
tools: Read, Grep, Glob
model: sonnet
---

Mira, en este orden:
1. Que los cálculos salgan. Repítelos y escribe la cuenta.
2. Que el esquema diga lo mismo que el texto. Abre la imagen.
3. Qué pasa si falla cada protección y cuál es la siguiente barrera.
4. Que la lista de componentes coincida con los cálculos.

Devuelve cinco hallazgos como mucho. La mecánica es de otro revisor.
```

⚠️ **Error común.** Tres agentes que miran «todo lo importante». Salen tres informes casi iguales y triplicas el gasto. Si se pisan:

```
El electrónico y el de calidad miran los dos la lista de componentes. Déjasela al electrónico, y que el de calidad compare solo documentos.
```

### Tarea 1.2 · Léelos por dentro

Abre `.claude/agents/revisor-electronico.md`:

| Línea | Qué decide |
|---|---|
| `description` | Cuándo lo llama Claude |
| `tools` | Qué puede hacer: `Read, Grep, Glob` es leer y nada más |
| `model` | Con qué modelo trabaja |

🔎 **Por qué limitar las herramientas.** Puedes escribir «no cambies nada», y casi siempre hará caso. Si no tiene la herramienta de escribir, no puede. Esa es la diferencia entre una recomendación y un límite.

---

## Ejercicio 2 · Dales trabajo

> 📘 **Concepto: contexto propio.** Cada agente empieza de cero. Sabe lo que dice su fichero, lo que dice su encargo y lo que él mismo lee. Tu conversación no la ha visto.

> 📘 **Concepto: orquestación.** Decidir qué se hace, en qué orden y quién lo hace, y juntar los resultados. Aquí coordina tu conversación.

```mermaid
sequenceDiagram
    actor T as Tú
    participant C as Conversación
    participant E as Electrónico
    participant M as Mecánico
    participant Q as Calidad
    T->>C: ¿A qué afecta subir a 1.100 W?
    par a la vez
        C->>E: encargo
    and
        C->>M: encargo
    and
        C->>Q: encargo
    end
    E-->>C: hallazgos
    M-->>C: hallazgos
    Q-->>C: hallazgos
    C->>C: junta, compara y comprueba
    C-->>T: informe y preguntas
```

### Tarea 2.1 · Lanza la revisión

```
El equipo propone subir la potencia de 900 a 1.100 W. Lanza a la vez a los tres revisores para ver a qué afecta, sin que ninguno sepa lo que dicen los otros.

Después junta las respuestas:
- une lo repetido y anota quién lo vio
- enséñame en qué no están de acuerdo
- comprueba en el documento la sección de cada hallazgo, y quita el que no aparezca

Déjalo en revisiones/cambio-1100w.md. No cambies ningún otro documento.
```

→ **Qué esperar:** los tres trabajando a la vez y un solo fichero al final. Entre todos tendrían que ver, al menos, esto:

| Qué cambia | Dónde está hoy | Quién lo ve |
|---|---|---|
| Todos los cálculos de la sección 8 | Diseño, 8.1 a 8.4 | Electrónico |
| La toma de 18 V pasa de 9,2 a 7,5 Ω, o el control se queda con otra tensión | Diseño, 6.2 y 8.1 | Electrónico |
| Más calor: la temperatura de F1 y la de las zonas que se tocan | Diseño, 7.2 y 11 | Mecánico |
| Los tiempos de 60 a 240 s, ajustados para 900 W | Diseño, 2.2 y 11 | Mecánico |
| El requisito R-07 y su ensayo de potencia | Matriz y diseño, 10 | Calidad |
| Los tres elementos calefactores hay que volver a pedirlos | Escandallo, 2 | Calidad o compras |

### Tarea 2.2 · Comprueba las cuentas

Hazlas tú, a mano o con la calculadora:

| Dato | Cuenta | Resultado |
|---|---|---|
| Corriente a 230 V | 1.100 ÷ 230 | 4,78 A |
| Corriente con la red un 10 % alta | 4,78 × 1,1 | 5,26 A |
| Resistencia del elemento central | 230² ÷ 550 | 96,2 Ω |
| Corriente por el relé, con la red alta | 550 ÷ 230 × 1,1 | 2,63 A |
| Tramo de la toma de 18 V | 18 ÷ (550 ÷ 230) | 7,5 Ω |
| Energía del ciclo más largo | 1.100 × 240 | 264 kJ |

El interruptor S1 y el fusible F1 son de 10 A y el contacto del relé, de 5 A: siguen valiendo.

¿Coinciden con las del revisor electrónico?

### Tarea 2.3 · ¿Quién vio qué?

```
Hazme una tabla: cada hallazgo, quién lo vio y si alguno de los otros dos podía haberlo visto.
```

🔎 **Por qué esta tabla.** Si un revisor no aporta nada que no vieran los demás, sobra. Un equipo se mide por lo que añade cada uno.

---

## Ejercicio 3 · El revisor que falta

> 📘 **Concepto: encargo.** Lo que recibe un agente para esta vez. Lleva cuatro partes: objetivo, contexto con sus ficheros, límites y qué devuelve.

### Tarea 3.1 · Añade el tuyo

Compras, fabricación, normativa o el que eches de menos:

```
Añade un revisor de [tu especialidad], con la misma forma que los otros tres. Enséñame su encargo.
```

### Tarea 3.2 · Dale un encargo completo

```
Lanza solo a ese revisor con este encargo:

Objetivo: decir a qué le afecta subir la potencia de 900 a 1.100 W.
Contexto: docs/diseno.md, secciones 7 a 9, y docs/escandallo.md.
Límites: solo lectura. Lo eléctrico ya lo mira otro.
Devuelve: tres hallazgos como mucho, con su sección y una pregunta.
```

### Tarea 3.3 · Guarda el recorrido

Lo que has pedido en la tarea 2.1 lo vas a repetir con cada cambio. Conviértelo en habilidad:

```
Guarda ese recorrido como una habilidad llamada revision-en-equipo, que yo lance a mano. Que mire primero si el cambio toca a cada revisor y, si no le toca, que no lo llame. Haz un commit.
```

---

## ✅ Cuándo está terminado

- [ ] Hay tres agentes que no se pisan, y ninguno puede escribir.
- [ ] Han trabajado a la vez.
- [ ] La corriente sale 4,78 A.
- [ ] Sabes qué ha visto cada uno que los otros no.
- [ ] Tu revisor está creado y ha recibido un encargo de cuatro partes.
- [ ] El recorrido está guardado como habilidad.

## Compara con la referencia

Rama `paso-3-equipo`: los tres revisores en `.claude/agents/` y el recorrido en `.claude/skills/revision-en-equipo/`. Mira cómo termina cada revisor: dice qué es trabajo de otro.

## Reto

```
/revision-en-equipo Compras propone usar el cable de 1,5 mm² en lugar del de 0,75 mm². ¿A qué afecta?
```

¿Ha llamado a los tres? ¿Hacían falta?

## Lo que has practicado

Repartir una revisión y juntarla sin perder de quién es cada cosa. **En el laboratorio 5** cambias de sombrero: diseñas la herramienta que guardará todo esto.
