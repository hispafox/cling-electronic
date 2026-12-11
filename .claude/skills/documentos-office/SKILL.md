---
name: documentos-office
description: Crea el Excel y el Word que descarga la aplicación, con ClosedXML y Open XML SDK, y sus pruebas. Úsala cuando cambie lo que se entrega.
---

# El Excel y el Word de la aplicación

**Lee antes:** F-05 y F-06 en `docs/especificacion-app.md`, y la forma de `entregables/`.
**Deja:** `src/Cuaderno.Api/Documentos/` y pruebas que vuelven a abrir el fichero.

1. El documento sale de los mismos datos que la pantalla, y lleva la fecha en que se crea (RN-07).
2. En el Excel, los recuentos son fórmulas.
3. En el Word, los títulos usan estilos de título, para que funcione el índice.
4. La prueba abre el documento creado y compara con los datos: filas, orden y textos.

Para un documento suelto, que no sale de la aplicación, usa `informe-revision` o `matriz-trazabilidad`.
