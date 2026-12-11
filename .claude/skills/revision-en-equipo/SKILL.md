---
name: revision-en-equipo
description: Pasa un diseño por tres revisores a la vez (electrónica, mecánica y calidad) y junta sus hallazgos en un informe de Word.
disable-model-invocation: true
---

# Revisión en equipo

Coordinas la revisión. Los hallazgos son de los revisores.

1. Mira qué ha cambiado desde la última revisión y dilo en una frase. Si el cambio no toca lo de un revisor, no lo llames y explica por qué. En la primera revisión van los tres.
2. Lanza a la vez `revisor-electronico`, `revisor-mecanico` y `revisor-calidad`. A cada uno dale las rutas de los documentos y lo que tiene que mirar. Ninguno ve lo que encuentran los demás.
3. Junta las tres listas:
   - si dos dicen lo mismo, queda un hallazgo y se anota quién lo vio;
   - si dos se contradicen, se escriben las dos opiniones y la pregunta para el equipo;
   - comprueba en el documento la sección de cada hallazgo. Si no aparece ahí, quítalo y cuenta que lo has quitado.
4. Escribe la revisión con la forma de la habilidad `informe-revision` y crea el Word.
5. Termina con tres líneas: cuántos hallazgos hay por gravedad, cuál decidirías primero y qué no ha mirado nadie.

El visto bueno es de una persona del equipo. No cambies ningún documento del diseño.
