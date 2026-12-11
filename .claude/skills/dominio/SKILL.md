---
name: dominio
description: Escribe las clases del dominio y sus reglas (RN) con sus pruebas. Úsala cuando cambie una regla, un estado o un dato de Proyecto, Requisito, Ensayo o Hallazgo.
---

# Dominio

**Lee antes:** las reglas y el modelo de `docs/analisis-app.md`.
**Deja:** `src/Cuaderno.Api/<Función>/<Clase>.cs` y sus pruebas en `pruebas/Cuaderno.Pruebas/`.

1. Localiza la regla por su número. Si no existe, para y pide que se escriba en el análisis.
2. Escribe dos pruebas: una que la cumple y otra que no.
3. La regla está en la clase, en un método con nombre de lo que hace la persona: `CambiarCobertura`, `Decidir`.
4. Si no se cumple, lanza `ReglaIncumplida` con el número de la regla y un motivo que entienda quien usa la pantalla.
5. Las propiedades que dependen de una regla no se pueden cambiar desde fuera (`private set`).

Aquí no hay base de datos, ni rutas, ni textos de la pantalla.
