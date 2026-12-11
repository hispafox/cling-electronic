# 🧪 Laboratorio 11 · Un cambio, de principio a fin

Compras propone usar un cable de 1,5 mm² en lugar del de 0,75 mm², porque es el que tiene precio. Parece poca cosa. En este laboratorio sigues ese cambio por toda la cadena, con un equipo que no programa: hace ingeniería.

> ⏱️ 45 min · **Cuenta:** Claude Code · **Carpeta:** la del laboratorio 4, o cualquiera posterior

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Dos equipos: el del producto y el de la aplicación | Ejercicio 1 |
| Control de cambios | Ejercicio 2 |
| Protocolo de ensayo | Ejercicio 3 |

## Punto de partida

| Entra | Qué usarás |
|---|---|
| `docs/PROCESOS-DE-INGENIERIA.md`, de la rama `paso-4-especificacion` | Los ocho procesos |
| `docs/diseno.md` | Secciones 2.1, 7.4, 8.3, 9 y 10 |
| `docs/escandallo.md` | Sección 1 |
| `datos/matriz.csv` | R-07 y R-12 |

| Sale | Qué es |
|---|---|
| `.claude/skills/gestion-de-cambios/SKILL.md` | El proceso, guardado |
| `.claude/agents/gestor-de-cambios.md` | Quien lo lleva |
| `cambios/C-001-cable-de-red.md` | El estudio del cambio |
| `entregables/ensayos/R-05-protocolo.docx` | Un protocolo para el laboratorio |

---

## Ejercicio 1 · Dos equipos

> 📘 **Concepto: dos equipos.** Uno construye la aplicación: analista, desarrollador, verificador. Otro trabaja sobre el producto: revisores, ensayos, cambios y compras. Comparten las normas, y no se mezclan.

```mermaid
flowchart TB
    subgraph P[El producto]
        J[jefe-de-proyecto] --> G[gestor-de-cambios]
        J --> E[ingeniero-de-ensayos]
        J --> K[compras]
        G --> R[revisores]
    end
    subgraph A[La aplicación]
        C[coordinador] --> D[desarrollador]
        C --> V[verificador]
    end
    P -->|«esto lo repetimos igual<br/>cada semana»| A
```

### Tarea 1.1 · ¿De quién es?

| Petición | ¿Producto o aplicación? |
|---|---|
| El cable de 1,5 mm² es el que tiene precio | |
| Que se pueda filtrar por componente | |
| Falta el ensayo de la luz de aviso | |
| El Word de la revisión no lleva el logotipo | |

---

## Ejercicio 2 · El cambio

> 📘 **Concepto: control de cambios.** Antes de cambiar algo, se escribe a qué afecta, qué cuesta y quién lo aprueba. El cambio pequeño es el que más se escapa, porque nadie pregunta.

```mermaid
flowchart LR
    P[Petición] --> R[Requisitos]
    R --> D[Diseño<br/>y cálculos]
    D --> E[Ensayos que<br/>hay que repetir]
    E --> C[Coste y plazo]
    C --> O[Documentos que hay<br/>que volver a entregar]
    O --> X{Aprobar · pedir<br/>más datos · rechazar}
```

### Tarea 2.1 · Crea el proceso y quien lo lleva

```
Crea la habilidad gestion-de-cambios. Recibe una petición en una frase y deja cambios/C-<número>-<nombre>.md.

Sigue la cadena y dice qué toca en cada eslabón: requisitos, cálculos y piezas, ensayos que hay que repetir, coste y plazo, y documentos que hay que volver a entregar. «Sin efecto» también se escribe.

Termina con tres salidas: aprobar, pedir más datos o rechazar, y lo que supone cada una. La decisión la escribe una persona, con su nombre y la fecha.

Después crea el agente gestor-de-cambios, que la usa y que solo puede escribir en cambios/ y en entregables/.
```

### Tarea 2.2 · Estudia el del cable

```
Usa el gestor-de-cambios: compras propone cambiar el cable de red de 3 × 0,75 mm² por uno de 3 × 1,5 mm², que es el que tiene precio en el escandallo.
```

→ **Qué esperar:** estos eslabones, con estas respuestas o parecidas:

| Eslabón | Lo que tiene que decir |
|---|---|
| Requisitos | R-12, la tierra, sigue valiendo. R-07, sin efecto |
| Diseño, 8.3 y 9 | Hay que cambiar la sección en las dos tablas |
| Corriente | 4,30 A como máximo: el cable nuevo va más holgado |
| Diseño, 7.4 | El pasacables y el dispositivo antitracción son para otro diámetro |
| Ensayos | Repetir el de conexión a red y cable, de la sección 10 |
| Coste | 6,08 € en el escandallo. Falta el precio del de 0,75 mm² para comparar |

🔎 **Por qué aparece el pasacables.** El cable es más grueso. Es lo que nadie ve desde compras y lo primero que nota quien lo monta.

### Tarea 2.3 · Decide

Escribe tú la decisión al final del fichero, con tu nombre y la fecha. Si pides más datos, di cuáles y a quién.

⚠️ **Error común.** Pedirle a Claude que recomiende una salida y copiarla. Puede darte los argumentos. La firma dice que alguien los ha pensado.

---

## Ejercicio 3 · Cierra un hueco

> 📘 **Concepto: protocolo de ensayo.** Las instrucciones para que dos personas distintas hagan el mismo ensayo y les salga lo mismo.

### Tarea 3.1 · El protocolo de R-05

```
Escribe en Word el protocolo de ensayo de R-05, «Al terminar se enciende una luz», para el laboratorio. Guárdalo en entregables/ensayos/R-05-protocolo.docx.

Apartados: qué se comprueba, qué hace falta, pasos numerados, qué se anota en cada uno, cuándo cumple y una tabla de resultados vacía para tres muestras, con fecha y firma.

Los valores salen del diseño. Lo que no esté, «a definir por el equipo». Si hay riesgo para la persona, empieza por las precauciones.
```

→ **Qué esperar:** los ensayos a 207 V y a 253 V, que son los límites de la sección 8.2, y una precaución por trabajar con tensión de red.

### Tarea 3.2 · La prueba del compañero

Dale el protocolo a alguien de otro departamento. ¿Sabría hacerlo sin preguntarte nada? Cada pregunta que te haga es un paso que falta.

---

## ✅ Cuándo está terminado

- [ ] `cambios/C-001-cable-de-red.md` recorre toda la cadena, también donde no hay efecto.
- [ ] Has comprobado en el diseño dos de los eslabones.
- [ ] La decisión lleva un nombre y una fecha, y la has escrito tú.
- [ ] El protocolo dice cuándo cumple, con un valor o con «a definir».

## Compara con la referencia

Rama `paso-4-especificacion`: `docs/PROCESOS-DE-INGENIERIA.md`, `.claude/skills/gestion-de-cambios/` y `.claude/agents/gestor-de-cambios.md`. Hay más procesos hechos: no conformidades, escandallo, entregas, memoria de cálculo e informe de producto.

## Reto

Elige un proceso que hagas cada mes. Escribe en cinco líneas qué entra, qué sale y quién decide. Esas cinco líneas son ya tu próxima habilidad.

## Lo que te llevas

Un repositorio con sus normas, un equipo para el producto, otro para la aplicación y la costumbre de comprobar. Empieza por una habilidad, un documento y un mes.
