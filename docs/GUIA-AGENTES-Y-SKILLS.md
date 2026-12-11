# Guía de agentes y habilidades

Qué hace cada uno, qué necesita, qué deja y un ejemplo para copiar. Los ejemplos usan los datos de este repositorio, así que se pueden probar tal cual.

## Cómo se lee

- Una **habilidad** se lanza con `/nombre`, o la usa Claude cuando la petición encaja con su descripción. Las marcadas con ✋ solo se lanzan a mano.
- Un **agente** se pide por su nombre: «Usa el `compras` para…». También lo puede lanzar otro agente.
- **Tiene que salir** es lo que comprobar. Si no coincide, mira primero el encargo.

```mermaid
flowchart LR
    Q{¿Sobre qué<br/>es la petición?}
    Q -->|el electrodoméstico| P[Trabajo de ingeniería]
    Q -->|el programa| A[Construir la aplicación]
    P --> P1[jefe-de-proyecto]
    A --> A1{¿Señal dura o<br/>algo por decidir?}
    A1 -- No --> A2[encargado]
    A1 -- Sí --> A3[coordinador]
```

## Índice rápido

| Quiero… | Uso |
|---|---|
| Sacar los requisitos de unos documentos | `/requisitos-desde-documentos` |
| Ver qué requisitos no tienen ensayo | `/matriz-trazabilidad` |
| Escribir un ensayo que falta | `/protocolo-de-ensayo` |
| Revisar un documento | `/informe-revision` |
| Saber a qué afecta un cambio | `gestor-de-cambios` o `/revision-en-equipo` ✋ |
| Preparar la reunión de calidad | `/no-conformidades` |
| Saber si un producto se pasa de coste | `/escandallo` |
| Saber qué vence esta semana | `/seguimiento-de-entregas` |
| Justificar una dimensión | `/memoria-de-calculo` |
| Contar a dirección cómo va un producto | `/informe-de-producto` |
| Hacer un Word, un Excel, un PowerPoint o un PDF cualquiera | `/docx`, `/xlsx`, `/pptx`, `/pdf` |
| Añadir algo a la aplicación | `/nueva-funcion` |
| Construir una tarea que ya existe | `/construir-tarea` ✋ |
| Saber cuánto costará | `/estimar-tareas` |

---

# Parte 1 · El trabajo de ingeniería

## Habilidades

### `/requisitos-desde-documentos`

Saca la lista de requisitos de los documentos de un producto.

**Entra:** documentos. **Sale:** `docs/requisitos.md` y `entregables/<producto>-requisitos.docx`.

```
/requisitos-desde-documentos Lee docs/diseno.md y docs/escandallo.md. Respeta los números que ya hay en docs/requisitos.md y dime qué requisitos faltan.
```

**Tiene que salir:** cada requisito con su sección, y el choque entre el nivel 7 (240 s), el pan grande y el máximo de 240 s.

### `/matriz-trazabilidad`

Une cada requisito con el ensayo que lo demuestra.

**Entra:** `docs/requisitos.md` y la sección 10 del diseño. **Sale:** `datos/matriz.csv` y `entregables/matriz-trazabilidad.xlsx`.

```
/matriz-trazabilidad Hemos añadido el ensayo «La luz se enciende al terminar, a 207 V y a 253 V». Actualiza la matriz y dime cómo queda el recuento.
```

**Tiene que salir:** R-05 pasa a «Con ensayo», y el recuento, de 8, 3 y 4 a 9, 3 y 3. Enseña el cambio antes de guardar.

### `/protocolo-de-ensayo`

Escribe las instrucciones de un ensayo para que dos personas lo hagan igual.

**Entra:** un requisito. **Sale:** `entregables/ensayos/<requisito>-protocolo.docx`.

```
/protocolo-de-ensayo R-06, «El botón de cancelar suelta el carro de inmediato». Para tres muestras.
```

**Tiene que salir:** una pregunta antes de seguir, porque nadie ha dicho cuánto es «de inmediato». En el Word, «a definir por el equipo» y las precauciones al principio.

### `/informe-revision`

Revisa un documento y entrega los hallazgos en Word.

**Entra:** un documento y los que cita. **Sale:** `revisiones/<documento>.md` y `entregables/<documento>-revision.docx`.

