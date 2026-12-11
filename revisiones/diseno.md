# Revisión del diseño base de la tostadora

Documento: docs/diseno.md, con docs/escandallo.md
Fecha: 2026-12-11

## H-01 · El varistor no tiene un fusible de corriente delante

Tipo: Duda técnica
Gravedad: Bloquea
Dónde: diseño, 7.3, y esquema de la sección 5
Qué se ve: VR1 va entre fase y neutro, detrás de F1, que es un fusible térmico. El aparato no lleva fusible de corriente propio.
Pregunta para el equipo: Si VR1 falla en cortocircuito, ¿basta con el magnetotérmico de la instalación?

## H-02 · Solo S1 puede apagar el elemento central

Tipo: Duda técnica
Gravedad: Bloquea
Dónde: diseño, 6.1 y 7.2, y esquema de la sección 5
Qué se ve: K1 corta los laterales R1 y R3. R2 depende de S1, y si sus contactos se quedan pegados solo queda F1.
Pregunta para el equipo: ¿Hace falta una segunda manera de cortar R2?

## H-03 · El esquema dibuja el elemento central con más resistencia de la calculada

Tipo: Contradicción
Gravedad: Corregir
Dónde: diseño, 8.1, y esquema de la sección 5
Qué se ve: El cálculo dice que los 9,2 Ω de RT están dentro de los 117,6 Ω de R2. El esquema los dibuja en serie, con 117,6 Ω arriba y 9,2 Ω abajo, que suman 126,8 Ω.
Pregunta para el equipo: ¿Se rotula el tramo de arriba con 108,4 Ω?

## H-04 · El nivel 7 con pan grande choca con el tiempo máximo

Tipo: Contradicción
Gravedad: Corregir
Dónde: diseño, 2.2 y 7.2
Qué se ve: El nivel 7 llega a 240 s, el pan grande corrige ese tiempo y ningún ciclo puede pasar de 240 s.
Pregunta para el equipo: ¿Se baja el nivel 7 o se sube el máximo?

## H-05 · El cable del escandallo no es el del diseño

Tipo: Contradicción
Gravedad: Corregir
Dónde: diseño, 8.3 y 9; escandallo, 1
Qué se ve: El diseño pide 3 × 0,75 mm². La pieza con precio es de 3 × 1,5 mm², y el propio escandallo avisa de la diferencia.
Pregunta para el equipo: ¿Se acepta el de 1,5 mm² para el prototipo?

## H-06 · Cuatro requisitos no tienen ensayo

Tipo: Hueco
Gravedad: Corregir
Dónde: diseño, 10; matriz de trazabilidad
Qué se ve: La luz de aviso (R-05), el botón de cancelar (R-06), el corte de los dos polos (R-11) y la bandeja recogemigas (R-14).
Pregunta para el equipo: ¿Quién redacta esos cuatro ensayos?

## H-07 · El pan sigue tostándose mientras suenan los pitidos

Tipo: Duda técnica
Gravedad: Observación
Dónde: diseño, 6.3
Qué se ve: El aviso suena antes de soltar el carro, con S1 cerrado y los elementos calientes.
Pregunta para el equipo: ¿Se descuenta del tiempo de tostado lo que duran los pitidos?

## H-08 · El relé del escandallo no es el del diseño

Tipo: Contradicción
Gravedad: Observación
Dónde: diseño, 8.3 y 9; escandallo, 1
Qué se ve: El diseño pide un contacto de 5 A y la pieza con precio es de 10 A.
Pregunta para el equipo: ¿Se actualiza la lista de componentes a 10 A?
