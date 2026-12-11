---
name: rutas-de-api
description: Añade o cambia rutas de la API mínima, con sus pruebas. Úsala cuando la pantalla necesite pedir o enviar algo nuevo.
---

# Rutas de la API

**Lee antes:** la tabla de la API en `docs/analisis-app.md` y las rutas que ya hay en esa función.
**Deja:** `src/Cuaderno.Api/<Función>/<Función>Rutas.cs` y pruebas que llaman a la API de verdad.

1. La ruta tiene que estar en la tabla. Si no está, propón la fila y espera.
2. Las entradas y salidas son `record`. Nunca salen las clases del dominio.
3. La ruta busca, llama al dominio, guarda y contesta. Si hay un `if` con una regla, su sitio es el dominio.
4. Lo que no existe es un 404. Una regla incumplida es un 400 con su motivo, y lo pone `ExplicarRegla`.
5. Prueba el caso bueno, el 404 y el 400.
