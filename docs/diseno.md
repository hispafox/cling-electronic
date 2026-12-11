# Documento técnico de diseño base: tostadora eléctrica

## 1. Objeto y alcance

Este documento fija el diseño eléctrico base de una tostadora doméstica de dos ranuras, 230 V y 900 W, de Clase I, con control electrónico por microcontrolador y retención del carro por electroimán. El usuario elige tamaño de pan, tiempo de tostado y tostado por una o dos caras, y el aparato avisa al terminar.

Incluye: arquitectura eléctrica, esquema, descripción de circuitos, protecciones, cálculos de dimensionado, lista de componentes y plan de verificación.

No incluye: diseño mecánico de la carcasa, firmware, selección de proveedores ni expediente técnico de marcado CE.

Carácter del documento: es un diseño de partida para anteproyecto y formación. No sustituye a la verificación por un ingeniero cualificado ni a los ensayos en laboratorio acreditado antes de fabricar o comercializar.

Convención: los datos marcados con [sin verificar] proceden de práctica habitual y deben confirmarse contra el texto vigente de la norma o la hoja de datos del fabricante.

## 2. Datos de partida y especificaciones de diseño

Los valores nominales son supuestos de diseño, no requisitos de cliente; cambiar la potencia o el número de ranuras obliga a rehacer la sección 8.

### 2.1 Datos eléctricos

| Parámetro | Valor de diseño |
|---|---|
| Tensión y frecuencia asignadas | 230 V~, 50 Hz |
| Potencia asignada (doble cara) | 900 W |
| Potencia en modo monocara | 450 W |
| Corriente asignada | 3,91 A |
| Clase de protección | Clase I (carcasa metálica puesta a tierra) |
| Conexión a red | Cable fijo con clavija tipo F (Schuko), 3 conductores |
| Ranuras | 2, para una rebanada cada una |
| Elementos calefactores | 3 (dos laterales y uno central), hilo resistivo sobre mica |
| Alimentación del control | 12 V y 5 V c.c., sin aislamiento de red |

### 2.2 Funciones de usuario

| Función | Mando | Efecto en el circuito |
|---|---|---|
| Tamaño del pan | Selector S3 de 2 posiciones: normal / grande | Entrada al microcontrolador; corrige el tiempo de tostado |
| Tiempo de tostado | Potenciómetro RV1, 7 niveles | Entrada analógica; fija la duración del ciclo entre 60 s y 240 s |
| Monocara o doblecara | Selector S4 de 2 posiciones | Gobierna el relé K1, que desconecta los elementos laterales |
| Aviso de fin de ciclo | Zumbador BZ1 y LED H1 | Tres pitidos justo antes de soltar el carro |
| Cancelar | Pulsador S2 | Suelta el carro de inmediato |

En modo monocara solo calienta el elemento central, que tuesta la cara interior de cada rebanada.

Los 60 s a 240 s y la corrección por tamaño son valores de partida; se ajustan con ensayos de tostado.

## 3. Marco normativo aplicable (UE)

La seguridad eléctrica de una tostadora se diseña contra dos normas que se aplican juntas: la parte general EN IEC 60335-1 y la parte particular EN IEC 60335-2-9.

| Referencia | Ámbito | Estado |
|---|---|---|
| EN IEC 60335-2-9:2023 + A11:2023 | Requisitos particulares para parrillas, tostadores y aparatos de cocción portátiles | Vigente; deriva de IEC 60335-2-9:2019. La edición de 2003 se retira el 12 de enero de 2026 |
| EN IEC 60335-1:2023 + A11:2023 | Requisitos generales de seguridad de aparatos electrodomésticos | Vigente; deriva de IEC 60335-1:2020 |
| Directiva 2014/35/UE (Baja Tensión) | Seguridad eléctrica, marcado CE | En vigor |
| Directiva 2014/30/UE (CEM) | Emisión e inmunidad; el control lleva microcontrolador y relé | En vigor |
| EN 55014-1, EN 55014-2, EN IEC 61000-3-2, EN 61000-3-3 | Normas de CEM para electrodomésticos | Ediciones [sin verificar] |
| Directiva 2011/65/UE (RoHS) y 2012/19/UE (RAEE) | Sustancias restringidas y residuos | En vigor |
| Reglamento (CE) 1935/2004 | Materiales en contacto con alimentos | Aplicabilidad a rejillas y bandeja [sin verificar] |

La edición 2019 de la parte 2-9 revisó los ensayos de funcionamiento anormal de las tostadoras (apartados 19.11.2 y 19.102); condicionan el diseño de la sección 7.

