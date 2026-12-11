# 🧪 Laboratorio 7 · El servidor: reglas e importación

Empieza la aplicación. Primero lo que no se ve: guardar los requisitos, hacer cumplir las reglas e importar la matriz. Un agente lo construye y otro, que no ha visto cómo, lo comprueba.

> ⏱️ 50 min · **Cuenta:** Claude Code · **Instalado:** .NET 10 · **Carpeta:** la del laboratorio 6

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Regla de negocio y rama | Ejercicio 1 |
| Prueba automática | Ejercicio 2 |
| Quien construye no verifica | Ejercicio 3 |
| Todo o nada | Ejercicio 4 |

## Punto de partida

| Entra | Qué usarás |
|---|---|
| `docs/analisis-app.md` | Las reglas RN-01 a RN-04 y RN-06, y el modelo de datos |
| `docs/issues/t-01.md` y `t-02.md` | Los criterios |
| `datos/matriz.csv` | 16 líneas: la cabecera y 15 requisitos |

| Sale | Qué es |
|---|---|
| `src/Cuaderno.Api/` | El servidor |
| `pruebas/Cuaderno.Pruebas/` | Sus pruebas |
| `.claude/agents/verificador.md` | Quien comprueba |

---

## Ejercicio 1 · Las reglas, antes que el código

> 📘 **Concepto: regla de negocio.** Algo que tiene que cumplirse siempre, lo pida quien lo pida. No es una decisión del programador.

| Regla | Dice |
|---|---|
| RN-01 | El número de un requisito es único en su producto y no se reutiliza |
| RN-02 | «Con ensayo» y «Parcial» exigen al menos un ensayo |
| RN-03 | «Parcial» exige decir qué falta |
| RN-04 | El resultado se calcula: si falla uno, «No cumple»; si falta alguno por hacer, «Pendiente»; si todos salen bien, «Cumple» |

### Tarea 1.1 · Juega a ser el ordenador

Contesta antes de seguir. Las soluciones están al final.

1. R-05 no tiene ensayos. ¿Se puede marcar «Parcial»?
2. Un requisito tiene tres ensayos: cumple, pendiente y no cumple. ¿Cuál es su resultado?
3. Otro no tiene ninguno. ¿Su resultado es «Pendiente»?

### Tarea 1.2 · Abre una rama

> 📘 **Concepto: rama.** Una copia del proyecto donde trabajar sin tocar la buena. Si sale bien, se junta. Si no, se tira.

```
Crea la rama tarea/t-01-dominio y cámbiate a ella.
```

---

## Ejercicio 2 · Construye la T-01

> 📘 **Concepto: prueba automática.** Un programa que usa tu programa y dice si hace lo que debe. Se escribe una vez y se lanza siempre.

```mermaid
flowchart LR
    P[Escribe la prueba] --> R[Falla: aún<br/>no hay código]
    R --> C[Escribe el<br/>código justo]
    C --> V[Pasa]
    V --> O[Ordena, y<br/>sigue pasando]
    O --> P
```

### Tarea 2.1 · El encargo

```
Construye la tarea T-01 de docs/tareas.md. .NET 10 con API mínima, EF Core y SQLite, en src/Cuaderno.Api, y las pruebas con xUnit en pruebas/Cuaderno.Pruebas.

Orden de trabajo:
1. Escribe las pruebas de RN-01 a RN-04, un caso que cumple y otro que no para cada una. Enséñame sus nombres.
2. Escribe el código más corto que las pasa. Las reglas van en las clases, no en las rutas.
3. Si una regla no se cumple, el mensaje tiene que entenderlo una persona de calidad.

No arranques el servidor: eso lo hago yo. Al acabar, enséñame el resultado de las pruebas tal cual.
```

→ **Qué esperar:** primero, nombres de pruebas que se leen como frases. Después, el código y un resultado con todas en verde.

### Tarea 2.2 · Lee una regla en el código

Abre `Requisito.cs` y busca `CambiarCobertura`. Aunque no programes, vas a reconocer RN-02 y RN-03.

