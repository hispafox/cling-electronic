---
name: nueva-funcion
description: Mira qué capas toca una petición y encadena las habilidades que hacen falta, en orden. Úsala cuando alguien pida algo nuevo en la aplicación sin decir por dónde empezar.
---

# Nueva función

1. Busca la petición en `docs/especificacion-app.md`. Si no está, para: primero se especifica.
2. Marca qué capas toca y di cuáles no:

   | Si cambia… | Habilidad |
   |---|---|
   | Una regla o un dato | `dominio` |
   | Lo que se guarda | `base-de-datos` |
   | Lo que se puede pedir al servidor | `rutas-de-api` |
   | El Excel o el Word | `documentos-office` |
   | Lo que se ve | `pantalla-react` |

3. Enseña la lista y espera el visto bueno.
4. Lánzalas en ese orden. Cada una termina con sus pruebas en verde antes de empezar la siguiente.
5. Acaba con `mensaje-de-commit`.
