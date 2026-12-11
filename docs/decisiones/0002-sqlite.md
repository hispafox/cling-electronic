# 0002 · Los datos se guardan en SQLite

- Estado: Propuesta
- Fecha: 2026-12-11
- Decide: software
- Requisitos o reglas: RN-06

## Contexto

La primera entrega la usa un equipo pequeño y hay que poder enseñarla sin instalar nada.

## Alternativas

- Seguir con ficheros CSV. Dos personas a la vez se pisan los cambios.
- Un servidor de base de datos. Aguanta más gente, y hay que instalarlo y mantenerlo.
- SQLite: un solo fichero, con transacciones.

## Decisión

SQLite, a través de EF Core.

## Consecuencias

- La copia de seguridad es copiar un fichero.
- Si lo usan varios equipos a la vez habrá que cambiar de motor. Con EF Core se tocan la configuración y las migraciones.
