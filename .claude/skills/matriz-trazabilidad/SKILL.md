---
name: matriz-trazabilidad
description: Actualiza la matriz que une cada requisito con su ensayo y la entrega en Excel. Úsala cuando cambien los requisitos o los ensayos, o cuando alguien pida la matriz de trazabilidad.
---

# Matriz de trazabilidad

La matriz responde a una pregunta: ¿con qué ensayo se comprueba cada requisito?

## Pasos

1. Lee `docs/requisitos.md` y la sección 10 de `docs/diseno.md`.
2. Revisa `datos/matriz.csv` fila a fila. Cada requisito lleva:
   - la sección del diseño que lo resuelve y los componentes que intervienen;
   - el ensayo de la sección 10 que lo comprueba. Si no hay ninguno, la celda queda vacía;
   - el estado: `Con ensayo`, `Parcial` o `Sin ensayo`.
3. En `Parcial` y `Sin ensayo`, escribe en «Qué falta» una frase que otra persona pueda comprobar.
4. Enseña los cambios antes de guardar el CSV y espera el visto bueno.
5. Crea el Excel:

   ```
   python .claude/skills/matriz-trazabilidad/scripts/crear_matriz.py datos/matriz.csv entregables/matriz-trazabilidad.xlsx
   ```

6. Cuenta en tres frases cuántos requisitos hay, cuántos no tienen ensayo y cuál atenderías primero.

## Reglas

- Solo valen los ensayos que ya están en el documento. Si se te ocurre otro, proponlo aparte.
- Un requisito no cambia de número.
- La columna «Evidencia» la rellena quien hace el ensayo.
