# Pruebas API Signing

## Base URLs

- HTTPS: `https://localhost:7020`
- HTTP: `http://localhost:5158`

## Swagger

- HTTPS: `https://localhost:7020/swagger`
- HTTP: `http://localhost:5158/swagger`

---

## 1) Estado detallado del certificado

### Endpoint
- Método: `GET`
- Ruta: `/api/signing/status`

### URLs
- HTTPS: `https://localhost:7020/api/signing/status`
- HTTP: `http://localhost:5158/api/signing/status`

### Headers recomendados
- `Accept: application/json`

### Respuesta esperada
- `200 OK`
- JSON con:
  - `ConfiguredThumbprint`
  - `CertificateThumbprint`
  - `Subject`
  - `NotBefore`
  - `NotAfter`
  - `IsConfigured`
  - `IsFound`
  - `HasPrivateKey`
  - `IsCurrentlyValid`
  - `Message`

---

## 2) Health del servicio de firma

### Endpoint
- Método: `GET`
- Ruta: `/api/signing/health`

### URLs
- HTTPS: `https://localhost:7020/api/signing/health`
- HTTP: `http://localhost:5158/api/signing/health`

### Headers recomendados
- `Accept: application/json`

### Respuesta esperada
- `200 OK` si el certificado está configurado, encontrado, con clave privada y vigente.
- `503 Service Unavailable` si falla alguna condición.

---

## 3) Firma por ruta (JSON)

### Endpoint
- Método: `POST`
- Ruta: `/api/signing/xml`

### URLs
- HTTPS: `https://localhost:7020/api/signing/xml`
- HTTP: `http://localhost:5158/api/signing/xml`

### Headers
- `Content-Type: application/json`
- `Accept: application/json`

### Body (raw JSON)
```json
{
  "inputPath": "C:\\temp\\entrada.xml",
  "outputPath": "C:\\temp\\salida.xsig"
}
```

### Respuesta esperada
- `200 OK` con JSON (`Message`, `OutputPath`, `CertificateValidUntil`).
- `400 Bad Request` si falta ruta, fichero no existe o XML no válido para el proceso.

---

## 4) Firma por stream/blob (BLOB -> BLOB)

### Endpoint
- Método: `POST`
- Ruta: `/api/signing/xml-stream`

### URLs
- HTTPS: `https://localhost:7020/api/signing/xml-stream`
- HTTP: `http://localhost:5158/api/signing/xml-stream`

### Headers
- `Content-Type: application/xml` (o `application/octet-stream`)
- `Accept: */*`

> Importante: usar un solo header `Accept`.

### Body
- Tipo: `binary`
- Fichero: XML válido (`.xml`)

### Respuesta esperada
- `200 OK`
- `Content-Type: application/octet-stream`
- Cabecera `X-Certificate-Valid-Until` con fecha de validez del certificado.
- Cuerpo binario con el XML firmado.

### Errores típicos
- `400` con `"El cuerpo de la petición está vacío."` si no se envía fichero.
- `400` si el contenido no es XML válido.

---

## Ejemplos cURL

### Status (HTTPS)
```bash
curl -k "https://localhost:7020/api/signing/status"
```

### Health (HTTP)
```bash
curl "http://localhost:5158/api/signing/health"
```

### Firma por ruta (HTTPS)
```bash
curl -k -X POST "https://localhost:7020/api/signing/xml" \
  -H "Content-Type: application/json" \
  -H "Accept: application/json" \
  -d "{\"inputPath\":\"C:\\\\temp\\\\entrada.xml\",\"outputPath\":\"C:\\\\temp\\\\salida.xsig\"}"
```

### Firma por stream (HTTPS)
```bash
curl -k -X POST "https://localhost:7020/api/signing/xml-stream" \
  -H "Content-Type: application/xml" \
  -H "Accept: */*" \
  --data-binary "@C:\\temp\\entrada.xml" \
  -o "C:\\temp\\salida.xsig"
```
