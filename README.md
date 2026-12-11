# cling-electronic: de los requisitos a la aplicación

Repositorio de práctica para trabajar con Claude Code en un proyecto de ingeniería. Es una línea ficticia de pequeño electrodoméstico con seis productos, y el primero, una tostadora de 900 W, trae su diseño completo.

**Para empezar:** [el proyecto en una hoja](RESUMEN.md) y [qué instalar y cómo descargarlo](INSTALACION.md).

## Qué hay aquí

| Carpeta | Contenido |
|---|---|
| `docs/` | El diseño base y el escandallo, en texto para que Claude los lea |
| `material/` | El diseño base y el escandallo en Word, y los datos de ejemplo en Excel, para los laboratorios 1 y 2 |
| `datos/` | La matriz que une cada requisito con su ensayo |
| `datos/ejemplo/` | Seis proyectos inventados, con sus requisitos, ensayos, piezas y hallazgos |
| `.claude/skills/` | Las habilidades de Anthropic para Word, Excel, PowerPoint y PDF. Su origen y su licencia, en `TERCEROS.md` |
| `datos/cartera/` | Cuarenta productos inventados con todo su historial: más de ocho mil filas |
| `labs/` | Doce laboratorios, del primer documento a trabajar con la aplicación desde Claude |
| `scripts/` | El programa que crea los datos de ejemplo |

## Una rama por paso

Cada rama trae hecho lo que se construye en ese paso. Si te quedas atrás, cambia de rama y sigue desde ahí.

| Rama | Qué añade |
|---|---|
| `main` | El punto de partida: los documentos y los datos |
| `paso-1-contexto` | `CLAUDE.md` y la lista de requisitos |
| `paso-2-documentos` | Dos habilidades: la matriz en Excel y el informe en Word |
| `paso-3-equipo` | Tres revisores y la habilidad que los coordina |
| `paso-4-especificacion` | El análisis de la aplicación, su especificación, sus tareas y el equipo que la construye |
| `paso-5-servidor` | El servidor en .NET: datos, reglas e importación |
| `paso-6-pantallas` | La lista y la ficha, en React |
| `paso-7-documentos` | Los hallazgos, el Excel y el Word desde la aplicación |
| `paso-8-cartera` | La aplicación terminada, con cuarenta productos dentro. Es la que hay que abrir para ver a dónde se llega |
| `paso-9-mcp` | Un servidor MCP en la aplicación, para consultarla y trabajar con ella desde Claude |

## Cómo se arranca

Necesitas .NET 10 y Node 22.13 o posterior. La primera vez, confía en el certificado de desarrollo con `dotnet dev-certs https --trust`.

Hacen falta dos terminales. En la primera, el servidor:

```
cd src/Cuaderno.Api
dotnet run
```

En la segunda, la pantalla. `npm install` solo hace falta la primera vez:

```
cd src/cuaderno-web
npm install
npm run dev
```

Abre `http://localhost:5173`. Sale la lista de productos: entra en cualquiera, y verás sus requisitos, sus ensayos y sus hallazgos. El P-101 está sin requisitos a propósito: entra en él, pulsa «Importar matriz» y elige `datos/matriz.csv`. El Excel se descarga desde «Requisitos», y el Word, desde «Revisión».

La primera vez, el servidor crea la base de datos, `cuaderno.db`, con el producto P-101, los hallazgos de su primera revisión y los cuarenta productos de `datos/cartera`. Si quieres solo el P-101, deja vacío `Cartera` en `appsettings.json` antes de arrancar. Para empezar de cero, detén el servidor y borra ese fichero.

## Para trabajar con la API

| Dirección o carpeta | Para qué |
|---|---|
| `https://localhost:5001/scalar` | Ver todas las peticiones de la API y probarlas desde el navegador. Solo en desarrollo |
| `https://localhost:5001/health` | Saber si el servidor llega a la base de datos: contesta «Healthy» |
| `https://localhost:5001/mcp` | La dirección a la que se conecta Claude. No se abre en el navegador |
| `src/Cuaderno.Api/logs/` | El registro de cada día: cada petición, lo que ha tardado y por qué no se ha guardado algo. Se guardan siete días. Qué se apunta se cambia en «Serilog», en `appsettings.json` |

## Hablar con la aplicación desde Claude

Un servidor MCP es lo que permite a Claude usar un programa: le dice qué puede pedirle y con qué datos. Para practicarlo paso a paso está el [laboratorio 12](labs/lab-12-hablar-con-la-aplicacion.md). El de esta aplicación va dentro del servidor, así que cumple las mismas reglas que la pantalla.

1. Arranca el servidor.
2. Abre esta carpeta con Claude Code. La conexión ya está escrita en `.mcp.json`.
3. La primera vez pregunta si te fías del servidor `cuaderno`. Di que sí.
4. Escribe `/mcp` y comprueba que sale conectado. Si arrancaste el servidor después de abrir Claude Code, vuelve a conectarlo desde ahí.

| Pídele | Qué usa |
|---|---|
| «¿Qué productos en fase de diseño tienen más requisitos sin ensayo?» | `productos` |
| «Enséñame lo que no cumple en el P-203 y qué evidencia hay» | `requisitos` y `ficha` |
| «¿Qué hallazgos bloquean el P-101? Propón una decisión para cada uno, con sus argumentos» | `hallazgos` |
| «Marca el R-05 del P-201 como con ensayo» | `cambiar_cobertura`. Si no tiene ningún ensayo, contesta que no se puede y por qué |
| «Añade al R-05 del P-201 un ensayo que mida la holgura con galgas en tres muestras» | `nuevo_ensayo` |
| «Apunta como hallazgo que el diseño no dice de qué color es la luz» | `apuntar_hallazgo` |

Claude puede mirar, añadir ensayos, anotar resultados, cambiar la cobertura y apuntar hallazgos. Decidir un hallazgo no: eso se hace en la pantalla, con el nombre de quien decide. Lo que guarda es de verdad y se ve en la pantalla al recargar.

## Cómo se lanzan las pruebas

No hace falta arrancar nada. Las del servidor, en la carpeta del repositorio:

```
dotnet test
```

Las de la pantalla:

```
cd src/cuaderno-web
npm test
```

El diseño es material de formación. Antes de fabricar nada lo revisa una persona cualificada y lo ensaya un laboratorio.
