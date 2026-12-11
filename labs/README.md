# Laboratorios

Diez prácticas sobre el mismo proyecto, una línea ficticia de electrodomésticos. Cada una parte de ficheros preparados, así que puedes hacer la siguiente aunque no hayas acabado la anterior.

| N.º | Laboratorio | Día | Min | Qué necesitas | Qué te llevas |
|---|---|---|---|---|---|
| 1 | De dos documentos a los requisitos | Viernes | 25 | Claude, también gratuito | Un Word con los requisitos |
| 2 | La matriz de trazabilidad | Viernes | 25 | Claude, también gratuito | Un Excel que enseña lo que falta |
| 3 | Las normas y tu primera habilidad | Viernes | 35 | Claude Code | Un informe de revisión en Word |
| 4 | Un equipo de revisores | Viernes | 35 | Claude Code | El efecto de un cambio, visto por tres especialistas |
| 5 | Las pantallas, en Claude Design | Viernes | 30 | Claude, también gratuito | El diseño de una aplicación propia |
| 6 | De la especificación a los issues | Lunes | 20 | Claude Code y GitHub | Siete tareas que se pueden comprobar |
| 7 | El servidor: reglas e importación | Lunes | 40 | Claude Code y .NET 10 | Los requisitos guardados en una base de datos |
| 8 | La pantalla y la ficha | Lunes | 40 | Claude Code, .NET 10 y Node | La aplicación funcionando |
| 9 | Dos tareas a la vez | Martes | 40 | Claude Code | El Excel y los hallazgos, desde la aplicación |
| 10 | Poner a prueba al revisor | Martes | 25 | Claude Code | La seguridad de que tu revisión sirve |

## Qué fichero sale de cada uno

```mermaid
flowchart LR
    A[diseño base<br/>y escandallo] --> L1[Lab 1<br/>requisitos-v2.docx]
    L1 --> L2[Lab 2<br/>matriz-v1.xlsx]
    A --> L3[Lab 3<br/>CLAUDE.md, habilidad<br/>diseno-revision.docx]
    L3 --> L4[Lab 4<br/>tres agentes<br/>cambio-1100w.md]
    L2 --> L5[Lab 5<br/>docs/pantallas]
    L4 --> L6[Lab 6<br/>issues en GitHub]
    L5 --> L6
    L6 --> L7[Lab 7<br/>servidor] --> L8[Lab 8<br/>pantallas] --> L9[Lab 9<br/>Excel y Word<br/>de la aplicación] --> L10[Lab 10<br/>el revisor, a prueba]
```

Cada hoja marca con 📘 el momento en que aparece un concepto nuevo. Los tiempos son para hacerlo con calma: en clase se hace lo principal, y el resto queda para después.

**Una norma para todos:** solo datos inventados. Nada de planos, clientes ni nombres reales.

## Con qué se empieza

Se parte de cero: los laboratorios 1, 2 y 5 no necesitan carpeta, y el 3 empieza en una carpeta en blanco.

| Laboratorio | Lo mínimo que tiene que haber |
|---|---|
| 1 y 2 | Los dos documentos en Word: el diseño base y el escandallo |
| 3 | Una carpeta nueva con `docs/diseno.md`, `docs/escandallo.md`, `docs/img/` y `datos/matriz.csv` |
| 4 | La carpeta del laboratorio 3 |
| 5 | Nada |
| 6 | La carpeta del 4, más `docs/analisis-app.md`, `docs/especificacion-app.md`, `docs/tareas.md`, `docs/equipo.md`, `docs/orquestacion/` y `docs/pantallas/`, de la rama `paso-4-especificacion` |
| 7 a 10 | La carpeta del laboratorio anterior |

Los ficheros del laboratorio 3 están en la rama `main`. En GitHub, botón «Code» y «Download ZIP»: copia a tu carpeta solo `docs/` y `datos/`. Después inicia git, para poder volver atrás:

```
git init
git add -A
git commit -m "Material de partida"
```

## La cuenta que pide cada uno

- **1, 2 y 5:** cualquiera, también la gratuita.
- **3, 4 y del 6 al 10:** usan Claude Code, que pide un plan de pago.

**Nadie se queda parado por la cuenta.** Si la tuya no llega, sigue la demostración con la misma hoja y marca las comprobaciones sobre lo que se ve en pantalla. Las peticiones están escritas enteras para que repitas el laboratorio el día que la tengas.
