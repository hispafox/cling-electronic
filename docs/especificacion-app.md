# Cuaderno de proyecto: especificación

Qué tiene que hacer la aplicación y cómo se sabe que lo hace. El porqué, las reglas (RN) y el modelo de datos están en `analisis-app.md`.

## Qué hace

| N.º | Función | Reglas | Se da por buena cuando |
|---|---|---|---|
| F-01 | Importar la matriz en CSV | RN-01, RN-06 | Con `datos/matriz.csv` entran 15 requisitos: 8 con ensayo, 3 parciales y 4 sin ensayo. Con una línea mala no entra ninguno y dice cuál es |
| F-02 | Ver los requisitos y filtrarlos por cobertura y por origen | RN-04 | «Sin ensayo» enseña R-05, R-06, R-11 y R-14 |
| F-03 | Asignar un ensayo y anotar su resultado, y cambiar la cobertura | RN-02, RN-03, RN-04 | No deja guardar «Con ensayo» en un requisito sin ensayos, y explica por qué |
| F-04 | Apuntar hallazgos y decidirlos | RN-01, RN-05 | Un hallazgo decidido guarda la decisión, quién la tomó y cuándo |
| F-05 | Descargar la matriz en Excel | RN-07 | El recuento de la hoja coincide con el de la pantalla |
| F-06 | Descargar la revisión en Word | RN-07 | Los hallazgos salen de mayor a menor gravedad, con su decisión |
| F-07 | Ver todos los productos | | Las cifras de cada producto coinciden con las que se ven al entrar en él |
| F-08 | Trabajar con la aplicación desde Claude | RN-01 a RN-05 | Claude ve lo mismo que la pantalla, y una regla le frena igual |

## Cómo entra la matriz

Cada línea del CSV crea un requisito. Si «Ensayo previsto» trae texto, crea además un ensayo con ese método y el resultado «Pendiente». La columna «Estado» es la cobertura.

La columna «Evidencia» no se importa: la evidencia se anota después en cada ensayo. Un texto con punto y coma tiene que ir entre comillas; si no, la línea se rechaza.

## Con qué se hace

- Servidor: .NET 10, API mínima, EF Core con SQLite. `https://localhost:5001`.
- Pantalla: React con TypeScript y Vite. `http://localhost:5173`, con el proxy a la API.
- Documentos: ClosedXML para el Excel y Open XML SDK para el Word.
- Pruebas: xUnit en el servidor y Vitest en la pantalla. Cada tarea trae las suyas.

## Qué queda fuera

Usuarios y permisos, varios idiomas, guardar planos o modelos 3D y firmar documentos.
