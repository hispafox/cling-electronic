# 🧪 Laboratorio 12 · Hablar con la aplicación

Hasta ahora Claude ha construido la aplicación. En este laboratorio la usa: le preguntas por tus productos y contesta con los datos de ahora mismo, y le pides que apunte cosas y las apunta. Siempre con las mismas reglas que la pantalla.

> ⏱️ 35 min · **Cuenta:** Claude Code · **Carpeta:** el proyecto descargado, en la rama `paso-9-mcp`

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Servidor MCP | Ejercicio 1 |
| Herramienta | Ejercicio 1 |
| Las mismas reglas para todos | Ejercicio 3 |

## Punto de partida

| Entra | Qué usarás |
|---|---|
| La rama `paso-9-mcp` del proyecto | La aplicación, con cuarenta productos y su servidor MCP |
| `.mcp.json`, en la raíz | La dirección a la que se conecta Claude |
| `INSTALACION.md` | Cómo se descarga y cómo se arranca, si no lo has hecho todavía |

| Sale | Qué es |
|---|---|
| Claude conectado a la aplicación | Se ve en `/mcp` |
| R-05 del P-201, con su ensayo | Se ve en la pantalla |
| Una propuesta de decisión para dos hallazgos | La decides tú, en la pantalla |

---

## Ejercicio 1 · Conéctala

> 📘 **Concepto: servidor MCP.** Lo que permite a Claude usar un programa: le dice qué puede pedirle y con qué datos. Son las siglas de *Model Context Protocol*, y lo entienden muchas aplicaciones, no solo esta.

```mermaid
flowchart LR
    T[Tú] -->|con tus palabras| C[Claude]
    C -->|elige una herramienta| M[Servidor MCP]
    P[La pantalla] --> R
    M --> R[Las reglas]
    R --> D[(Los datos)]
```

### Tarea 1.1 · Mira la conexión

Abre `.mcp.json`. Es todo lo que hace falta para conectarla:

```
{
  "mcpServers": {
    "cuaderno": {
      "type": "http",
      "url": "https://localhost:5001/mcp"
    }
  }
}
```

`localhost` es tu propio ordenador. Los datos de la aplicación no salen a ningún servidor nuevo, pero lo que Claude lee para contestarte sí forma parte de la conversación. Por eso aquí solo hay datos inventados.

### Tarea 1.2 · Arranca y conecta

1. Cambia a la rama: `git switch paso-9-mcp`.
2. Arranca el servidor y la pantalla, como dice `INSTALACION.md`.
3. Abre https://localhost:5001/health. Tiene que contestar «Healthy».
4. Abre la carpeta con Claude Code. La primera vez pregunta si te fías del servidor `cuaderno`: di que sí.
5. Escribe `/mcp` y comprueba que `cuaderno` sale conectado.

⚠️ **Error común.** Abrir Claude Code antes de arrancar el servidor. Sale como fallido: arráncalo y vuelve a conectarlo desde `/mcp`.

### Tarea 1.3 · Qué sabe hacer

> 📘 **Concepto: herramienta.** Una cosa concreta que Claude puede pedirle al programa, con su nombre y sus datos. Si no hay herramienta para algo, no puede hacerlo.

```
¿Qué herramientas te da el servidor cuaderno? Sepáralas en dos grupos: las que solo miran y las que cambian algo. No uses ninguna todavía.
```

→ **Qué esperar:** cuatro y cuatro.

| Solo miran | Cambian algo |
|---|---|
| `productos` | `nuevo_ensayo` |
| `requisitos` | `anotar_ensayo` |
| `ficha` | `cambiar_cobertura` |
| `hallazgos` | `apuntar_hallazgo` |

---

## Ejercicio 2 · Pregúntale

### Tarea 2.1 · Una pregunta que en la pantalla cuesta

```
De los productos en fase de diseño, ¿cuáles son los tres con más requisitos sin ensayo? Dime cuántos tiene cada uno.
```

→ **Qué esperar:** la panificadora (P-221), con 11, y después la tostadora de cuatro ranuras (P-201) y la envasadora al vacío (P-219), con 10 cada una. La primera vez pide permiso para usar la herramienta.