```
/informe-revision Revisa docs/escandallo.md y compáralo con las secciones 8.3 y 9 de docs/diseno.md.
```

**Tiene que salir:** el cable (0,75 mm² contra 1,5 mm²) y el relé (5 A contra 10 A), cada uno con sus dos secciones.

### `/revision-en-equipo` ✋

Pasa un cambio por los revisores a la vez y junta lo que dicen.

**Entra:** un cambio o un documento. **Sale:** un solo informe, con quién vio cada cosa.

```
/revision-en-equipo El equipo propone subir la potencia de 900 a 1.100 W. ¿A qué afecta? No cambies ningún documento.
```

**Tiene que salir:** 4,78 A a 230 V y 5,26 A a 253 V, el elemento central en 96,2 Ω, más calor en la carcasa y R-07 por cambiar.

### `/gestion-de-cambios`

Sigue un cambio por toda la cadena y lo deja listo para decidir.

**Entra:** una petición, en una frase. **Sale:** `cambios/C-NNN-<nombre>.md` y su Word.

```
/gestion-de-cambios Compras propone cambiar el cable de red de 3 × 0,75 mm² por uno de 3 × 1,5 mm².
```

**Tiene que salir:** las tablas 8.3 y 9, el pasacables de la sección 7.4, el ensayo de conexión a red y tres salidas posibles. La decisión, vacía.

### `/no-conformidades`

Agrupa los fallos por causa y dice por dónde empezar.

**Entra:** el registro. **Sale:** `entregables/no-conformidades.xlsx`.

```
/no-conformidades Prepárame la reunión de calidad con los seis productos. Quiero el gráfico y las tres causas que atacarías.
```

**Tiene que salir:** 54 no conformidades y 16.522,83 €. La primera causa, «Pieza recibida fuera de tolerancia», con 3.800,95 €.

### `/escandallo`

Compara el coste con el objetivo y avisa de las piezas que pueden parar el montaje.

**Entra:** piezas y proveedores. **Sale:** `entregables/<producto>-escandallo.xlsx`.

```
/escandallo P-104. ¿Cuánto se pasa del objetivo y por qué tres piezas empezarías a negociar?
```

**Tiene que salir:** 57,75 € contra 52 €. Las que más pesan: la placa de control, el soporte de chapa plegada y la carcasa inferior.

### `/seguimiento-de-entregas`

Dice qué va tarde y qué vence pronto, y deja escrito un aviso por responsable.

**Entra:** el calendario. **Sale:** `entregables/avisos/`.

```
/seguimiento-de-entregas Hoy es 11/12/2026. Prepara los avisos, sin enviarlos.
```

**Tiene que salir:** tres retrasadas (una de P-102 y dos de P-104) y cinco que vencen antes del 25/12.

### `/memoria-de-calculo`

Escribe un cálculo con sus datos, su fórmula y su comprobación.

**Entra:** qué hay que calcular. **Sale:** `entregables/calculos/<nombre>.docx`.

```
/memoria-de-calculo Viga en voladizo de 200 mm, sección de 20 × 5 mm, con 100 N en la punta. Módulo elástico de 210.000 MPa. Tensión máxima y flecha.
```

**Tiene que salir:** 240 MPa y 6,1 mm, con la fórmula sustituida a la vista, y el límite del material «a definir por el equipo».

### `/informe-de-producto`

Cuenta en dos páginas cómo va un producto.

**Entra:** el código. **Sale:** `entregables/<código>-informe.docx`.

```
/informe-de-producto P-104, para la reunión de dirección.
```

**Tiene que salir:** la conclusión primero, 12 ensayos que no cumplen, 6 requisitos sin ensayo y el coste por encima del objetivo.

### `/control-documental`

Pone código, versión, fecha y cambio a los documentos.

**Entra:** los documentos que han cambiado. **Sale:** el bloque de control, al día.

```
/control-documental He cambiado la sección del cable en docs/diseno.md.
```

**Tiene que salir:** la versión sube en uno solo en ese documento. La aprobación queda para una persona.

## Agentes

### `jefe-de-proyecto`

Decide qué proceso toca, lo encarga y para en cada decisión. **No puede escribir.**

```
Usa el jefe-de-proyecto: el laboratorio dice que la cafetera tiene doce ensayos que no cumplen y comercial quiere lanzar la segunda serie. ¿Qué hacemos y en qué orden?
```

