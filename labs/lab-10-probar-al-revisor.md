# Laboratorio 10 · Poner a prueba al revisor

**Tiempo:** 25 min. **Necesitas:** Claude Code y la aplicación del laboratorio 9.

## Qué vas a conseguir

Saber si tu revisión encuentra un fallo de verdad.

## Pasos

### 1. Pon un fallo, sin decírselo a Claude

En el servidor, quita la comprobación de la regla RN-03, la que exige decir qué falta en un requisito parcial. Quita también su prueba y guarda el cambio en una rama.

### 2. Pide la revisión

```
Lanza el verificador sobre el último cambio. Que lea primero las reglas de docs/analisis-app.md y después el código, y que diga de cada regla qué prueba la demuestra.
```

### 3. Mejora el encargo

Si no lo ha encontrado, cambia las instrucciones del verificador y repite. Si lo ha encontrado, prueba con un fallo más difícil: ordena los hallazgos al revés.

### 4. Deshaz el fallo

Vuelve a la rama buena y lanza las pruebas.

## Comprueba

- [ ] El verificador dice que RN-03 no tiene prueba
- [ ] Sabes qué frase de su encargo le ha hecho encontrarlo
- [ ] Las pruebas vuelven a pasar

## Si te atascas

Compara tu verificador con el de la rama `paso-4-especificacion`.

## Si te sobra tiempo

Escribe tres fallos en una lista y repite la prueba con cada uno. Ya tienes una manera de medir a tu revisor.
