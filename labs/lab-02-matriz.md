# Laboratorio 2 · La matriz de trazabilidad

**Tiempo:** 15 min. **Necesitas:** Claude, también con cuenta gratuita, y la conversación del laboratorio 1.

## Qué vas a conseguir

Un Excel con una fila por requisito que enseña, en color, cuáles no tienen ningún ensayo.

## Pasos

### 1. Pide la matriz

```
Con esos requisitos, hazme la matriz de trazabilidad en Excel, una fila por requisito: número, qué tiene que cumplir, de dónde sale, sección del diseño, componentes, ensayo previsto, estado, qué falta y evidencia.

En «Ensayo previsto» pon solo los que ya están en la sección 10 del diseño. Si ninguno lo comprueba, deja la celda vacía.

El estado es «Con ensayo», «Parcial» o «Sin ensayo», cada uno con su color. Arriba, el recuento de cada estado con fórmulas.
```

### 2. Comprueba que las fórmulas funcionan

Abre el Excel, cambia un estado a mano y mira si el recuento se mueve.

### 3. Propón lo que falta

```
Para cada requisito sin ensayo, propón uno en una frase: qué se hace, con qué se mide y qué resultado lo da por bueno. Si el valor no está en los documentos, escribe «a definir por el equipo».
```

## Comprueba

- [ ] El recuento cambia al tocar un estado
- [ ] Has comprobado dos filas contra la sección 10 del diseño
- [ ] Los ensayos propuestos están aparte de los que ya existían

## Si te atascas

Abre `datos/matriz.csv` en Excel. Es la misma matriz, sin colores.

## Si te sobra tiempo

Haz el ejercicio con otro producto: adjunta `CLING-datos-ejemplo.xlsx` y pide el estado de los seis proyectos.
