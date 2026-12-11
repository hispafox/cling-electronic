# Laboratorio 4 · Un equipo de revisores

**Tiempo:** 20 min. **Necesitas:** Claude Code y el proyecto del laboratorio 3.

## Qué vas a conseguir

Tres agentes que revisan a la vez el mismo cambio, cada uno desde su especialidad.

## Pasos

### 1. Crea el equipo

```
Crea tres agentes de este proyecto que solo puedan leer: revisor-electronico, revisor-mecanico y revisor-calidad. Cada uno con cuatro cosas concretas que mirar en este diseño, sin pisarse, y cinco hallazgos como mucho. Enséñame los tres encargos antes de guardarlos.
```

Lee los tres encargos. Si dos miran lo mismo, pide que lo repartan.

### 2. Dales trabajo

```
El equipo propone subir la potencia de 900 a 1.100 W. Lanza a la vez a los tres revisores para ver a qué afecta, sin que ninguno sepa lo que dicen los otros.

Después junta las respuestas: une lo repetido, enséñame en qué no están de acuerdo y comprueba en el documento la sección de cada hallazgo. No cambies ningún documento.
```

### 3. Comprueba una cuenta a mano

La corriente es la potencia entre la tensión: 1.100 W entre 230 V. ¿Coincide con lo que dice el revisor electrónico?

### 4. Añade el revisor que falta

```
Añade un revisor de [tu especialidad] con la misma forma que los otros tres, y pásale el mismo cambio de potencia.
```

## Comprueba

- [ ] Ningún revisor puede modificar ficheros: míralo en la línea `tools`
- [ ] La corriente sale 4,78 A
- [ ] Sabes decir qué ha visto cada uno que los otros no

## Si te atascas

Los tres agentes están en la rama `paso-3-equipo`.

## Si te sobra tiempo

Propón otro cambio, por ejemplo un cable de 1,5 mm² en lugar del de 0,75 mm². ¿Hacen falta los tres revisores?
