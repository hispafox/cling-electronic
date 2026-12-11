# 🧪 Laboratorio 9 · Dos tareas a la vez

Faltan el Excel, los hallazgos y el Word. Las dos primeras no se tocan, así que no hay razón para esperar. Pones a dos agentes en paralelo y tú te quedas en las puertas.

> ⏱️ 50 min · **Cuenta:** Claude Code · **Carpeta:** la del laboratorio 8

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Coordinador y puerta | Ejercicio 1 |
| Copia de trabajo | Ejercicio 2 |
| *Pull request* | Ejercicio 3 |
| Lo que hace la IA y lo que hace el programa | Ejercicio 4 |

## Punto de partida

| Entra | Qué usarás |
|---|---|
| `docs/issues/t-05.md`, `t-06.md` y `t-07.md` | Los criterios |
| `docs/orquestacion/rutas.md` y `encargos.md` | Cómo se reparte |
| `docs/pantallas/3-revision.html` | La pantalla de los hallazgos |

| Sale | Qué es |
|---|---|
| `GET /api/proyectos/P-101/matriz.xlsx` | El Excel, con un botón |
| La pantalla de revisión | Los ocho hallazgos y sus decisiones |
| `GET /api/proyectos/P-101/revision.docx` | El Word, con otro botón |

---

## Ejercicio 1 · El coordinador

> 📘 **Concepto: coordinador.** Un agente que reparte y no hace. Parte el trabajo, escribe los encargos y junta los resultados. Una **puerta** es el punto donde el trabajo se para hasta que alguien comprueba algo.

```mermaid
flowchart TD
    T([Tú]) --> C[coordinador]
    C -->|T-05| D1[desarrollador<br/>Excel]
    C -->|T-06| D2[desarrollador<br/>hallazgos]
    D1 --> V1[verificador]
    D2 --> V2[verificador]
    V1 --> P{{Puerta: los dos<br/>veredictos, contigo}}
    V2 --> P
    P --> J[Se juntan]
    J --> W[T-07 · el Word]
```

### Tarea 1.1 · ¿Se pueden hacer a la vez?

```
Mira T-05 y T-06 en docs/tareas.md y el código que hay. ¿Qué ficheros tocaría cada una? ¿Hay alguno en común?
```

→ **Qué esperar:** casi ninguno en común. Si coinciden en `Program.cs`, es una línea cada una y se arregla al juntar.

### Tarea 1.2 · Crea el coordinador

```
Crea el agente coordinador. Solo puede leer y lanzar otros agentes.

- Clasifica el cambio con docs/orquestacion/rutas.md.
- Cada encargo lleva objetivo, contexto con las rutas exactas, límites y qué devuelve.
- Pasa a cada agente la ruta de los ficheros, y no un resumen de lo que hizo el anterior.
- Para en cada puerta y me dice qué tengo que decidir.
```

---

## Ejercicio 2 · En paralelo

> 📘 **Concepto: copia de trabajo.** Dos agentes en la misma carpeta se pisarían. Con git, cada uno trabaja en su copia, con su rama, y luego se juntan. En inglés se llama *worktree*.

```mermaid
gitGraph
    commit id: "T-04"
    branch tarea/t-05-excel
    commit id: "Excel"
    checkout main
    branch tarea/t-06-hallazgos
    commit id: "hallazgos"
    checkout main
    merge tarea/t-05-excel
    merge tarea/t-06-hallazgos
    commit id: "T-07"
```

### Tarea 2.1 · Reparte

```
Usa el coordinador para las tareas T-05 y T-06.

Un desarrollador para cada una, a la vez, cada uno en su propia copia de trabajo y con su rama. Cuando acaben, pasa cada resultado a un verificador que no haya visto el trabajo. Para antes de juntar nada y enséñame los dos veredictos.
```

### Tarea 2.2 · Lee un encargo

Abre el trabajo de uno de los dos desarrolladores y mira con qué texto empezó:

| Parte | ¿Está? | ¿Qué dice? |
|---|---|---|
| Objetivo | | |
| Contexto, con rutas | | |
| Límites | | |
| Qué devuelve | | |

🔎 **Por qué mirarlo.** Si el resultado es malo, la causa suele estar aquí. Lo que falte en el encargo, añádelo a las instrucciones del coordinador.

---

## Ejercicio 3 · Junta y comprueba

> 📘 **Concepto: *pull request*.** Pedir que alguien mire tu rama antes de juntarla con la buena. Se ven los cambios línea a línea y se puede comentar.

### Tarea 3.1 · Las dos puertas

Con los dos veredictos delante:

```
Abre un pull request por cada rama, con el issue que cierra y la tabla del verificador. No los juntes: los reviso yo.
```

### Tarea 3.2 · Pruébalo con las manos

| Prueba | Tiene que pasar |
|---|---|
| Descargar el Excel | 15 filas y el mismo recuento que la pantalla |
| Cambiar un estado en el Excel | El recuento se mueve: son fórmulas |
| Abrir la revisión | H-01 y H-02 los primeros, porque bloquean |
| Decidir H-08 sin escribir quién | No deja, por RN-05 |
| Decidir H-08: «Se acepta», con tu nombre | Queda con la persona y la fecha |

### Tarea 3.3 · Junta

Si todo está bien, junta los dos *pull requests* y comprueba que las pruebas siguen pasando con las dos cosas dentro.

⚠️ **Error común.** Dar por hecho que, si cada rama funciona, las dos juntas también. Las pruebas se lanzan otra vez después de juntar.

---

## Ejercicio 4 · El Word, con un botón

> 📘 **Concepto: lo que hace la IA y lo que hace el programa.** La habilidad del laboratorio 3 escribe un informe distinto cada vez: vale para pensar. El botón lo saca siempre igual y al instante: vale para entregar.

### Tarea 4.1 · El encargo

```
Construye la T-07: GET /api/proyectos/P-101/revision.docx.

- Primero una tabla resumen: número, hallazgo, gravedad y decisión.
- Después el detalle, de mayor a menor gravedad.
- La decisión, con quién y cuándo, si la hay.
- La fecha en que se crea el documento.

La prueba tiene que volver a abrir el Word y encontrar los ocho hallazgos en orden.
```

### Tarea 4.2 · Compáralos

Pon al lado el Word del laboratorio 3 y este. Rellena:

| | Habilidad | Aplicación |
|---|---|---|
| ¿Sale igual dos veces? | | |
| ¿Encuentra hallazgos nuevos? | | |
| ¿Cuánto tarda? | | |
| ¿Cuándo usarías cada uno? | | |

---

## ✅ Cuándo está terminado

- [ ] Dos agentes han trabajado a la vez, cada uno en su rama.
- [ ] Has leído un encargo y tiene las cuatro partes.
- [ ] El Excel y la pantalla dicen lo mismo.
- [ ] No se puede decidir un hallazgo sin decir quién.
- [ ] El Word trae los ocho hallazgos, en orden, y la decisión de H-08.
- [ ] Las pruebas pasan después de juntar.

## Compara con la referencia

Rama `paso-7-documentos`, y `docs/ARQUITECTURA-AGENTES.md` para ver el ciclo completo dibujado.

## Reto

Apunta en `docs/hoja-de-consumo.md` lo que esperabas gastar en cada tarea y lo que has gastado. ¿Compensó hacerlas a la vez?

## Lo que has practicado

Repartir, esperar en las puertas y comprobar lo junto. **En el laboratorio 10** le das la vuelta: ¿y si el que comprueba no se entera?
