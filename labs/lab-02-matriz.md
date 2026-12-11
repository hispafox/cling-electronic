# 🧪 Laboratorio 2 · La matriz de trazabilidad

Un requisito sin ensayo es una promesa. La matriz pone cada requisito al lado de lo que lo demuestra, y los huecos se ven solos.

> ⏱️ 25 min · **Cuenta:** cualquiera, también la gratuita · **Carpeta:** ninguna

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Trazabilidad | Ejercicio 1 |
| Recuento con fórmulas | Ejercicio 2 |

## Punto de partida

| Entra | Qué usarás |
|---|---|
| El proyecto del laboratorio 1, con `requisitos-v2.docx` | La lista de requisitos |
| `CLING-diseno-base.docx`, sección 10 | Nueve ensayos de norma y cinco ensayos funcionales propios |
| `CLING-datos-ejemplo.xlsx` | Nueve hojas con los datos de seis productos |

El Word y el Excel están en la carpeta [`material/`](https://github.com/hispafox/cling-electronic/tree/main/material) del repositorio.

| Sale | Qué lleva |
|---|---|
| `matriz-v1.xlsx` | Hoja «Trazabilidad», con nueve columnas y el recuento, y hoja «Propuestas» |
| `cuadro-proyectos.xlsx` | El estado de los seis productos |

Si no hiciste el laboratorio 1, adjunta el diseño base a una conversación nueva y pide primero los requisitos.

---

## Ejercicio 1 · Construye la matriz

> 📘 **Concepto: trazabilidad.** Poder seguir un requisito hasta su prueba, y volver. Si la cadena se corta, ahí hay algo sin comprobar.

```mermaid
flowchart LR
    R[Requisito<br/>R-04 · suenan tres pitidos] --> D[Diseño<br/>secciones 2.2 y 6.3]
    D --> E[Ensayo<br/>a 207 V y a 253 V]
    E --> S[Resultado<br/>pendiente]
    S --> V[Evidencia<br/>informe firmado]
```

### Tarea 1.1 · Pídela

```
Con los requisitos de requisitos-v2.docx, hazme la matriz de trazabilidad en un Excel llamado matriz-v1.xlsx.

Hoja «Trazabilidad», una fila por requisito, con estas columnas en este orden: Requisito, Qué tiene que cumplir, De dónde sale, Sección del diseño, Componentes, Ensayo previsto, Estado, Qué falta, Evidencia.

En «Ensayo previsto» pon solo los que ya están en la sección 10 del diseño. Si ninguno lo comprueba, deja la celda vacía.

El estado es «Con ensayo», «Parcial» o «Sin ensayo», cada uno con su color. Arriba, el recuento de cada estado con fórmulas.

Al terminar, dime en tres frases qué requisitos se quedan sin ensayo.
```

→ **Qué esperar:** unas quince filas. Compara estas cuatro:

| Requisito | Ensayo de la sección 10 | Estado |
|---|---|---|
| Suenan tres pitidos al terminar | Los tres pitidos suenan completos, a 207 V y a 253 V | Con ensayo |
| El tiempo se elige en 7 niveles | Uniformidad de tostado en los 7 niveles | Parcial: no mide los segundos |
| Se enciende una luz al terminar | | Sin ensayo |
| El botón de cancelar suelta el carro | | Sin ensayo |

🔎 **Por qué «solo los que ya están».** Sin esa frase, Claude rellena los huecos con ensayos razonables que nadie ha aprobado. La matriz saldría verde y estaría mintiendo.

### Tarea 1.2 · Compruébala

1. Abre el diseño por la sección 10.
2. Elige un requisito «Con ensayo» y busca su ensayo.
3. Elige uno «Sin ensayo» y comprueba que de verdad no está.

⚠️ **Error común.** Dar por cubierto un requisito porque el ensayo se parece. El del aviso comprueba los pitidos, y la luz también forma parte del aviso.

---

## Ejercicio 2 · Que el Excel trabaje

> 📘 **Concepto: recuento con fórmulas.** Un número escrito a mano caduca en cuanto alguien toca una celda. Una fórmula se mantiene sola.

### Tarea 2.1 · Pruébalo

1. Cambia a mano el estado de un requisito.
2. Mira el recuento.

→ **Qué esperar:** el recuento cambia. Si no lo hace, son números fijos:

```
El recuento está escrito a mano. Cámbialo por fórmulas que lean la columna «Estado».
```

### Tarea 2.2 · Propón los ensayos que faltan

```
Para cada requisito sin ensayo, propón uno: qué se hace, con qué se mide y qué resultado lo da por bueno. Ponlos en una hoja aparte llamada «Propuestas», sin tocar la matriz. Si un valor no está en los documentos, escribe «a definir por el equipo».
```

→ **Qué esperar:** una hoja nueva. La matriz sigue con los mismos huecos.

---

## Ejercicio 3 · Seis productos a la vez

Adjunta `CLING-datos-ejemplo.xlsx`, con más de mil filas de seis electrodomésticos.

### Tarea 3.1 · El cuadro de mando

```
Con este Excel, hazme un cuadro de los seis proyectos: fase, requisitos sin ningún ensayo, ensayos que no cumplen y ensayos pendientes. Guárdalo como cuadro-proyectos.xlsx, en una hoja nueva llamada «Cuadro», con fórmulas que lean las otras. Debajo, en dos frases, qué proyecto mirarías primero y por qué.
```

→ **Qué esperar:** estos números, sin diferencias:

| Proyecto | Producto | Fase | Sin ensayo | No cumplen | Pendientes |
|---|---|---|---|---|---|
| P-101 | Tostadora de dos ranuras | Diseño | 6 | 4 | 55 |
| P-102 | Freidora de aire de 4 litros | Prototipo | 8 | 4 | 33 |
| P-103 | Batidora de vaso | Validación | 9 | 6 | 13 |
| P-104 | Cafetera de cápsulas | Producción | 6 | 12 | 0 |
| P-105 | Placa de inducción portátil | Diseño | 7 | 2 | 56 |
| P-106 | Purificador de aire | Prototipo | 5 | 5 | 41 |

La cafetera ya se fabrica y es la que más ensayos tiene sin cumplir.

### Tarea 3.2 · Comprueba un número

En la hoja «Ensayos», filtra «Resultado» por «No cumple» y «Requisito» por los que empiezan por `P-104`. Tienen que quedar 12 filas.

### Tarea 3.3 · Baja al detalle

```
De P-104, dame los doce ensayos que no cumplen: requisito, qué tiene que cumplir, límite, medida y cuánto se desvía en porcentaje. Ordénalos de mayor a menor desviación y marca los que son de seguridad según la hoja Requisitos.
```

→ **Qué esperar:** doce filas. Comprueba a mano la primera: la desviación es la diferencia entre la medida y el límite, dividida entre el límite.

---

## ✅ Cuándo está terminado

- [ ] Hay una fila por requisito y los huecos se ven.
- [ ] El recuento cambia al tocar un estado.
- [ ] Has comprobado dos filas contra la sección 10.
- [ ] Los ensayos propuestos están en otra hoja.
- [ ] El cuadro de los seis proyectos dice doce ensayos sin cumplir en P-104.

## Compara con la referencia

`datos/matriz.csv`, en el repositorio: 15 requisitos, 8 con ensayo, 3 parciales y 4 sin ninguno. Los cuatro son R-05, R-06, R-11 y R-14. Si a ti te sale otro reparto, busca en qué requisito no estáis de acuerdo y decide quién tiene razón.

## Reto

```
Agrupa las no conformidades por causa, con su coste y el porcentaje acumulado, y haz el gráfico. Dime qué tres causas atacarías.
```

Las tres primeras tienen que sumar el 59 % de 16.522,83 €.

## Lo que has practicado

Pedir un Excel que se mantiene solo y poner límites para que no rellene huecos. **En el laboratorio 3** esto deja de ser una conversación: lo guardas para que salga igual cada vez.