Pendiente de confirmar: que las ediciones de 2023 estén ya citadas en el Diario Oficial de la UE como normas armonizadas para la Directiva de Baja Tensión. Los valores límite de este documento deben contrastarse con el texto adquirido de ambas normas.

## 4. Arquitectura eléctrica

La tostadora se organiza en una cadena de potencia a 230 V y una cadena de control a baja tensión que se alimenta de la primera.

![Diagrama de bloques](img/bloques.png)

El control toma su energía de los propios calefactores y actúa sobre ellos por dos vías: el electroimán L1, que mantiene cerrado S1, y el relé K1, que conecta o desconecta los elementos laterales.

## 5. Esquema eléctrico

La fase pasa por S1 y F1 y alimenta dos ramas en paralelo: el elemento central R2, siempre activo, y los laterales R1 y R3 a través del contacto de K1.

![Esquema eléctrico de principio](img/esquema.png)

El control se alimenta de la toma entre R2 y RT y retorna al neutro, por lo que queda a potencial de red. El esquema es de principio: el detalle de la placa de control (RF1, D1, C1, U1, U2, U3 y etapas de salida) se desarrolla en una fase posterior.

## 6. Descripción de circuitos

El aparato tiene tres circuitos: potencia, alimentación del control y control. Los tres quedan sin tensión cuando el carro sube, porque el interruptor S1 corta fase y neutro.

### 6.1 Circuito de potencia

- Entrada: clavija X1 → interruptor bipolar S1 → fusible térmico F1 en la fase.
- Rama A (siempre activa): elemento central R2, de 450 W. Tuesta las dos caras interiores.
- Rama B (conmutada): elementos laterales R1 y R3 en serie, 225 W cada uno, a través del contacto del relé K1.
- Doblecara: K1 cerrado, ramas A y B en paralelo, 900 W.
- Monocara: K1 abierto, solo rama A, 450 W.

Las dos ramas van en paralelo para que abrir la rama B no altere la corriente ni la potencia del elemento central.

### 6.2 Alimentación del control

- Una toma intermedia del elemento central (tramo RT, 9,2 Ω) entrega unos 18 V~ mientras el aparato calienta.
- La resistencia fusible RF1, el diodo D1 y el condensador C1 rectifican y filtran; U1 regula a 12 V (electroimán y relé) y U2 a 5 V (microcontrolador).
- La toma se sitúa en R2 porque es el único elemento con corriente en los dos modos.
- Esta alimentación no está aislada de la red: todo el control está a potencial de red y se trata como parte activa (ver 7.1).

### 6.3 Circuito de control

- El usuario baja el carro: S1 cierra, los elementos calientan y el control arranca.
- El microcontrolador U3 lee RV1 (tiempo), S3 (tamaño) y S4 (caras), activa el electroimán L1 mediante Q1 y, si procede, el relé K1 mediante Q2.
- L1 retiene el carro durante el tiempo calculado.
- Al acabar el tiempo, U3 emite tres pitidos con BZ1 y enciende H1.
- U3 corta Q1: L1 suelta el carro, el muelle lo sube y S1 abre.

El aviso se emite antes de soltar el carro porque después no queda alimentación. El pulsador S2 salta directamente al paso 5.

Comportamiento ante fallo: cualquier pérdida de alimentación o bloqueo del microcontrolador desactiva L1 y suelta el carro. El diseño nunca necesita energía para apagar.

## 7. Protecciones

El riesgo dominante de una tostadora es doble: resistencias desnudas al alcance de un cubierto metálico y pan que se atasca y arde. Las protecciones se ordenan por riesgo.

### 7.1 Contra choque eléctrico

- Puesta a tierra (Clase I): carcasa y chasis metálicos unidos al conductor de protección con borne dedicado y arandela dentada. El conductor de tierra es más largo que fase y neutro, para ser el último en soltarse ante un tirón.
- Corte bipolar con S1: la clavija tipo F no es polarizada, así que un corte unipolar podría dejar las resistencias a potencial de fase con el carro arriba. S1 corta fase y neutro.
- Control no aislado: RV1, S2, S3 y S4 están a potencial de red. Ejes, teclas y botones de plástico deben dar aislamiento reforzado respecto a las partes accesibles.
- Distancias de aislamiento y líneas de fuga: según el capítulo 29 de EN IEC 60335-1; valores a tomar de la norma.

### 7.2 Contra sobrecalentamiento e incendio

