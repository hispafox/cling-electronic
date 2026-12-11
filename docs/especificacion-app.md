# Cuaderno de proyecto: especificación

Una aplicación para llevar el diseño de un producto: sus requisitos, los ensayos que los comprueban y los hallazgos de cada revisión. Sustituye a la matriz en CSV y sigue entregando el Excel y el Word que ya usa el equipo.

## Quién la usa

- **Diseño** mantiene los requisitos y contesta a los hallazgos.
- **Calidad** asigna ensayos, anota evidencias y saca los documentos.

## Qué hace

| N.º | Función | Se da por buena cuando |
|---|---|---|
| F-01 | Importar la matriz en CSV | Con `datos/matriz.csv` entran 15 requisitos: 8 con ensayo, 3 parciales y 4 sin ensayo |
| F-02 | Ver los requisitos y filtrarlos por estado y por origen | «Sin ensayo» enseña R-05, R-06, R-11 y R-14 |
| F-03 | Cambiar el ensayo, el estado y la evidencia de un requisito | No deja guardar «Con ensayo» si la casilla del ensayo está vacía |
| F-04 | Apuntar hallazgos y decidirlos | Un hallazgo decidido guarda la decisión, quién la tomó y cuándo |
| F-05 | Descargar la matriz en Excel | El recuento de la hoja coincide con el de la pantalla |
| F-06 | Descargar la revisión en Word | Los hallazgos salen de mayor a menor gravedad |

## Datos

- **Proyecto**: nombre y descripción.
- **Requisito**: número, texto, origen, sección, componentes, ensayo, estado, qué falta, evidencia. El número es único dentro del proyecto.
- **Hallazgo**: número, frase, tipo, gravedad, dónde, qué se ve, pregunta; y, al decidirlo, decisión, persona y fecha.

## Con qué se hace

- Servidor: .NET 10, API mínima, EF Core con SQLite. `https://localhost:5001`.
- Pantalla: React con TypeScript y Vite. `http://localhost:5173`, con el proxy a la API.
- Documentos: ClosedXML para el Excel y Open XML SDK para el Word.
- Pruebas: xUnit en el servidor y Vitest en la pantalla. Cada tarea trae las suyas.

## Qué queda fuera

Usuarios y permisos, varios idiomas, guardar planos o modelos 3D y firmar documentos.

## Preguntas abiertas

- ¿Un requisito puede tener más de un ensayo? De momento, uno.
- ¿Quién puede decidir un hallazgo? De momento, cualquiera que escriba su nombre.
