---
name: issues-desde-prd
description: Saca los issues de docs/especificacion-app.md y docs/tareas.md y los publica en GitHub después de enseñarlos. Úsala cuando la especificación esté aprobada.
disable-model-invocation: true
---

# De la especificación a los issues

1. Lee `docs/especificacion-app.md`, que hace de PRD, `docs/analisis-app.md` y `docs/tareas.md`.
2. Escribe un borrador por tarea en `docs/issues/`, con esta forma:

   ```
   # T-01 · <qué se consigue>

   Como <quién>,
   quiero <qué>,
   para <para qué>.

   ## Criterios de aceptación

   - [ ] <algo que se puede comprobar, con sus números>

   ## Qué queda fuera

   ## De dónde sale
   ```

3. Comprueba que cada función tiene al menos una tarea y que cada criterio se puede contestar con sí o no.
4. Mira con `git remote -v` a qué repositorio van y busca si ya hay un issue con el mismo número de tarea.
5. Enseña la lista, con el repositorio de destino. **No publiques nada hasta que una persona lo apruebe.**
6. Publica con `gh issue create`, en orden, y enlaza las dependencias con el número de issue que les toque.
7. Devuelve la tabla de tareas con su enlace.

En los criterios se habla de la pantalla o del documento, nunca del nombre de una clase.