- Fusible térmico F1: no rearmable, en serie con la fase y fijado al chasis junto a la cámara de tostado. Es la última barrera si todo lo demás falla.
- Pan atascado: S1 debe abrir cuando el electroimán suelta, aunque el carro no pueda subir. Se consigue accionando S1 desde el pestillo del electroimán y no desde el carro.
- Tiempo máximo por firmware: el microcontrolador limita cualquier ciclo a 240 s, con independencia de los selectores.
- Perro guardián (watchdog): un bloqueo del microcontrolador provoca reinicio y suelta del carro.
- Cableado interno: conductores con aislamiento de silicona o fibra de vidrio y terminales adecuados a la temperatura de la cámara.
- Materiales: soportes de mica o cerámica; plásticos cercanos con resistencia al calor y al fuego según el capítulo 30 de EN IEC 60335-1.

### 7.3 Contra sobreintensidad y sobretensión

- Cortocircuito en potencia: lo despeja la protección de la instalación (magnetotérmico del circuito de enchufes). El aparato no lleva fusible de corriente propio en el circuito de potencia.
- Resistencia fusible RF1: limita y abre ante un cortocircuito en la alimentación del control.
- Varistor VR1 entre fase y neutro, aguas abajo de F1: absorbe transitorios de red.
- Diodos D2 y D3: protegen Q1 y Q2 de la sobretensión al desconectar las bobinas de L1 y K1.

### 7.4 Mecánicas y de uso

- Dispositivo antitracción y pasacables en la entrada del cable.
- Bandeja recogemigas extraíble; las migas acumuladas son combustible.
- Temperatura de las superficies de agarre y mandos limitada según el capítulo 11.
- Marcado e instrucciones según el capítulo 7, incluidas las advertencias propias de las tostadoras.

## 8. Cálculos de dimensionado

Todos los cálculos parten de 230 V y 900 W, con las resistencias en caliente y carga puramente resistiva (P = U²/R, I = U/R).

### 8.1 Elementos calefactores

| Magnitud | Cálculo | Resultado |
|---|---|---|
| Corriente asignada | 900 W / 230 V | 3,91 A |
| Resistencia equivalente total | 230² / 900 | 58,8 Ω |
| R2, elemento central (450 W) | 230² / 450 | 117,6 Ω |
| Corriente de cada rama | 230 V / 117,6 Ω | 1,96 A |
| R1 y R3, laterales en serie (225 W cada uno) | 117,6 Ω / 2 | 58,8 Ω cada uno |
| Tramo RT de la toma (18 V~) | 18 V / 1,96 A | 9,2 Ω, disipa 35 W |

El reparto 225 / 450 / 225 W responde a que el elemento central tuesta dos caras y cada lateral solo una. El tramo RT forma parte de los 117,6 Ω de R2, no se suma.

### 8.2 Comportamiento con la tensión de red

| Tensión de red | Potencia | Corriente |
|---|---|---|
| 207 V (−10 %) | 729 W | 3,52 A |
| 230 V | 900 W | 3,91 A |
| 253 V (+10 %) | 1089 W | 4,30 A |

La corriente de 4,30 A es la referencia para dimensionar S1, F1 y el cable.

### 8.3 Dimensionado de componentes

| Componente | Solicitación | Elección |
|---|---|---|
| Cable de red | 4,30 A máx. | 3 × 0,75 mm²; sección mínima según la tabla de EN IEC 60335-1 [sin verificar] |
| Interruptor S1 | 4,30 A, 2 polos | 10 A, 250 V~, bipolar |
| Fusible térmico F1 | 4,30 A | 10 A, 250 V~; temperatura de actuación a fijar tras el ensayo de calentamiento |
| Contacto del relé K1 | 1,96 A resistivos (2,15 A a 253 V) | 5 A, 250 V~, bobina de 12 V |
| Control (L1, K1, U3, BZ1, H1) | Estimado 0,15 A a 12 V [sin verificar] | La toma RT debe mantener los 12 V a 207 V; a validar en prototipo |

### 8.4 Energía por ciclo

- Ciclo máximo, doblecara: 900 W × 240 s = 216 kJ = 0,060 kWh.
- Ciclo máximo, monocara: 450 W × 240 s = 108 kJ = 0,030 kWh.

La variación de resistencia del hilo entre frío y caliente depende de la aleación; se toma de la hoja de datos del fabricante.

## 9. Lista de componentes

Las referencias coinciden con las del esquema de la sección 5.

