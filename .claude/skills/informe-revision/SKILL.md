---
name: informe-revision
description: Revisa un documento de diseño y entrega los hallazgos en un informe de Word con la forma de la casa. Úsala antes de dar por bueno un diseño o cuando alguien pida revisarlo.
---

# Informe de revisión de diseño

## Pasos

1. Lee entero el documento que te piden revisar, con sus imágenes, y los que cita.
2. Busca tres cosas:
   - **Contradicciones**: el mismo dato con dos valores, entre documentos o entre el texto y el esquema.
   - **Huecos**: un requisito sin ensayo, un componente sin valor, un `[sin verificar]` del que depende otra decisión.
   - **Dudas técnicas**: algo que podría fallar y que tiene que mirar una persona experta.
3. Escribe `revisiones/<documento>.md` con esta forma exacta:

   ```
   # Revisión de <documento>

   Documento: <nombre>
   Fecha: <aaaa-mm-dd>

   ## H-01 · <qué pasa, en una frase>

   Tipo: Contradicción
   Gravedad: Bloquea
   Dónde: <documento y sección>
   Qué se ve: <el dato, con sus dos valores si los hay>
   Pregunta para el equipo: <una sola pregunta>
   ```

   Tipo: `Contradicción`, `Hueco` o `Duda técnica`. Gravedad: `Bloquea`, `Corregir` u `Observación`.
4. Pásalo a Word:

   ```
   python .claude/skills/informe-revision/scripts/crear_informe.py revisiones/<documento>.md entregables/<documento>-revision.docx
   ```

5. Enseña los hallazgos de mayor a menor gravedad y para ahí. Corregir lo decide el equipo.

## Reglas

- Cada hallazgo lleva su sección. Si no sabes decir dónde está, no es un hallazgo.
- En las dudas técnicas, la persona experta decide. Escríbelas como pregunta.
- Un informe sin hallazgos también se entrega, con lo que se ha mirado.
