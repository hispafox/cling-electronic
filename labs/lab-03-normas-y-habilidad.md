# Laboratorio 3 · Las normas y tu primera habilidad

**Tiempo:** 20 min. **Necesitas:** Claude Code y una carpeta con `docs/` y `datos/`.

## Qué vas a conseguir

Un proyecto con sus normas escritas y una habilidad que revisa un diseño y entrega el informe en Word.

## Pasos

### 1. Escribe las normas

```
Lee los documentos de docs/ y escribe CLAUDE.md con las normas de este proyecto, en una pantalla: dónde está cada cosa, cómo se cita un dato y qué se hace cuando falta uno. Los requisitos tienen un número fijo, R-01, R-02…, y el visto bueno lo da siempre una persona. Enséñamelo antes de guardarlo.
```

Añade una norma de tu departamento antes de darle el visto bueno.

### 2. Comprueba que las lee

```
¿Qué requisitos no tienen ningún ensayo? Dime de dónde lo sacas.
```

### 3. Crea la habilidad y estrénala

```
Crea una habilidad de este proyecto llamada informe-revision. Revisa un documento de diseño y entrega los hallazgos en Word.

Busca tres cosas: contradicciones, que son el mismo dato con dos valores; huecos, como un requisito sin ensayo o un valor sin fijar; y dudas técnicas, escritas como pregunta para el equipo.

Cada hallazgo lleva número, una frase, gravedad (bloquea, corregir u observación), la sección donde está y una sola pregunta. En el Word, primero una tabla resumen y después el detalle, de mayor a menor gravedad.

Cuando la tengas, úsala con docs/diseno.md, comparándolo con docs/escandallo.md.
```

Mientras trabaja, abre el fichero `SKILL.md` que ha creado y léelo.

## Comprueba

- [ ] `CLAUDE.md` cabe en una pantalla y lleva tu norma
- [ ] Salen cuatro requisitos sin ensayo: R-05, R-06, R-11 y R-14
- [ ] Has comprobado en el documento dos hallazgos del informe
- [ ] El Word se abre y empieza por la tabla resumen

## Si te atascas

Mira cómo está hecha en la rama `paso-2-documentos` del repositorio.

## Si te sobra tiempo

Lanza otra vez la habilidad en una conversación nueva. ¿Sale la misma forma? Si no, ajusta el `SKILL.md`.
