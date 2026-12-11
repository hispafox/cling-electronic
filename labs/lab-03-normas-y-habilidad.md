# 🧪 Laboratorio 3 · Las normas y tu primera habilidad

Hasta ahora has explicado lo mismo en cada conversación. Aquí lo escribes una vez: las normas del proyecto en un fichero, y la manera de revisar un diseño en una habilidad que entrega el informe en Word.

> ⏱️ 35 min · **Cuenta:** Claude Code, plan de pago. Si no la tienes, sigue la demostración con esta hoja · **Carpeta:** en blanco

## Conceptos que aparecen

| 📘 Concepto | Dónde |
|---|---|
| Claude Code | Punto de partida |
| Git y commit | Punto de partida |
| `CLAUDE.md` | Ejercicio 1 |
| Habilidad (*skill*) | Ejercicio 2 |

## Punto de partida

> 📘 **Concepto: Claude Code.** Claude trabajando dentro de una carpeta tuya: lee los ficheros, crea otros y comprueba lo que ha hecho. Antes de cambiar algo, te pide permiso.

1. Crea una carpeta nueva y vacía.
2. Copia dentro el material de partida:

   | Fichero | Qué es |
   |---|---|
   | `docs/diseno.md` | El diseño base, pasado a texto. Las mismas 11 secciones |
   | `docs/escandallo.md` | El escandallo, pasado a texto |
   | `docs/img/esquema.png` | El esquema eléctrico de la sección 5 |
   | `docs/img/bloques.png` | El diagrama de bloques de la sección 4 |
   | `datos/matriz.csv` | 15 requisitos con su ensayo y su estado |
   | `.claude/skills/` | Cuatro habilidades de Anthropic, `docx`, `pdf`, `pptx` y `xlsx`, para crear esos ficheros |

3. Ábrela con Claude Code.

> 📘 **Concepto: git y commit.** Git guarda la historia de una carpeta. Un *commit* es una foto con su mensaje: si algo sale mal, vuelves a la foto anterior.

```mermaid
gitGraph
    commit id: "Material de partida"
    commit id: "Normas"
    commit id: "Habilidad"
    commit id: "Informe"
```

4. Haz la primera foto. Puedes pedírselo:

```
Inicia git en esta carpeta y haz el primer commit con el mensaje «Material de partida».
```

**Al acabar tendrás:**

| Sale | Qué es |
|---|---|
| `CLAUDE.md` | Las normas del proyecto |
| `.claude/skills/informe-revision/SKILL.md` | La habilidad |
| `revisiones/diseno.md` | Los hallazgos, en texto |
| `entregables/diseno-revision.docx` | El informe en Word |

---

## Ejercicio 1 · Las normas del proyecto

> 📘 **Concepto: `CLAUDE.md`.** Un fichero de texto en la raíz de la carpeta. Claude Code lo lee al empezar cada sesión. Lo que escribas ahí no lo repites nunca más.

### Tarea 1.1 · Escríbelo con su ayuda

```
Lee los documentos de docs/ y los datos de datos/. Escribe CLAUDE.md con las normas de este proyecto, en una pantalla:
- dónde está cada cosa
- cómo se cita un dato
- qué se hace cuando falta uno

Los requisitos tienen un número fijo, R-01, R-02…, y el visto bueno lo da siempre una persona. Enséñamelo antes de guardarlo.
```

→ **Qué esperar:** algo con esta forma. Si ocupa más de una pantalla, pide que lo recorte: lo que no se lee no sirve.

```
# Línea de electrodomésticos

## Dónde está cada cosa
- docs/diseno.md: el diseño eléctrico base. Los ensayos, en la sección 10.
- docs/escandallo.md: piezas, proveedores y precios.
- datos/matriz.csv: un requisito por línea, separado por punto y coma.

## Cómo se trabaja
- Cada dato lleva su sección: «diseño, 7.2».
- Si falta un dato, escribe «a definir por el equipo».
- Lo marcado [sin verificar] sigue marcado hasta que lo confirme una persona.
- Los documentos no se corrigen sin preguntar.
```

### Tarea 1.2 · Pon una norma tuya

Piensa en algo que en tu departamento se da por sabido y que nadie de fuera sabría. Pídele que lo añada.

### Tarea 1.3 · Comprueba que las sigue

Abre una sesión nueva y pregunta:

```
¿Qué requisitos no tienen ningún ensayo?
```

→ **Qué esperar:** R-05, R-06, R-11 y R-14, citando `datos/matriz.csv` sin que se lo hayas pedido. Esa cita viene de tus normas.

⚠️ **Error común.** Probar en la misma sesión en la que lo has escrito. Ahí ya lo sabía. La prueba buena es una sesión nueva.

---

## Ejercicio 2 · Tu primera habilidad

> 📘 **Concepto: habilidad.** Las instrucciones de una tarea, guardadas en un fichero `SKILL.md`. Claude lee siempre su descripción, y el resto solo cuando la tarea encaja.

```mermaid
flowchart TD
    P[Pides algo] --> Q{¿Encaja con la<br/>descripción de alguna?}
    Q -- Sí --> L[Lee el SKILL.md entero]
    L --> T[Hace la tarea con esos pasos]
    Q -- No --> N[Contesta como siempre]
    H[La lanzas tú<br/>/informe-revision] --> L
```