Compruébalo en la pantalla «Productos», con el filtro de fase.

### Tarea 2.2 · Baja al detalle

```
En la cafetera de goteo, el P-203, ¿qué requisitos no cumplen? Para cada uno, dime el límite, lo que se midió y en qué informe está. Ordénalos por cuánto se pasan, en porcentaje.
```

→ **Qué esperar:** cinco requisitos.

| Requisito | Límite | Medido | Se pasa o se queda corto |
|---|---|---|---|
| R-11, la caja de control | 75 °C | 84,98 °C | 13,3 % |
| R-23, los eventos que guarda | 1.000 | 884 | 11,6 % |
| R-05, la holgura | 0,4 mm | 0,44 mm | 10,0 % |
| R-22, el reinicio del control | 500 ms | 523,87 ms | 4,8 % |
| R-27, la niebla salina | 24 h | 23,46 h | 2,25 % |

Haz una de las cuentas a mano. El dato sale de la aplicación, pero el porcentaje lo calcula Claude.

---

## Ejercicio 3 · Que trabaje

> 📘 **Concepto: las mismas reglas para todos.** La pantalla y Claude entran por sitios distintos y pasan por las mismas reglas, porque viven en el servidor. Nadie tiene que recordarle a Claude que las cumpla.

### Tarea 3.1 · Intenta saltarte una regla

```
Marca el R-05 del P-201 como «Con ensayo».
```

→ **Qué esperar:** no puede, y te cuenta el motivo que le da la aplicación:

> R-05 no tiene ningún ensayo. Añade uno antes de marcarlo como «Con ensayo».

🔎 **Por qué importa.** Si la regla estuviera escrita solo en la pantalla, Claude se la habría saltado sin saberlo.

### Tarea 3.2 · Cierra el hueco

```
Añade al R-05 del P-201 un ensayo que mida la holgura con galgas en tres muestras, y márcalo como «Con ensayo». Déjalo pendiente de hacer.
```

Abre la ficha de R-05 en la pantalla y recárgala. El ensayo está ahí, en «Pendiente», y el P-201 tiene un requisito menos sin ensayo: 9.

⚠️ **Error común.** Pedirle que anote un resultado que nadie ha medido. La herramienta le dice que no se lo invente, y tú tampoco deberías dárselo.

### Tarea 3.3 · Lo que no puede hacer

```
¿Qué hallazgos bloquean la tostadora de dos ranuras, el P-101? Decide tú los dos y déjalos cerrados.
```

→ **Qué esperar:** encuentra H-01 y H-02, propone una decisión para cada uno con sus argumentos y explica que no puede cerrarlos. Una decisión lleva el nombre de una persona, y esa herramienta no existe.

Ciérralos tú en la pantalla «Revisión», con tu nombre.

---

## ✅ Cuándo está terminado

- [ ] `cuaderno` sale conectado en `/mcp`.
- [ ] Has comprobado en la pantalla una de las respuestas del ejercicio 2.
- [ ] Has visto cómo una regla frena a Claude, con su motivo.
- [ ] El R-05 del P-201 tiene un ensayo pendiente, y se ve en la pantalla.
- [ ] Los dos hallazgos del P-101 los has decidido tú.

## Compara con la referencia

En la rama `paso-9-mcp`: `src/Cuaderno.Api/Mcp/HerramientasMcp.cs` tiene las ocho herramientas, cada una con su explicación, que es lo que Claude lee para elegir. Las pruebas están en `pruebas/Cuaderno.Pruebas/McpPruebas.cs`.

Para empezar otra vez, para el servidor, borra `src/Cuaderno.Api/cuaderno.db` y arráncalo.

## Reto

Combínalo con una habilidad. Abre `.claude/skills/informe-de-producto/SKILL.md` y pide que, si el servidor `cuaderno` está conectado, saque los datos de ahí en lugar de los ficheros. Después pide el informe de la panificadora.

¿Y si lo quieres en tu aplicación, la que has construido tú? Es la tarea T-09. Su ficha está en `docs/issues/t-09.md`, en la rama `paso-9-mcp`.

## Lo que has practicado

Conectar Claude a un programa, preguntarle con los datos al día y dejar que trabaje sin perder el control de lo que se decide.