**Tiene que salir:** un orden, por ejemplo leer los ensayos, separar los de seguridad y preparar el informe. Y una parada: lanzar la serie lo decide una persona.

### `gestor-de-cambios`

Estudia un cambio con `gestion-de-cambios` y llama a los revisores que hagan falta.

```
Usa el gestor-de-cambios: queremos quitar el zumbador y avisar solo con la luz.
```

**Tiene que salir:** R-04 desaparece como requisito y lo había pedido el cliente, R-05 sigue sin ensayo, y sobra BZ1 de la lista de componentes.

### `ingeniero-de-ensayos`

Escribe protocolos y lee resultados. No cambia un límite para que algo cumpla.

```
Usa el ingeniero-de-ensayos para leer los ensayos de P-104 en datos/ejemplo/ensayos.csv. ¿Cuáles no cumplen, por cuánto, y cuál repetirías primero?
```

**Tiene que salir:** doce filas con su desviación, y un motivo para el orden.

### `compras`

Mira coste, plazos y proveedores. No contacta con nadie.

```
Usa el compras: ¿qué piezas críticas están a cero en el almacén y tardan treinta días o más?
```

**Tiene que salir:** siete piezas, cuatro de ellas de P-104.

### `revisor-electronico`

Esquema, cálculos, protecciones y componentes. **Solo lee.**

```
Usa el revisor-electronico para repetir los cálculos de la sección 8 de docs/diseno.md. Enséñame cada cuenta.
```

**Tiene que salir:** 3,91 A, 58,8 Ω y 117,6 Ω, y el aviso de que el esquema dibuja 117,6 Ω más otros 9,2 Ω.

### `revisor-mecanico`

Piezas que se mueven, materiales y calor. **Solo lee.**

```
Usa el revisor-mecanico: ¿qué pasa si el pan se atasca y el carro no sube?
```

**Tiene que salir:** que S1 abre desde el pestillo del electroimán y no desde el carro, en la sección 7.2, y que hay un ensayo que lo comprueba.

### `revisor-calidad`

Requisitos, ensayos, evidencias y contradicciones entre documentos. **Solo lee.**

```
Usa el revisor-calidad para decirme si podríamos pasar una auditoría con la matriz de hoy.
```

**Tiene que salir:** cuatro requisitos sin ensayo (R-05, R-06, R-11 y R-14), tres parciales y ninguna evidencia.

---

# Parte 2 · Construir la aplicación

## Habilidades

### `/nueva-funcion`

Mira qué capas toca una petición y encadena las habilidades en orden.

```
/nueva-funcion Que cada requisito tenga un responsable y se pueda filtrar por él.
```

**Tiene que salir:** que no está en la especificación y hay que escribirla antes. Después, dominio, base de datos, rutas y pantalla.

### `/issues-desde-prd` ✋

Convierte la especificación y las tareas en issues.

**Entra:** `docs/especificacion-app.md` y `docs/tareas.md`. **Sale:** `docs/issues/` y los issues en GitHub.

```
/issues-desde-prd Solo las tareas de la primera entrega, de T-01 a T-04.
```

**Tiene que salir:** cuatro borradores y el repositorio de destino. No publica hasta que lo apruebas.

### `/estimar-tareas`

Horas con tres valores, en Excel.

```
/estimar-tareas La primera entrega, con una persona que conoce .NET y no conoce React.
```

**Tiene que salir:** más distancia entre optimista y pesimista en las tareas de pantalla, y una hoja de supuestos.

### `/construir-tarea` ✋

Lleva una tarea por desarrollador, verificador y documentador.

```
/construir-tarea T-05
```

**Tiene que salir:** tres líneas con lo que va a hacer, y espera. Al final, ficheros, pruebas y lo que queda abierto.

### `dominio`

Las clases y sus reglas, con dos pruebas por regla.

```
Usa la habilidad dominio: un hallazgo decidido no se puede volver a decidir sin escribir el motivo.
```

**Tiene que salir:** que esa regla no tiene número en el análisis y hay que añadirla antes, como RN-08.

### `base-de-datos`

Lo que se guarda, con su migración.

```
Usa la habilidad base-de-datos para guardar el responsable de cada requisito, que ya está en el dominio.
```