| Ref. | Componente | Valor de diseño | Circuito |
|---|---|---|---|
| X1 | Cable de red con clavija tipo F | 3 × 0,75 mm² | Potencia |
| S1 | Interruptor bipolar accionado por el pestillo | 10 A, 250 V~ | Potencia |
| F1 | Fusible térmico no rearmable | 10 A, 250 V~ | Potencia |
| VR1 | Varistor | Para red de 230 V~ | Potencia |
| R2 | Elemento central con toma RT | 117,6 Ω, 450 W | Potencia |
| R1, R3 | Elementos laterales | 58,8 Ω, 225 W cada uno | Potencia |
| K1 | Relé, 1 contacto normalmente abierto | Contacto 5 A, 250 V~; bobina 12 V | Potencia / control |
| RF1 | Resistencia fusible | A definir con el consumo del control | Alimentación |
| D1, C1 | Rectificador y condensador de filtro | A definir en prototipo | Alimentación |
| U1, U2 | Reguladores | 12 V y 5 V | Alimentación |
| U3 | Microcontrolador con ADC y watchdog | 5 V | Control |
| L1, Q1, D2 | Electroimán de retención, transistor y diodo | 12 V | Control |
| Q2, D3 | Transistor y diodo de la bobina de K1 | 12 V | Control |
| RV1 | Potenciómetro de tiempo, eje aislante | 7 niveles | Control |
| S2 | Pulsador de cancelar | — | Control |
| S3 | Selector de tamaño de pan | 2 posiciones | Control |
| S4 | Selector monocara / doblecara | 2 posiciones | Control |
| BZ1, H1 | Zumbador piezoeléctrico y LED | 5 V | Control |

## 10. Verificación y ensayos

El diseño se da por válido cuando un prototipo supera los ensayos de tipo de EN IEC 60335-1 y EN IEC 60335-2-9 en laboratorio. Los límites numéricos se toman de la norma; no se reproducen aquí.

| Ensayo | Qué comprueba | Capítulo |
|---|---|---|
| Acceso a partes activas | Que el dedo de ensayo no alcanza partes activas | 8 |
| Potencia y corriente | Desviación de los 900 W y 450 W respecto a lo marcado | 10 |
| Calentamiento | Temperaturas de mandos, superficies, cable y entorno | 11 |
| Corriente de fuga y rigidez dieléctrica | Aislamiento en caliente y en frío | 13 y 16 |
| Funcionamiento anormal | Pan atascado, fallo del temporizador, fallos de la electrónica | 19 |
| Conexión a red y cable | Antitracción, sección, fijación | 25 |
| Puesta a tierra | Continuidad y resistencia del circuito de protección | 27 |
| Distancias y líneas de fuga | Separaciones en la placa de control y bornes | 29 |
| Resistencia al calor y al fuego | Materiales aislantes y plásticos | 30 |

La numeración de capítulos se cita de memoria y debe confirmarse contra la edición vigente [sin verificar], salvo los capítulos 10, 13 y 16, que figuran en el índice publicado de la parte 2-9.

Ensayos funcionales propios:

- [ ] Los tres pitidos suenan completos antes de soltar el carro, a 207 V y a 253 V.
- [ ] En monocara, los elementos laterales no reciben corriente.
- [ ] Con el carro bloqueado abajo, S1 abre al terminar el ciclo.
- [ ] Con el microcontrolador bloqueado, el carro se suelta.
- [ ] Uniformidad de tostado en los 7 niveles, con pan normal y grande.

## 11. Supuestos y puntos abiertos

Supuestos adoptados:

- Mercado UE, red de 230 V y 50 Hz.
- Dos ranuras y 900 W.
- «Tamaño del pan» se ha resuelto como un selector que corrige el tiempo, no como zonas de calentamiento conmutables.
- «Monocara» tuesta la cara interior de la rebanada.
- El aviso de fin de ciclo es acústico y luminoso, y se emite antes de soltar el carro.

Puntos abiertos:

- Temperatura de actuación de F1, tras el ensayo de calentamiento.
- Consumo real del control y valores de RF1, D1 y C1.
- Tiempos por nivel y factor de corrección por tamaño de pan.
- Confirmación de los datos marcados [sin verificar].
- Estado de armonización de las ediciones de 2023 en el Diario Oficial de la UE.

## Fuentes

- EN IEC 60335-2-9:2023, ficha de la norma
- BS EN IEC 60335-2-9:2023+A11:2023, vista previa
- BS EN IEC 60335-1:2023+A11:2023, vista previa
- IEC 60335-2-9:2019, resumen de cambios

De estas fuentes solo se han leído las fichas y vistas previas públicas, no el texto completo de las normas.
