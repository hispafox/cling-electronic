# 🧪 Laboratorio 1 · De dos documentos a los requisitos

Tienes el diseño de una tostadora y la lista de sus piezas. Falta el paso de antes: qué tiene que cumplir el producto. En este laboratorio sacas esa lista de los propios documentos y aprendes a distinguir un requisito que se puede comprobar de un deseo.

> ⏱️ 25 min · **Cuenta:** cualquiera, también la gratuita · **Carpeta:** ninguna

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Proyecto de Claude | Ejercicio 1 |
| Requisito que se puede comprobar | Ejercicio 2 |

## Punto de partida

| Entra | Qué usarás |
|---|---|
| `CLING-diseno-base.docx` | 11 secciones. Las que más mirarás: 2.1 (datos eléctricos), 2.2 (funciones), 6.3 (control), 7 (protecciones) y 10 (ensayos) |
| `CLING-escandallo.docx` | 4 secciones. La 1 trae las seis piezas con precio |

Los dos están en la carpeta [`material/`](https://github.com/hispafox/cling-electronic/tree/main/material) del repositorio. Ábrelos en GitHub y descárgalos con el botón «Download raw file».

| Sale | Qué lleva |
|---|---|
| `requisitos-v1.docx` | Una tabla con número, qué tiene que cumplir, de dónde sale y sección, y una lista de preguntas para el equipo |
| `requisitos-v2.docx` | Lo mismo, con los requisitos que no se podían comprobar ya reescritos |

---

## Ejercicio 1 · Monta el proyecto

> 📘 **Concepto: proyecto.** Un espacio que guarda documentos e instrucciones. Cada conversación que abres dentro empieza sabiendo lo que hay en él.

```mermaid
flowchart LR
    D[Documentos] --> P[(Proyecto)]
    I[Instrucciones] --> P
    P --> C1[Conversación 1<br/>requisitos]
    P --> C2[Conversación 2<br/>matriz]
```

### Tarea 1.1 · Crea el proyecto y sube los documentos

1. Crea un proyecto nuevo con el nombre «Línea de electrodomésticos».
2. Añade los dos Word a su conocimiento.
3. Pega esto en las instrucciones:

```
Este proyecto lleva el diseño de un electrodoméstico ficticio.
Cita siempre la sección del documento de la que sale cada dato.
Si un dato no está, escribe «a definir por el equipo».
Contesta en español, con frases cortas.
```

→ **Qué esperar:** los dos documentos aparecen en la lista del proyecto.

### Tarea 1.2 · Comprueba que los ha leído

```
¿Qué potencia tiene el producto con una cara y con las dos? Dime la sección.
```

→ **Qué esperar:** 450 W con una cara y 900 W con las dos, en la sección 2.1.

🔎 **Por qué esta pregunta.** Ya sabes la respuesta. Empezar por algo que puedes comprobar te dice si lee el documento o contesta de memoria.

---

## Ejercicio 2 · Saca los requisitos

> 📘 **Concepto: requisito comprobable.** Dice qué tiene que pasar y con qué dato se demuestra. «Que cancele rápido» es un deseo. «Al pulsar cancelar, el carro sube en menos de un segundo» se puede ensayar.

### Tarea 2.1 · Pide la lista

En una conversación nueva, dentro del proyecto:

```
Saca la lista de requisitos que este diseño intenta cumplir.

De cada uno quiero:
- su número: R-01, R-02…
- qué tiene que cumplir, escrito para que se pueda comprobar
- de dónde sale: lo pidió el cliente, es una decisión de diseño o es por seguridad
- la sección del diseño que lo resuelve

Quince como mucho. Lo que no esté en los documentos no lo inventes: ponlo al final, como preguntas para el equipo.

Entrégamelo en Word con el nombre requisitos-v1.docx: una tabla de cuatro columnas (N.º, Qué tiene que cumplir, De dónde sale, Sección) y debajo el apartado «Preguntas para el equipo».
```

→ **Qué esperar:** un Word con unas quince filas. Estos cinco tienen que estar, con estas palabras o parecidas:

| Qué tiene que cumplir | De dónde sale | Sección |
|---|---|---|
| El tiempo se elige en 7 niveles, entre 60 s y 240 s | Cliente | 2.2 |
| Da 900 W con las dos caras y 450 W con una, a 230 V | Diseño | 2.1 y 8.1 |
| Con el pan atascado, la corriente se corta aunque el carro no suba | Seguridad | 7.2 |
| Con el carro arriba quedan cortados la fase y el neutro | Seguridad | 7.1 |
| La carcasa metálica está puesta a tierra | Seguridad | 7.1 |

⚠️ **Error común.** Aceptar la lista porque suena bien. Elige dos requisitos al azar, abre el diseño por la sección que cita y léela.

### Tarea 2.2 · Busca los que cojean

```
Revisa tu lista. ¿Qué requisitos no se pueden comprobar tal como están escritos? Dime qué dato le falta a cada uno y a quién habría que preguntárselo.
```

→ **Qué esperar:** al menos el botón de cancelar, que el diseño resuelve «de inmediato» sin decir cuánto es.

### Tarea 2.3 · Encuentra un choque

```
¿Hay dos requisitos que no puedan cumplirse a la vez? Fíjate en los tiempos.
```

→ **Qué esperar:** estas tres frases, que no pueden ser verdad a la vez:

| Sección | Lo que dice |
|---|---|
| 2.2 | El nivel más alto del tiempo son 240 s |
| 2.2 | El pan grande corrige el tiempo de tostado |
| 7.2 | Ningún ciclo pasa de 240 s, se elija lo que se elija |

💡 **Pista.** Si no lo ve, pídele que compare las secciones 2.2 y 7.2. Darle la ruta exacta ahorra vueltas.

---

### Tarea 2.4 · Cierra la versión 2

Decide tú los datos que faltaban y pásaselos:

```
Reescribe el requisito de cancelar así: «Al pulsar cancelar, el carro sube y la corriente se corta en menos de 1 segundo». Anota al lado «Valor propuesto, pendiente de aprobar». Guarda el documento como requisitos-v2.docx y dime qué filas han cambiado respecto a la v1.
```

→ **Qué esperar:** un solo requisito cambiado. Si ha tocado otros, pide que los deje como estaban.

## ✅ Cuándo está terminado

- [ ] El proyecto tiene los dos documentos y sus instrucciones.
- [ ] `requisitos-v1.docx` tiene cuatro columnas, y cada fila lleva su sección.
- [ ] `requisitos-v2.docx` cambia solo el requisito de cancelar.
- [ ] Has abierto el diseño y has comprobado dos.
- [ ] Sabes decir qué requisito no se puede comprobar y por qué.
- [ ] Lo que falta está como pregunta, sin datos inventados.

## Compara con la referencia

En el repositorio `cling-electronic`, rama `paso-1-contexto`, fichero `docs/requisitos.md`. No tiene que salirte igual: mira si coinciden los de seguridad, que son los que no se pueden olvidar.

## Reto

Elige un producto que uses a diario, describe en cinco líneas qué hace y pide sus diez primeros requisitos. ¿Cuántos se pueden comprobar sin preguntar nada a nadie?

## Lo que has practicado

Dar contexto una sola vez, pedir con una forma concreta y comprobar contra el original. **En el laboratorio 2**, cada requisito va a tener que enseñar con qué ensayo se demuestra.
