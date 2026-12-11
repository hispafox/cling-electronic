---
name: estimar-tareas
description: Estima en Excel las horas de las tareas con un valor optimista, uno probable y uno pesimista. Úsala cuando haya que dar un plazo o comparar alternativas.
---

# Estimar tareas

1. Lee `docs/tareas.md` y la función que cubre cada tarea.
2. Antes de poner ninguna hora, pregunta con qué equipo se cuenta y si hay tareas parecidas ya hechas. Son la mejor referencia.
3. Da tres valores por tarea: optimista, probable y pesimista, con el motivo del pesimista.
4. Crea `entregables/estimacion.xlsx`:
   - **Tareas**: número, tarea, los tres valores, la media con fórmula `(O + 4P + M) / 6` y el motivo.
   - **Resumen**: el total y, por entrega, las horas y las jornadas de ocho horas, con fórmulas.
   - **Supuestos**: todo lo que has dado por hecho.
5. Di cuáles son las dos tareas con más diferencia entre optimista y pesimista: ahí está la duda que hay que resolver primero.

Las horas son una propuesta tuya. El plazo lo compromete una persona.
