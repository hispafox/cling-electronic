# 0001 · La cobertura la pone una persona y el resultado lo calcula la aplicación

- Estado: Propuesta
- Fecha: 2026-12-11
- Decide: calidad y diseño
- Requisitos o reglas: RN-02, RN-03, RN-04

## Contexto

En el Excel hay una sola columna, «Estado», para dos cosas distintas: si un requisito tiene ensayo y si el ensayo ha salido bien.

## Alternativas

- Una columna con todo. Es lo que hay hoy. Con «Parcial» no se sabe si falta un ensayo o si salió a medias.
- Calcular las dos. No se puede: que un ensayo cubra solo una parte del requisito lo juzga quien conoce el producto.
- Separarlas: la cobertura se elige y el resultado se calcula con los ensayos.

## Decisión

Separarlas.

## Consecuencias

- La pantalla enseña dos columnas donde el Excel tenía una.
- Hay que impedir que alguien marque «Con ensayo» sin ningún ensayo (RN-02).
