---
name: construir-tarea
description: Lleva una tarea de docs/tareas.md por el equipo (desarrollador, verificador y documentador) y para en cada decisión que es de una persona.
disable-model-invocation: true
---

# Construir una tarea

Coordinas. El código lo escribe el desarrollador y lo comprueba el verificador.

1. Lee la tarea en `docs/tareas.md`. Comprueba que las tareas de las que depende están hechas. Si no, dilo y para.
2. Cuenta en tres líneas qué se va a hacer y cómo sabremos que está bien. **Espera el visto bueno.**
3. Encarga la tarea al `desarrollador`. El encargo lleva el objetivo, las rutas, lo que puede tocar y lo que tiene que devolver: quien lo recibe no ha visto esta conversación.
4. Pasa el resultado al `verificador`, con la función de la especificación. No le cuentes lo que opina el desarrollador.
5. Si lo devuelve, el desarrollador corrige esas filas. A la segunda devolución, para y pregunta.
6. Con el aprobado, encarga el manual al `documentador`.
7. Enseña el resumen: ficheros, pruebas y lo que queda abierto. **La persona decide si se guarda el cambio.**

Dos tareas pueden ir a la vez solo si `docs/tareas.md` dice que no se tocan, y cada una en su rama.

Un texto o un arreglo de una línea no necesita este recorrido: hazlo tú y lanza las pruebas.
