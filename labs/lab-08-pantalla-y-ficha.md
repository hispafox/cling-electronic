# 🧪 Laboratorio 8 · La pantalla y la ficha

El servidor ya sabe las reglas. Ahora le pones cara, siguiendo el diseño del laboratorio 5, y cierras con tus manos el primer hueco de la matriz.

> ⏱️ 50 min · **Cuenta:** Claude Code · **Instalado:** .NET 10 y Node · **Carpeta:** la del laboratorio 7

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| API | Ejercicio 1 |
| Los cuatro estados de una pantalla | Ejercicio 1 |
| Una regla, un solo sitio | Ejercicio 2 |
| Ruta ligera | Ejercicio 3 |

## Punto de partida

| Entra | Qué usarás |
|---|---|
| `docs/pantallas/1-requisitos.html` y `2-ficha.html` | El aspecto |
| `docs/issues/t-03.md` y `t-04.md` | Los criterios |
| El servidor del laboratorio 7 | Los datos |

| Sale | Qué es |
|---|---|
| `src/cuaderno-web/` | La aplicación que se ve, en React |

---

## Ejercicio 1 · La lista

> 📘 **Concepto: API.** La ventanilla del servidor. La pantalla pide por una ruta y recibe datos, sin saber cómo se guardan.

```mermaid
sequenceDiagram
    actor P as Tú
    participant W as Pantalla<br/>localhost:5173
    participant A as Servidor<br/>localhost:5001
    participant S as SQLite
    P->>W: abre la aplicación
    W->>A: GET /api/proyectos/P-101/requisitos
    A->>S: busca
    S-->>A: 15 requisitos
    A-->>W: recuento y lista
    W-->>P: tabla, con 8, 3 y 4
```

> 📘 **Concepto: los cuatro estados.** Toda pantalla puede estar cargando, vacía, con error o con datos. Si solo diseñas la última, las otras tres salen en blanco.

### Tarea 1.1 · El encargo

```
Construye la T-03 en src/cuaderno-web, con React, TypeScript y Vite. Puerto 5173, y las llamadas a /api van al servidor en https://localhost:5001.

El aspecto es el de docs/pantallas/1-requisitos.html: mismas columnas, colores y medidas.

Tiene que funcionar:
- el recuento, que al pulsarlo filtra
- el filtro por origen, combinado con el anterior
- importar la matriz desde un fichero
- los cuatro estados: cargando, vacía, con error y con datos

Pruebas de los filtros, de la pantalla vacía y del error al importar. No arranques nada.
```

### Tarea 1.2 · Arráncala tú

En una terminal, el servidor:

```
cd src/Cuaderno.Api
dotnet run
```

En otra, la pantalla:

```
cd src/cuaderno-web
npm install
npm run dev
```

Abre `http://localhost:5173`.

→ **Qué esperar:** la pantalla vacía, que te explica cómo importar la matriz. Es la primera que verá cualquiera.

⚠️ **Error común.** Si dice que no puede conectar, mira el puerto en `src/Cuaderno.Api/Properties/launchSettings.json` y compáralo con `vite.config.ts`. Mira antes de cambiar nada.

### Tarea 1.3 · Importa y comprueba

1. Importa `datos/matriz-mala.csv`. Tiene que decir la línea 9 y no cargar nada.
2. Importa `datos/matriz.csv`.

| Filtro | Tiene que enseñar |
|---|---|
| Todos | 15 |
| Con ensayo | 8 |
| Parcial | R-02, R-08 y R-13 |
| Sin ensayo | R-05, R-06, R-11 y R-14 |
| Sin ensayo y origen «Seguridad» | R-11 y R-14 |

---

## Ejercicio 2 · La ficha

> 📘 **Concepto: una regla, un solo sitio.** La pantalla no sabe por qué no se puede guardar. Enseña el motivo que le da el servidor. Si la regla cambia, se cambia una vez.

### Tarea 2.1 · El encargo

```
Construye la T-04 siguiendo docs/pantallas/2-ficha.html: ver el requisito, añadir un ensayo, anotar su resultado con fecha y evidencia, y cambiar la cobertura y qué falta.

Si el servidor no deja guardar, enseña su motivo al lado del botón. No repitas las reglas en React.
```

### Tarea 2.2 · Cierra el hueco de R-05

Hazlo en este orden y apunta qué contesta la aplicación:

| Paso | Qué haces | Qué tiene que pasar |
|---|---|---|
| 1 | Abres R-05 y marcas «Con ensayo» | No deja, y dice que no tiene ningún ensayo |
| 2 | Añades el ensayo «La luz se enciende al terminar, a 207 V y a 253 V» | Aparece, en «Pendiente» |
| 3 | Marcas «Parcial» y dejas vacío qué falta | No deja, y lo pide |
| 4 | Marcas «Con ensayo» | Guarda |
| 5 | Anotas el resultado «Cumple», con la fecha de hoy | El resultado del requisito pasa a «Cumple» |
| 6 | Vuelves a la lista | 9 con ensayo, 3 parciales y 3 sin ensayo |

---

## Ejercicio 3 · Un retoque

> 📘 **Concepto: ruta ligera.** No todo cambio necesita al equipo entero. Si se entiende y no toca la seguridad, un requisito aprobado, los datos guardados ni una decisión escrita, lo hace uno solo.

### Tarea 3.1 · Clasifica antes de pedir

| Cambio | ¿Ligera o completa? |
|---|---|
| Que el botón diga «Importar la matriz» | |
| Ordenar la lista por cobertura | |
| Que se pueda borrar un requisito | |

Comprueba tus respuestas con `docs/orquestacion/rutas.md`. Borrar un requisito choca con RN-01: los documentos entregados lo citan.

### Tarea 3.2 · Haz uno ligero

```
Haz que el botón diga «Importar la matriz». Es un cambio pequeño: hazlo tú, lanza las pruebas y enséñame el commit antes de guardarlo.
```

---

## ✅ Cuándo está terminado

- [ ] Los cinco filtros de la tabla salen bien.
- [ ] El error al importar dice la línea.
- [ ] R-05 está cerrado y el recuento dice 9, 3 y 3.
- [ ] Al leer el código de la pantalla no encuentras ninguna regla.
- [ ] Las pruebas del servidor y de la pantalla pasan.

## Compara con la referencia

Rama `paso-6-pantallas`. Ponla al lado de tu diseño del laboratorio 5: ¿qué ha cambiado al hacerla de verdad?

## Reto

Pásale la pantalla a alguien que no la haya visto y pídele que cierre R-06 sin ayudarle. Apunta dónde duda. Esa lista vale más que cualquier opinión.

## Lo que has practicado

Construir sobre un diseño y mantener las reglas en su sitio. **En el laboratorio 9** quedan tres tareas, y dos se pueden hacer a la vez.
