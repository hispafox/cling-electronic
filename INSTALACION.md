# Qué instalar y cómo descargar el proyecto

Para los laboratorios 1, 2 y 5 basta con el navegador. Para el resto hacen falta los programas de esta hoja. Si tu ordenador lo gestiona el departamento de informática, pásales la tabla: es todo lo que hay que pedir.

## 1. Qué hace falta, y para cuándo

| Programa | Para qué | Lo necesitas | Dónde está |
|---|---|---|---|
| Una cuenta de Claude | Los laboratorios 1, 2 y 5. Vale la gratuita | El viernes | https://claude.ai |
| Un plan de pago de Claude | Claude Code. La cuenta gratuita no lo incluye | El viernes, laboratorio 3 | https://claude.ai |
| Word y Excel | Abrir lo que crea Claude | El viernes | |
| Visual Studio Code | Ver los ficheros y usar Claude Code | El viernes, laboratorio 3 | https://code.visualstudio.com |
| Git | Guardar cada versión y descargar el proyecto | El viernes, laboratorio 3 | https://git-scm.com |
| Python | Crear los informes en Word y Excel | El viernes, laboratorio 3 | https://www.python.org |
| Una cuenta de GitHub | Guardar tu proyecto y sus tareas. Vale la gratuita | El lunes, laboratorio 6 | https://github.com |
| GitHub CLI | Publicar las tareas desde Claude Code | El lunes, laboratorio 6 | https://cli.github.com |
| SDK de .NET 10 | El servidor de la aplicación | El lunes, laboratorio 7 | https://dotnet.microsoft.com/download/dotnet/10.0 |
| Node.js, versión LTS | La pantalla de la aplicación | El lunes, laboratorio 8 | https://nodejs.org |

Hace falta Windows 10 (versión 1809 o posterior) o Windows 11, y al menos 4 GB de memoria.

Quien no pueda instalar algo puede seguir la demostración con la hoja del laboratorio delante.

## 2. Instálalo

Lo más rápido es con `winget`, que ya viene con Windows. Abre PowerShell y lanza los que te falten, uno a uno:

```powershell
winget install --id Git.Git -e
winget install --id Microsoft.VisualStudioCode -e
winget install --id Python.Python.3.14 -e
winget install --id GitHub.cli -e
winget install --id Microsoft.DotNet.SDK.10 -e
winget install --id OpenJS.NodeJS.LTS -e
```

**Cierra PowerShell y ábrelo otra vez.** Si no, no encuentra los programas nuevos. Después quedan tres cosas:

```powershell
python -m pip install openpyxl python-docx
dotnet dev-certs https --trust
gh auth login
```

La primera instala lo que usa Python para crear Excel y Word. La segunda hace que el navegador se fíe de la aplicación cuando la arrancas en tu ordenador: di que sí al aviso de Windows. La tercera conecta con tu cuenta de GitHub.

**Claude Code en Visual Studio Code:**

1. Abre Visual Studio Code y pulsa el icono de extensiones, a la izquierda.
2. Busca «Claude Code», de Anthropic, e instálala.
3. Ábrela desde su icono y entra con tu cuenta de Claude.

La extensión ya trae todo lo que necesita. También puedes usar Claude Code desde la aplicación de escritorio de Claude.

## 3. Comprueba que está

| Escribe | Tiene que contestar |
|---|---|
| `git --version` | Un número de versión |
| `python --version` | Python 3 |
| `gh auth status` | Tu usuario de GitHub |
| `dotnet --version` | 10.0.303 o posterior, dentro de la 10 |
| `node --version` | v22.13 o posterior de la 22, v24 o v26 |

## 4. Descarga el proyecto

Clonar es copiar a tu ordenador un proyecto de GitHub con toda su historia. Este es público, así que no hace falta cuenta.

**Con PowerShell.** Ve a la carpeta donde guardas tus proyectos. Mejor una que no esté en OneDrive, porque la aplicación crea miles de ficheros pequeños.

```powershell
git clone https://github.com/hispafox/cling-electronic.git
cd cling-electronic
code .
```

La última línea abre la carpeta en Visual Studio Code.

**Con Visual Studio Code.** Pulsa Ctrl + Mayús + P, escribe «Git: Clone», pega `https://github.com/hispafox/cling-electronic.git` y elige la carpeta.

**Sin Git.** En https://github.com/hispafox/cling-electronic pulsa «Code» y «Download ZIP». Trae solo la rama que estés viendo.

## 5. Cambia de paso

El proyecto tiene una rama por paso: cada una trae hecho lo de ese momento. Al clonar estás en `main`, el punto de partida. Para ir a otra:

```powershell
git switch paso-3-equipo
```

| Rama | Trae hecho |
|---|---|
| `main` | El material de partida y los laboratorios |
| `paso-1-contexto` | El laboratorio 1 |
| `paso-2-documentos` | Los laboratorios 2 y 3 |
| `paso-3-equipo` | El laboratorio 4 |
| `paso-4-especificacion` | Los laboratorios 5, 6 y 11 |
| `paso-5-servidor` | El laboratorio 7 |
| `paso-6-pantallas` | El laboratorio 8 |
| `paso-7-documentos` | El laboratorio 9 |
| `paso-8-cartera` | La aplicación terminada, con cuarenta productos |
| `paso-9-mcp` | El laboratorio 12: la aplicación, lista para usarla desde Claude |

Para traer los últimos cambios de la rama en la que estás:

```powershell
git pull
```

**Dos carpetas distintas.** La que clonas es la referencia, para comparar o para seguir si te quedas atrás. Los laboratorios se hacen en otra carpeta, la tuya, que empieza en blanco en el laboratorio 3.

## 6. Arranca la aplicación

Cambia a la rama con la aplicación terminada:

```powershell
git switch paso-8-cartera
```

Hacen falta dos ventanas de PowerShell, las dos en la carpeta del proyecto. En la primera, el servidor:

```powershell
cd src/Cuaderno.Api
dotnet run
```

En la segunda, la pantalla. `npm install` solo hace falta la primera vez:

```powershell
cd src/cuaderno-web
npm install
npm run dev
```

Abre http://localhost:5173. Tiene que salir la lista de productos. Para parar, pulsa Ctrl + C en cada ventana.

## Si algo no va

| Qué pasa | Qué hacer |
|---|---|
| «winget» no se reconoce | Instala cada programa desde la dirección de la primera tabla |
| Un programa recién instalado no se reconoce | Cierra PowerShell, ábrelo y prueba otra vez |
| `python` abre la tienda de Microsoft | Escribe `py` en lugar de `python` |
| PowerShell dice que la ejecución de scripts está deshabilitada | Escribe `npm.cmd` en lugar de `npm` |
| `dotnet` dice que no encuentra la versión 10.0.303 | Instala el SDK de .NET 10 más reciente. Si ya tenías otro .NET, conviven |
| El navegador avisa de que la conexión no es segura | Lanza `dotnet dev-certs https --trust`, cierra el navegador y ábrelo |
| La pantalla dice que el servidor no contesta | La primera ventana no está en marcha, o ha dado un error. Míralo ahí |
| El puerto 5001 o el 5173 ya está en uso | La aplicación sigue abierta en otra ventana. Ciérrala |
| `git switch` no te deja cambiar porque has tocado ficheros | `git stash` guarda tus cambios aparte. Para recuperarlos, `git stash pop` |