🔎 **Por qué ahí.** Si la regla estuviera en la pantalla, bastaría con otra pantalla para saltársela.

---

## Ejercicio 3 · Que lo compruebe otro

> 📘 **Concepto: quien construye no verifica.** El agente que ha escrito el código ya está convencido de que funciona. Hace falta alguien que empiece de cero.

### Tarea 3.1 · Crea el verificador

```
Crea el agente verificador. Puede leer y lanzar pruebas, y no puede modificar ficheros.

1. Lee la función en docs/especificacion-app.md antes de mirar el código.
2. Hace una tabla: la condición, la prueba que la demuestra y el resultado.
3. Busca un caso que las pruebas no miren.
4. Termina con «Aprobado» o «Devuelto», con las filas que fallan. Una condición sin prueba cuenta como fallo.
```

### Tarea 3.2 · Lánzalo

```
Lanza el verificador sobre la T-01.
```

→ **Qué esperar:** una tabla con las cuatro reglas. Si devuelve algo, que lo corrija el desarrollador y vuelve a lanzarlo. Dos vueltas como mucho.

⚠️ **Error común.** Contarle al verificador lo que ha hecho el otro. Dale la especificación y el código, nada más.

---

## Ejercicio 4 · Importa la matriz

> 📘 **Concepto: todo o nada.** O entran las quince líneas o no entra ninguna. Media matriz engaña más que no tenerla, porque parece completa.

```mermaid
flowchart TD
    F[matriz.csv] --> L[Lee todas las líneas]
    L --> E{¿Alguna mala?}
    E -- Sí --> M[No guarda nada<br/>Dice línea y motivo]
    E -- No --> G[Guarda las 15]
    G --> R[8 con ensayo<br/>3 parciales<br/>4 sin ensayo]
```

### Tarea 4.1 · El encargo

```
Construye la T-02 en la ruta POST /api/proyectos/P-101/importar. Separador punto y coma, UTF-8 con BOM.

Pruebas que tienen que estar:
- datos/matriz.csv deja 15 requisitos: 8 con ensayo, 3 parciales y 4 sin ensayo
- un estado que no existe rechaza el fichero entero y dice la línea
- importar dos veces avisa de los números repetidos
- un texto con punto y coma entre comillas entra bien
- un fichero vacío tiene su propio mensaje
```

### Tarea 4.2 · Rómpelo tú

1. Copia `datos/matriz.csv` como `datos/matriz-mala.csv`.
2. En la línea de R-08, cambia `Parcial` por `A medias`.
3. Pide:

```
Añade una prueba que importe datos/matriz-mala.csv y compruebe que no entra ninguno y que el mensaje nombra la línea 9 y R-08.
```

→ **Qué esperar:** la prueba pasa. R-08 está en la línea 9 porque la primera es la cabecera.

---

## ✅ Cuándo está terminado

- [ ] Las reglas están en las clases, con dos pruebas cada una.
- [ ] El verificador ha dicho «Aprobado», y sabes por qué.
- [ ] La matriz deja 15 requisitos: 8, 3 y 4.
- [ ] Con la línea mala no entra ninguno.
- [ ] Todo está en una rama, con sus commits.

**Soluciones de la tarea 1.1:** 1, no, lo impide RN-02. 2, «No cumple», porque se mira primero lo que falla. 3, no tiene resultado: «Pendiente» es que hay un ensayo sin hacer, y aquí no hay ninguno.

## Compara con la referencia

Rama `paso-5-servidor`. Compara los nombres de las pruebas: son la mejor descripción de lo que hace el programa.

## Reto

```
¿Qué debería pasar si importo una matriz con un requisito que ya existe pero con otro texto? Dame tres opciones con lo que gana y lo que pierde cada una. No programes nada.
```

Elige una y escríbela como decisión en `docs/decisiones/`.

## Lo que has practicado

Pedir pruebas antes que código y separar a quien hace de quien comprueba. **En el laboratorio 8**, por fin, se ve.
