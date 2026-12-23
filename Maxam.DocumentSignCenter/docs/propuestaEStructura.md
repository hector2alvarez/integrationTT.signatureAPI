# Propuesta de estructura TTServices

## Objetivo
Separar responsabilidades por API y mantener la raíz de `TTServices` limpia, con una organización predecible para crecimiento futuro.

## Estructura de carpetas propuesta

- `TTServices/`
  - `.github/`
  - `docs/`
	- `arquitectura/`
	- `operacion/`
  - `src/`
	- `TTServices.Signing.Api/`
	- `TTServices.Box.Api/`
	- `TTServices.Fcm.Api/`
	- `TTServices.Mobility.Api/` (opcional, cuando se incorpore)
	- `TTServices.Shared/` (DTOs, utilidades y contratos comunes)
  - `tests/`
	- `TTServices.Signing.Api.Tests/`
	- `TTServices.Box.Api.Tests/`
	- `TTServices.Fcm.Api.Tests/`
	- `TTServices.Mobility.Api.Tests/` (opcional)
  - `TTServices.sln`

## APIs y responsabilidades

### 1) TTServices.Signing.Api
- Firma de XML.
- Endpoints de firma por ruta y por stream/blob.
- Gestión de certificado local (thumbprint en configuración).

### 2) TTServices.Box.Api
- Operaciones con Box (subida, descarga, metadatos, carpetas).
- Encapsular autenticación OAuth/JWT de Box.

### 3) TTServices.Fcm.Api
- Envío de notificaciones push vía Firebase Cloud Messaging.
- Plantillas/mensajes y envío por token, topic o segmento.

### 4) TTServices.Mobility.Api (opcional)
- Funcionalidad de movilidad, desacoplada del resto.
- Integraciones específicas del dominio móvil.

## Convenciones recomendadas

### Rutas base por API
- Signing: `/api/signing`
- Box: `/api/box`
- FCM: `/api/fcm`
- Mobility: `/api/mobility`

### Puertos locales sugeridos
- Signing: `https://localhost:7020` / `http://localhost:5158`
- Box: `https://localhost:7030` / `http://localhost:5160`
- FCM: `https://localhost:7040` / `http://localhost:5162`
- Mobility: `https://localhost:7050` / `http://localhost:5164`

> Ajustar en `Properties/launchSettings.json` de cada API para evitar colisiones.

### Swagger
- Siempre habilitado en `Development`.
- URL: `https://localhost:<puerto>/swagger`

## Nomenclatura
- Proyectos API: `TTServices.<Dominio>.Api`
- Tests: `TTServices.<Dominio>.Api.Tests`
- Clases de integración externas en carpeta `Integrations` por proyecto.
- Servicios de dominio en carpeta `Services`.

## Gestión de solución

### Opción A (recomendada)
Una solución principal `TTServices.sln` con todas las APIs y tests.

### Opción B
Una solución por API + una solución agregada para desarrollo local.

## Checklist de incorporación de nueva API
1. Crear proyecto en `src/TTServices.<Dominio>.Api`.
2. Configurar `launchSettings.json` con puertos únicos.
3. Definir ruta base (`/api/<dominio>`).
4. Activar Swagger en `Development`.
5. Añadir proyecto de tests en `tests/TTServices.<Dominio>.Api.Tests`.
6. Registrar en `TTServices.sln`.
7. Documentar URL y endpoints principales en `docs/`.

## Riesgos y mitigaciones
- Colisión de puertos: reservar rango por servicio.
- Código duplicado entre APIs: mover a `TTServices.Shared`.
- Acoplamiento entre APIs: comunicar por contratos claros (HTTP/cola) y evitar referencias cruzadas innecesarias.

## Siguiente paso sugerido
Aplicar esta estructura primero a Signing (actual) y luego crear la base de Box y FCM con proyecto vacío, swagger y health check.