# Maxam.DocumentSignCenter

API (.NET 10) para firma de XML.

## Estructura de la solución

- `testFirmaDigital` (consola .NET Framework 4.7.2): cliente interactivo.
- `Maxam.DocumentSignCenter` (este proyecto): servicio API con toda la lógica de firma y certificado.

## URL de ejecución

Según `Properties/launchSettings.json`:

- HTTP: `http://localhost:5158`
- HTTPS: `https://localhost:7020`

Swagger (Development):

- `https://localhost:7020/swagger`
- `http://localhost:5158/swagger`

## Endpoint disponible

### `POST /api/signatures/xml`
Firma un XML usando el certificado configurado en la API.

Body:

- `inputPath` (string, obligatorio)
- `outputPath` (string, opcional)

Respuestas:

- `200 OK`: `message`, `outputPath`, `certificateValidUntil`
- `400 Bad Request`: mensaje de error en texto plano

## Flujo de uso (consola → API)

1. Arranca `Maxam.DocumentSignCenter`.
2. Ejecuta `testFirmaDigital`.
3. La consola envía la petición a `POST /api/signatures/xml`.
4. La consola muestra resultado y ruta final del fichero firmado.

## Configuración de consola

En `../App.config` (proyecto consola):

- `ApiBaseUrl` (ejemplo: `https://localhost:7020`)
