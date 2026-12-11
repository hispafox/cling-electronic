# 🧪 Laboratorio 6 · De la especificación a los issues

Tienes unas pantallas y una idea. Para construirla con agentes, o con personas, hace falta algo más: tareas pequeñas que cualquiera sepa decir si están hechas. Aquí las escribes y las publicas en GitHub.

> ⏱️ 35 min · **Cuenta:** Claude Code y GitHub · **Carpeta:** la del laboratorio 4

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Especificación | Ejercicio 1 |
| GitHub, repositorio y *push* | Ejercicio 2 |
| Issue y criterio de aceptación | Ejercicio 3 |

## Punto de partida

| Entra | De dónde |
|---|---|
| La carpeta del laboratorio 4 | La tuya |
| `docs/analisis-app.md`, `docs/especificacion-app.md`, `docs/tareas.md` | Rama `paso-4-especificacion` |
| `docs/orquestacion/`, `docs/ARQUITECTURA-AGENTES.md`, `docs/equipo.md` | La misma rama |
| `docs/pantallas/` | Las tuyas del laboratorio 5, o las de la rama |

| Sale | Qué es |
|---|---|
| `docs/especificacion-app.md`, con tu petición dentro o fuera | Qué se va a construir |
| Un repositorio privado en tu cuenta | El proyecto, a salvo |
| `docs/issues/t-01.md` a `t-07.md` y siete issues | El trabajo, repartido |

---

## Ejercicio 1 · Cierra lo que se va a construir

> 📘 **Concepto: especificación.** Dice qué tiene que pasar y cómo se sabe que pasa. No dice cómo se programa.

```mermaid
flowchart LR
    I[Lo que pide<br/>el equipo] --> A[Análisis<br/>el porqué y las reglas]
    A --> E[Especificación<br/>qué tiene que pasar]
    E --> T[Tareas<br/>en orden]
    T --> S[Issues<br/>uno por tarea]
```

### Tarea 1.1 · Léela tú primero

Abre `docs/especificacion-app.md` y busca la tabla «Qué hace». Son seis funciones, de F-01 a F-06. Lee la columna «Se da por buena cuando» de F-01:

> Con `datos/matriz.csv` entran 15 requisitos: 8 con ensayo, 3 parciales y 4 sin ensayo. Con una línea mala no entra ninguno y dice cuál es.

🔎 **Por qué los números.** «Importa bien la matriz» se puede discutir. «Entran 15: 8, 3 y 4» se comprueba en diez segundos.

### Tarea 1.2 · Mete tu petición

```
Lee docs/analisis-app.md, docs/especificacion-app.md y docs/tareas.md. El equipo pide además esto: [la columna que pediste en el laboratorio 5].

Dime:
- si cabe en la primera entrega o la dejarías para después, con el porqué
- qué regla, qué dato y qué pantalla toca
- qué pregunta tendría que contestar alguien antes de hacerla

Cuando te dé el visto bueno, actualiza la especificación y las tareas. Todavía no programes nada.
```

→ **Qué esperar:** una respuesta con un motivo. Si dice que sí a todo, pregúntale qué quitaría para que quepa.

---

## Ejercicio 2 · Sube el proyecto

> 📘 **Concepto: GitHub.** Un sitio donde guardar repositorios, que son carpetas con su historia de git. *Push* es subir tus commits. Un repositorio privado solo lo ves tú y quien invites.

```mermaid
sequenceDiagram
    participant C as Tu carpeta
    participant G as Git, en tu equipo
    participant H as GitHub
    C->>G: commit: una foto con su mensaje
    C->>G: otro commit
    G->>H: push: suben los dos
    H-->>G: pull: bajan los de los demás
```

### Tarea 2.1 · Mira qué va a salir de tu equipo

```
Voy a subir esta carpeta a GitHub. Antes, enséñame la lista de ficheros que se subirían y dime si hay algo que no debería salir de este equipo: datos reales, contraseñas o ficheros de otros con una licencia que no lo permita.
```

⚠️ **Error común.** Subir primero y mirar después. Aunque borres un fichero, se queda en la historia.

### Tarea 2.2 · Créalo

```
Crea en mi cuenta un repositorio privado llamado [nombre] y sube esta carpeta. Dime la dirección.
```

→ **Qué esperar:** un enlace. Ábrelo y comprueba que pone «Private».

---

## Ejercicio 3 · Un issue por tarea

> 📘 **Concepto: issue.** Una ficha de trabajo en GitHub, con su número y su conversación. El **criterio de aceptación** es la casilla que dice cuándo está hecha.

### Tarea 3.1 · Crea la habilidad que los escribe

```
Crea una habilidad llamada issues-desde-prd. Lee docs/especificacion-app.md y docs/tareas.md y escribe un borrador por tarea en docs/issues/, con esta forma:

# T-01 · <qué se consigue>
Como <quién>, quiero <qué>, para <para qué>.
## Criterios de aceptación
- [ ] <algo que se contesta con sí o no, con los números del proyecto>
## Qué queda fuera
## De dónde sale

Tiene que comprobar que cada función tiene al menos una tarea, enseñarme los borradores con el repositorio de destino y no publicar nada hasta que yo lo diga.
```

### Tarea 3.2 · Revisa los borradores

```
/issues-desde-prd
```

Antes de aprobar, comprueba estas cuatro tareas:

| Tarea | Un criterio que tiene que estar |
|---|---|
| T-01 | «Con ensayo» se rechaza si el requisito no tiene ensayos |
| T-02 | Entran 15 requisitos: 8, 3 y 4 |
| T-03 | Al pulsar «Sin ensayo» quedan R-05, R-06, R-11 y R-14 |
| T-06 | Decidir un hallazgo sin escribir quién lo decide se rechaza |

💡 **Pista.** Si un criterio dice «funciona correctamente», devuélvelo: «Cámbialo por algo que pueda comprobar mirando la pantalla».

### Tarea 3.3 · Publícalos

```
Aprobados. Publícalos en orden y enlaza cada uno con los issues de los que depende. Devuélveme la tabla con su número.
```

→ **Qué esperar:** siete issues, y el de T-03 enlazado con el de T-02.

---

## ✅ Cuándo está terminado

- [ ] Tu petición está en la especificación, dentro o fuera, con su porqué.
- [ ] El repositorio es privado y has mirado la lista antes de subir.
- [ ] Hay siete issues y las dependencias están enlazadas.
- [ ] Ningún criterio necesita una opinión para darse por cumplido.

## Compara con la referencia

`docs/issues/` y `.claude/skills/issues-desde-prd/`, en la rama `paso-4-especificacion`.

## Reto

Crea la habilidad `estimar-tareas`: horas con tres valores, optimista, probable y pesimista, en Excel. ¿En qué tarea hay más distancia? Ahí está la duda que hay que resolver primero.

## Lo que has practicado

Escribir el trabajo de manera que se pueda repartir. **En el laboratorio 7** lo coge un agente, y otro comprueba lo que ha hecho.
