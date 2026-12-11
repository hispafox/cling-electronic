---
name: gestion-de-cambios
description: Estudia una petición de cambio sobre un producto: a qué requisitos, ensayos, piezas y documentos afecta, y qué cuesta. Úsala cuando alguien proponga cambiar una pieza, un valor o un material.
---

# Gestión de cambios

**Entra:** la petición, en una frase. **Sale:** `cambios/C-<número>-<nombre>.md` y `entregables/C-<número>.docx`.

1. Da al cambio el número siguiente. Escribe qué se pide, quién lo pide y por qué.
2. Sigue la cadena y anota lo que toca cada eslabón:

   | Eslabón | Dónde mirar |
   |---|---|
   | Requisitos | `docs/requisitos.md` |
   | Cálculos y piezas | `docs/diseno.md`, secciones 8 y 9 |
   | Ensayos que hay que repetir | `datos/matriz.csv` y la sección 10 del diseño |
   | Coste y plazo | `docs/escandallo.md` |
   | Documentos que hay que volver a entregar | `docs/` |

3. Si toca más de una especialidad, lanza `revision-en-equipo` y usa su informe.
4. Resume en una tabla: qué cambia, valor de hoy, valor nuevo y qué hay que hacer.
5. Termina con las tres salidas posibles (aprobar, pedir más datos o rechazar) y lo que supone cada una.

La decisión la escribe una persona, con su nombre y la fecha. Hasta entonces, ningún documento cambia.
