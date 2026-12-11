# Laboratorio 8 · La pantalla y la ficha

**Tiempo:** 40 min. **Necesitas:** Claude Code, .NET 10, Node y el servidor del laboratorio 7.

## Qué vas a conseguir

La aplicación funcionando: la lista con sus filtros y la ficha de cada requisito.

## Pasos

### 1. Construye la lista

```
Construye la tarea T-03 en React con TypeScript y Vite. El aspecto es el de docs/pantallas/1-requisitos.html: mismas columnas, colores y medidas. Los datos salen de la API.

Tienen que funcionar el recuento, que también filtra, y el filtro por origen. Si no hay requisitos, la pantalla dice cómo importar la matriz. Añade pruebas de los filtros. No arranques nada.
```

Arranca tú el servidor y la pantalla, cada uno en su terminal. Importa la matriz desde la pantalla.

### 2. Construye la ficha

```
Construye la tarea T-04 siguiendo docs/pantallas/2-ficha.html: ver el requisito, añadir un ensayo, anotar su resultado y cambiar la cobertura. Si el servidor no deja guardar, la pantalla enseña su motivo. No repitas las reglas en React.
```

### 3. Cierra un hueco

Abre R-05 y márcalo «Con ensayo». Lee lo que te contesta. Añade un ensayo y vuelve a probar.

## Comprueba

- [ ] El recuento dice 15, 8, 3 y 4
- [ ] «Sin ensayo» enseña R-05, R-06, R-11 y R-14
- [ ] R-05 no se deja marcar hasta que tiene un ensayo
- [ ] Al cerrarlo, el recuento pasa a 9 con ensayo y 3 sin ensayo

## Si te atascas

La pantalla terminada está en la rama `paso-6-pantallas`.

## Si te sobra tiempo

Pide un cambio pequeño en la pantalla, hablando. ¿Necesita todo el equipo de agentes o basta con uno?
