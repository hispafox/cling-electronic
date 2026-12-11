---
name: plan-pruebas
description: Crea en Excel el plan de pruebas que hace una persona, paso a paso, desde los criterios de aceptación. Úsala antes de entregar una función o cuando alguien tenga que probar la aplicación a mano.
---

# Plan de pruebas manuales

1. Lee los criterios de `docs/issues/` y las reglas de `docs/analisis-app.md`.
2. Por cada criterio, prepara un caso que tiene que salir bien y otro que tiene que fallar.
3. Parte cada caso en pasos. Un paso es una acción y lo que se tiene que ver justo después.
4. Crea `entregables/plan-pruebas.xlsx` con dos hojas:
   - **Pruebas**: caso, criterio, paso, acción, qué se tiene que ver, estado, observaciones, quién y fecha. Una fila por paso.
   - **Resumen**: con fórmulas, cuántos pasos hay pendientes, bien y mal, y por función.
5. El estado se elige de una lista: Pendiente, Bien, Mal o Bloqueado.

Todo sale de la especificación. Si se te ocurre probar algo que no está escrito, proponlo aparte.
