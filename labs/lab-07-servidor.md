# Laboratorio 7 · El servidor: reglas e importación

**Tiempo:** 40 min. **Necesitas:** Claude Code, .NET 10 y el repositorio del laboratorio 6.

## Qué vas a conseguir

Un servidor que guarda los requisitos, hace cumplir las reglas e importa la matriz.

## Pasos

### 1. Construye la primera tarea

```
Construye la tarea T-01 en una rama nueva. Usa .NET 10 con una API mínima, EF Core y SQLite, como dice la especificación.

Escribe primero las pruebas de las reglas RN-01 a RN-04, con un caso que pasa y otro que no. Después, el código más corto que las cumple. No arranques el servidor: eso lo hago yo. Al acabar, enséñame el resultado de las pruebas tal cual.
```

### 2. Que lo compruebe otro

```
Lanza un agente que no haya visto esta conversación para comprobar la T-01. Solo puede leer y lanzar pruebas. Que haga una tabla con cada regla, la prueba que la demuestra y el resultado, y que busque un caso que las pruebas no miren.
```

### 3. Importa la matriz

```
Construye la tarea T-02. Con datos/matriz.csv tienen que entrar 15 requisitos: 8 con ensayo, 3 parciales y 4 sin ensayo. Si una línea está mal, no entra ninguna y el mensaje dice cuál es y por qué.
```

### 4. Rómpelo

Haz una copia del CSV, cambia «Parcial» por «A medias» en una fila e impórtala.

## Comprueba

- [ ] Todas las pruebas pasan
- [ ] Entran 15 requisitos: 8, 3 y 4
- [ ] Con la fila mala no entra ninguno y el mensaje dice la línea

## Si te atascas

El servidor terminado está en la rama `paso-5-servidor`.

## Si te sobra tiempo

Importa la matriz dos veces seguidas. ¿Qué debería pasar? ¿Lo dice la especificación?