### Tarea 2.1 · Créala

```
Crea una habilidad de este proyecto llamada informe-revision. Revisa un documento de diseño y entrega los hallazgos en Word.

Busca tres cosas:
- contradicciones: el mismo dato con dos valores
- huecos: un requisito sin ensayo o un valor sin fijar
- dudas técnicas: algo que podría fallar, escrito como pregunta para el equipo

Cada hallazgo lleva: número (H-01, H-02…), una frase, tipo, gravedad (Bloquea, Corregir u Observación), dónde está, qué se ve y una sola pregunta para el equipo.

Deja dos ficheros:
- revisiones/<documento>.md, con los hallazgos en texto
- entregables/<documento>-revision.docx, con una tabla resumen primero y el detalle después, de mayor a menor gravedad, y al final un hueco para «Revisado por», «Fecha» y «Decisión»

No la uses todavía. Enséñame el SKILL.md.
```

→ **Qué esperar:** un fichero nuevo en `.claude/skills/informe-revision/SKILL.md`.

### Tarea 2.2 · Léela antes de usarla

Abre el `SKILL.md` y busca tres cosas:

| Parte | Pregúntate |
|---|---|
| `description` | ¿Dice cuándo hay que usarla, o solo lo que hace? |
| Los pasos | ¿Los seguiría igual una persona nueva? |
| Las reglas | ¿Dice qué hace si no encuentra nada? |

🔎 **Por qué importa la descripción.** Es lo único que Claude lee antes de decidir si la usa. Con «Revisa documentos» no sabrá cuándo. Con «Úsala antes de dar por bueno un diseño», sí.

### Tarea 2.3 · Estrénala

```
/informe-revision Revisa docs/diseno.md y compáralo con docs/escandallo.md.
```

→ **Qué esperar:** entre cinco y diez hallazgos. Estos cuatro tienen que estar, porque se ven en los documentos:

| Hallazgo | Un sitio dice | El otro dice |
|---|---|---|
| El cable | Diseño, 8.3: 3 × 0,75 mm² | Escandallo, 1: 3 × 1,5 mm² |
| El contacto del relé K1 | Diseño, 8.3: 5 A | Escandallo, 1: 10 A |
| La resistencia del elemento central | Diseño, 8.1: los 9,2 Ω de RT van dentro de los 117,6 Ω | Esquema, 5: 117,6 Ω y debajo otros 9,2 Ω |
| El tiempo máximo | Diseño, 2.2: el nivel 7 son 240 s, y el pan grande lo corrige | Diseño, 7.2: ningún ciclo pasa de 240 s |

Y cada uno, con esta forma:

```
## H-01 · El cable del escandallo no es el del diseño

Tipo: Contradicción
Gravedad: Corregir
Dónde: diseño, 8.3 y 9; escandallo, 1
Qué se ve: El diseño pide 3 × 0,75 mm². La pieza con precio es de 3 × 1,5 mm².
Pregunta para el equipo: ¿Se acepta el de 1,5 mm² para el prototipo?
```

💡 **Pista.** Si falta alguno, no lo corrijas en la conversación. Corrige la habilidad: «Añade un paso para comparar cada componente del diseño con su fila del escandallo». Así queda arreglado para siempre.

### Tarea 2.4 · ¿Sale igual dos veces?

Abre una sesión nueva, lanza otra vez la habilidad y compara los dos Word. Los hallazgos pueden variar. La forma tiene que ser la misma.

### Tarea 2.5 · Guárdalo

```
Haz dos commits. El primero, con CLAUDE.md y la habilidad: «Normas del proyecto y habilidad de revisión». El segundo, con revisiones/ y entregables/: «Primera revisión del diseño base».
```

→ **Qué esperar:** tres fotos en la historia, contando la del principio. Compruébalo con `git log --oneline`.

---

## ✅ Cuándo está terminado

- [ ] `CLAUDE.md` cabe en una pantalla y lleva una norma tuya.
- [ ] En una sesión nueva, Claude cita de dónde saca los datos.
- [ ] La `description` dice cuándo se usa la habilidad.
- [ ] El informe trae el cable, el relé, la resistencia y el tiempo máximo.
- [ ] Existen `revisiones/diseno.md` y `entregables/diseno-revision.docx`.
- [ ] Has comprobado dos hallazgos en el documento original.
- [ ] Hay al menos tres commits.

## Compara con la referencia

Rama `paso-2-documentos`: `CLAUDE.md`, `.claude/skills/informe-revision/` y `entregables/diseno-revision.docx`, con ocho hallazgos. Fíjate en que esa habilidad lleva un pequeño programa que monta el Word: así la forma sale idéntica siempre.

## Reto

Crea la habilidad `matriz-trazabilidad`, que haga el Excel del laboratorio 2. ¿Qué frase le pondrás para que no rellene los huecos?

## Lo que has practicado

Escribir una norma y un procedimiento para no repetirlos. **En el laboratorio 4**, el que revisa deja de ser uno: son tres, y ninguno sabe lo que opinan los demás.
