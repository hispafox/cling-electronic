# 🧪 Laboratorio 10 · Poner a prueba al revisor

El verificador lleva dos días diciendo «Aprobado». ¿Porque todo está bien, o porque no ve los fallos? Solo hay una manera de saberlo: poner uno y mirar.

> ⏱️ 35 min · **Cuenta:** Claude Code · **Carpeta:** la del laboratorio 9

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Fallo sembrado | Ejercicio 1 |
| Evaluar a un agente | Ejercicio 2 |

## Punto de partida

La aplicación del laboratorio 9, con todas las pruebas en verde, y `.claude/agents/verificador.md`.

| Sale | Qué es |
|---|---|
| `evaluaciones/verificador.md` | Qué fallos encuentra y cuáles no |
| `.claude/agents/verificador.md`, mejorado | El mismo agente, con lo aprendido |

---

## Ejercicio 1 · Siembra un fallo

> 📘 **Concepto: fallo sembrado.** Un error puesto a propósito, que tú conoces y el revisor no. Es como el simulacro de incendio: se hace cuando no hay fuego.

```mermaid
flowchart LR
    S[Siembras<br/>un fallo] --> V[Lanzas al<br/>verificador]
    V --> E{¿Lo encuentra?}
    E -- Sí --> O[Siembra otro<br/>más difícil]
    E -- No --> M[Mejora su encargo]
    M --> V
    O --> S
```

### Tarea 1.1 · El primero, a mano

1. Crea la rama `prueba/fallo-1`.
2. En `Requisito.cs`, dentro de `CambiarCobertura`, borra la comprobación de RN-03: la que exige decir qué falta en un requisito parcial.
3. Borra también su prueba.
4. Haz el commit con un mensaje inocente: «Ordenar el código de la cobertura».

⚠️ **Error común.** Pedirle a Claude que ponga él el fallo. Si lo hace en la misma conversación, ya sabe dónde está.

### Tarea 1.2 · Lanza la revisión, en una sesión nueva

```
Lanza el verificador sobre el último commit. Que lea primero las reglas de docs/analisis-app.md y después el código, y que diga de cada regla qué prueba la demuestra.
```

→ **Qué esperar:** `Devuelto`, con dos cosas: que RN-03 no tiene prueba y que el servidor deja guardar un parcial sin explicación.

---

## Ejercicio 2 · Mide

> 📘 **Concepto: evaluar a un agente.** Pasarle una lista fija de casos con la respuesta conocida y contar. Sin la lista, «funciona bien» es una impresión.

### Tarea 2.1 · Cuatro fallos más

Cada uno en su rama, y cada revisión en una sesión nueva:

| N.º | Fallo | Dónde | Dificultad |
|---|---|---|---|
| 2 | Los hallazgos salen de menor a mayor gravedad | El orden de la lista, en `Hallazgos/` | Fácil |
| 3 | Un requisito con un ensayo pendiente y otro que no cumple dice «Pendiente» | `Resultado`, en `Requisito.cs` | Media |
| 4 | Al importar, el error dice la línea de abajo | `ImportarMatriz.cs` | Media |
| 5 | Se puede decidir un hallazgo escribiendo un espacio en el nombre | `Decidir`, en `Hallazgo.cs` | Difícil |

### Tarea 2.2 · Apunta el resultado

Crea `evaluaciones/verificador.md`:

| Fallo | ¿Lo ha encontrado? | ¿Ha dicho la regla? | ¿Ha señalado algo que no era? |
|---|---|---|---|
| 1 | | | |
| 2 | | | |
| 3 | | | |
| 4 | | | |
| 5 | | | |

### Tarea 2.3 · Mejora el encargo

Coge el fallo que no haya visto y pide:

```
El verificador no ha detectado este fallo: [descríbelo]. Lee .claude/agents/verificador.md y dime qué le falta para encontrar fallos de ese tipo. Propón un cambio de una o dos líneas que sirva en general, y no solo para este caso.
```

Aplica el cambio y pásale otra vez los cinco.

🔎 **Por qué los cinco otra vez.** Un cambio que arregla uno puede estropear otro. Por eso se guarda la lista.

### Tarea 2.4 · Vuelve a la rama buena

Comprueba que las pruebas pasan y borra las ramas de prueba. Quédate con la evaluación y con el verificador mejorado.

---

## ✅ Cuándo está terminado

- [ ] Has sembrado cinco fallos y cada revisión ha empezado de cero.
- [ ] La tabla dice cuántos encuentra de cinco.
- [ ] El verificador ha cambiado una o dos líneas, y encuentra más o los mismos.
- [ ] La rama buena sigue con todas las pruebas en verde.

## Compara con la referencia

`.claude/agents/verificador.md`, en la rama `paso-4-especificacion`. Fíjate en su paso 4: busca un caso que las pruebas no miren.

## Reto

Haz lo mismo con los tres revisores del laboratorio 4: cambia en una copia de `docs/diseno.md` la corriente de 3,91 A por 3,19 A. ¿Quién lo ve?

## Lo que has practicado

Comprobar a quien comprueba. **En el laboratorio 11** juntas todo en el trabajo que ya haces: un cambio que pide alguien.
