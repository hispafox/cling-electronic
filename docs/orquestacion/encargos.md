# Encargos

Un agente sabe lo que dice su fichero, lo que dice su encargo y lo que él mismo lea. Nada más: no ha visto la conversación.

## Las cuatro partes

1. **Objetivo**: qué tiene que conseguir, en una frase.
2. **Contexto**: las rutas exactas que tiene que leer, con su sección.
3. **Límites**: qué puede tocar y qué no.
4. **Qué devuelve**: el fichero que deja y lo que cuenta al acabar.

Si falta el objetivo o una ruta, el agente no lo supone: dice qué falta y para.

## Un ejemplo

```
Objetivo: comprobar a qué afecta subir la potencia de 900 a 1.100 W.
Contexto: docs/diseno.md, secciones 7 y 8, y docs/escandallo.md, sección 1.
Límites: solo lectura. La mecánica y la trazabilidad las mira otro revisor.
Devuelve: cinco hallazgos como mucho, cada uno con su sección, la cuenta hecha y una pregunta.
```

## El trabajo se pasa en ficheros

El coordinador no resume lo que ha escrito un agente: da la ruta. Así el siguiente lee el original y no lo que otro entendió.