**Tiene que salir:** una migración con un nombre claro, y que los requisitos que ya hay se quedan sin responsable.

### `rutas-de-api`

Rutas con su prueba del caso bueno, del 404 y del 400.

```
Usa la habilidad rutas-de-api para pedir solo los hallazgos sin decidir.
```

**Tiene que salir:** un filtro en la ruta de hallazgos que ya existe, y no una ruta nueva.

### `documentos-office`

El Excel y el Word que descarga la aplicación.

```
Usa la habilidad documentos-office para añadir al Word de la revisión una columna con el requisito afectado.
```

**Tiene que salir:** la columna y una prueba que vuelve a abrir el Word y encuentra R-08 junto a H-04.

### `pantalla-react`

Una pantalla a partir de su diseño.

```
Usa la habilidad pantalla-react para que la lista recuerde el filtro al volver de una ficha.
```

**Tiene que salir:** el cambio y una prueba que entra en una ficha, vuelve y comprueba el filtro.

### `/plan-pruebas`

Las pruebas que hace una persona, en Excel.

```
/plan-pruebas La ficha de un requisito, T-04.
```

**Tiene que salir:** una fila por paso, con lo que se tiene que ver después de cada uno, y un caso que intenta marcar «Con ensayo» sin ensayos.

### `/mensaje-de-commit`

Propone el mensaje a partir de los cambios.

```
/mensaje-de-commit
```

**Tiene que salir:** una línea con lo que ahora se puede hacer, y dos commits si hay dos cosas sin relación.

## Agentes

### `encargado`

El del día a día: lo hace él y delega solo con un motivo.

```
Usa el encargado: en la lista, que «Sin asignar» salga en cursiva.
```

**Tiene que salir:** el cambio hecho, sin llamar a nadie más.

### `coordinador`

Reparte la ruta completa y para en cada puerta. **No puede escribir.**

```
Usa el coordinador: queremos que la matriz tenga la columna «Responsable».
```

**Tiene que salir:** que hay una señal dura, porque cambia los datos y un documento que se entrega. Empieza por el primer paso sin contestar.

### `analista`

Convierte una petición en requisitos y preguntas. Escribe en `docs/peticiones/`.

```
Usa el analista con esta petición de calidad: «Necesitamos un botón rojo para marcar los requisitos urgentes».
```

**Tiene que salir:** la necesidad, que es priorizar, y el botón rojo como propuesta. Y una pregunta: ¿quién decide qué es urgente?

### `arquitecto`

Diseña y registra decisiones en estado Propuesta.

```
Usa el arquitecto: ¿cómo guardaríamos las versiones anteriores de un requisito? Dame alternativas de verdad.
```

**Tiene que salir:** al menos dos opciones con lo que se gana y lo que se pierde, y un fichero en `docs/decisiones/`.

### `especificador`

Escribe los casos: qué hay antes, qué se hace y qué se ve.

```
Usa el especificador para la columna «Responsable», con las decisiones ya aceptadas.
```

**Tiene que salir:** una tabla de casos, con uno sin responsable y otro con el filtro vacío. Si una decisión sigue en Propuesta, para.

### `planificador`

Parte la especificación en tareas que caben en un issue.

```
Usa el planificador para partir la columna «Responsable» en tareas. ¿Cuáles pueden ir a la vez?
```

**Tiene que salir:** tareas con los casos que cubre cada una, y cuáles no comparten ficheros.

### `desarrollador`

Construye una tarea con sus pruebas, y solo esa.

```
Usa el desarrollador para la T-05. Lee docs/issues/t-05.md y no toques la pantalla de revisión.
```

**Tiene que salir:** los ficheros cambiados, el resultado de las pruebas tal cual y lo que no ha podido comprobar.

### `verificador`

Comprueba lo que ha hecho otro. **No puede escribir.**

```
Usa el verificador para la T-05, con docs/especificacion-app.md delante.
```

**Tiene que salir:** una fila por condición y `Aprobado` o `Devuelto`. Una condición sin prueba cuenta como fallo.

### `documentador`

Pone al día el manual con lo que se ve en la pantalla.

```
Usa el documentador: la T-05 ya está aprobada.
```

**Tiene que salir:** en `docs/manual.md`, cómo descargar la matriz, con el nombre exacto del botón.

---

# Las cuatro habilidades de Anthropic

