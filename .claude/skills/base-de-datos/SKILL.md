---
name: base-de-datos
description: Cambia lo que se guarda en SQLite con EF Core y crea su migración. Úsala después de cambiar el dominio, cuando haya un dato nuevo que guardar.
---

# Base de datos

**Lee antes:** las clases del dominio y `src/Cuaderno.Api/Datos/BaseDeDatos.cs`.
**Deja:** la configuración y una migración en `src/Cuaderno.Api/Datos/Migraciones/`.

1. Configura la entidad en `OnModelCreating`. Los números únicos llevan índice único por proyecto.
2. Los enumerados se guardan como texto, para que la base de datos se pueda leer.
3. Lo que se calcula no se guarda: márcalo con `Ignore`.
4. Crea la migración con un nombre que diga qué cambia:

   ```
   dotnet ef migrations add <QueCambia> --project src/Cuaderno.Api --output-dir Datos/Migraciones
   ```

5. Abre la migración y léela. Si borra una columna o una tabla, para y pregunta.
