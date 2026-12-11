---
name: control-documental
description: Pone y actualiza el bloque de control (código, versión, fecha y cambios) en los documentos de docs/. Úsala al crear o modificar un documento del proyecto, o antes de entregarlo.
---

# Control documental

Cada documento de `docs/` que se entregue lleva este bloque debajo del título:

```markdown
> **Control documental**
> Código: `CLE-<nombre del fichero>`
> Versión: `N`
> Fecha: `aaaa-mm-dd`
> Cambio: <qué ha cambiado, en una frase>
```

1. Si el documento no tiene bloque, empieza en la versión 1.
2. Si cambia el contenido, sube la versión en uno y pon la fecha de hoy y el cambio.
3. Si solo arreglas el propio bloque, la versión se queda como está.
4. No toques la versión de los documentos que no han cambiado.
5. Antes de acabar, comprueba que hay un solo bloque y que la versión es la anterior más uno.

La aprobación es una firma de una persona y no se escribe aquí. Quedan fuera `docs/issues/`, `docs/pantallas/` y los ficheros de agentes y habilidades.