Crean y leen los ficheros de oficina. Las nuestras se apoyan en ellas: `/informe-revision` decide qué se cuenta, y `docx` sabe hacer el Word. Su origen y su licencia están en `TERCEROS.md`. La primera vez pueden pedir permiso para instalar alguna librería.

### `/docx`

Crea, lee y cambia documentos de Word.

**Entra:** un texto o un Word. **Sale:** un `.docx`.

```
/docx Pasa docs/escandallo.md a entregables/escandallo.docx, con las tablas como tablas de Word y el número de página al pie.
```

**Tiene que salir:** las cuatro secciones del escandallo, con sus tablas, y títulos que Word reconozca en el panel de navegación.

### `/xlsx`

Crea, lee y cambia libros de Excel.

**Entra:** un CSV, un Excel o unos datos. **Sale:** un `.xlsx`.

```
/xlsx Crea entregables/cartera.xlsx con los productos de datos/cartera/productos.csv y una hoja «Resumen» que cuente cuántos hay en cada fase, con fórmulas.
```

**Tiene que salir:** 40 productos: 14 en «Producción», 11 en «Prototipo», 9 en «Diseño», 5 en «Validación», 1 en «Idea». Si cambias una fase, el resumen se mueve.

### `/pptx`

Crea, lee y cambia presentaciones de PowerPoint.

**Entra:** un texto o una presentación. **Sale:** un `.pptx`.

```
/pptx Crea entregables/revision-diseno.pptx con cinco diapositivas para la reunión de diseño, a partir de revisiones/diseno.md. Empieza por lo que bloquea.
```

**Tiene que salir:** H-01 y H-02 delante, cada uno con su pregunta para el equipo, y ningún dato que no esté en la revisión.

### `/pdf`

Crea documentos PDF, los une, los separa y saca su texto y sus tablas.

**Entra:** un texto o uno o varios PDF. **Sale:** un `.pdf`, o el texto que llevaba dentro.

```
/pdf Crea entregables/sin-ensayo.pdf, una página A4 con los requisitos de datos/matriz.csv que están sin ensayo y qué le falta a cada uno.
```

**Tiene que salir:** cuatro filas: R-05, R-06, R-11 y R-14.

---

# Parte 3 · Combinarlos

## Del laboratorio a la segunda serie

```
Usa el jefe-de-proyecto para P-104: lee los ensayos que no cumplen, mira si alguno es de seguridad, revisa el coste y prepárame el informe para decidir si lanzamos la segunda serie.
```

`ingeniero-de-ensayos` → `compras` → `/informe-de-producto` → decide una persona.

## De un cambio a la matriz

```
Usa el gestor-de-cambios para subir la potencia a 1.100 W. Cuando yo apruebe el cambio, actualiza los requisitos, la matriz y el control documental.
```

`gestor-de-cambios` → revisores → decide una persona → `/matriz-trazabilidad` → `/control-documental`.

## De una petición a la aplicación

```
Usa el coordinador con esta petición: que cada requisito tenga un responsable.
```

`analista` → `arquitecto` → `especificador` → `planificador` → `/issues-desde-prd` → `/construir-tarea`.

---

# Cuando no sale lo que esperabas

| Lo que pasa | Qué mirar |
|---|---|
| No usa la habilidad | Lánzala con `/nombre`. Si con `/` funciona, hay que mejorar su `description` |
| Responde de memoria | Dile el fichero y la sección: «docs/diseno.md, 8.3» |
| Rellena un dato que no está | Recuérdale la norma: «a definir por el equipo». Si se repite, escríbela en `CLAUDE.md` |
| Las cifras no coinciden con esta guía | Pídele que haga la cuenta con un programa. Los CSV van con `;` y coma decimal |
| El Word o el Excel no se crea | Hacen falta Python con `openpyxl` y `python-docx`, o las habilidades `docx` y `xlsx` |
| Dos agentes repiten trabajo | Di en sus ficheros qué es de cada uno |

## Crear uno nuevo

```
Crea una habilidad llamada [nombre] para [tarea]. Antes, mira cómo está hecha informe-revision y sigue su forma: qué entra, qué sale, pasos numerados y reglas. En la descripción, di cuándo hay que usarla. Enséñamela antes de guardarla.
```

Añádela después a esta guía y a `skills-orquestacion.md`, con su ejemplo.
