# Instalación en servidor de desarrollo

Este documento describe cómo desplegar y ejecutar `Maxam.DocumentSignCenter` en un servidor de desarrollo Windows.

## 1) Requisitos previos

- Windows Server / Windows con acceso administrativo.
- .NET Runtime **10.0** instalado (ASP.NET Core Runtime).
- Acceso al certificado de firma en el almacén de certificados del usuario que ejecutará la API.
- Puerto(s) abiertos en firewall para la API.

## 2) Código y compilación

Desde una máquina de build o directamente en el servidor:

```powershell
git clone <repositorio>
cd TTServices
dotnet restore "TTServices.sln"
dotnet build "TTServices.sln" -c Release
```

Publicar la API:

```powershell
dotnet publish "Maxam.DocumentSignCenter\Maxam.DocumentSignCenter.csproj" -c Release -o "C:\Deploy\Maxam.DocumentSignCenter"
```

## 3) Configuración de appsettings

Editar en la carpeta publicada (`C:\Deploy\Maxam.DocumentSignCenter`) el archivo `appsettings.json`:

```json
{
  "Signing": {
	"CertificateThumbprint": "<THUMBPRINT_CERTIFICADO>"
  }
}
```

> El thumbprint debe corresponder al certificado instalado en el almacén `CurrentUser\My` del usuario que ejecuta la API.

## 4) Instalación del certificado

1. Importar certificado (con clave privada) en:
   - `CurrentUser` -> `Personal` -> `Certificates`.
2. Verificar que:
   - El thumbprint coincide con `Signing:CertificateThumbprint`.
   - El certificado tiene clave privada.
   - El certificado está vigente (`NotBefore/NotAfter`).

## 5) Ejecución de la API

### Opción A: Ejecución directa (rápida para desarrollo)

```powershell
cd C:\Deploy\Maxam.DocumentSignCenter
set ASPNETCORE_ENVIRONMENT=Development
dotnet Maxam.DocumentSignCenter.dll --urls "http://0.0.0.0:5158;https://0.0.0.0:7020"
```

### Opción B: Servicio Windows (recomendado en servidor)

Crear servicio (ejemplo con `sc.exe`):

```powershell
sc.exe create MaxamDocumentSignCenter binPath= "\"C:\Program Files\dotnet\dotnet.exe\" \"C:\Deploy\Maxam.DocumentSignCenter\Maxam.DocumentSignCenter.dll\" --urls \"http://0.0.0.0:5158;https://0.0.0.0:7020\"" start= auto
```

Iniciar servicio:

```powershell
sc.exe start MaxamDocumentSignCenter
```

> Importante: el servicio debe ejecutarse con un usuario que tenga el certificado en `CurrentUser\My`.

## 6) Firewall

Abrir puertos usados por la API (ejemplo):

```powershell
netsh advfirewall firewall add rule name="Maxam Sign API HTTP" dir=in action=allow protocol=TCP localport=5158
netsh advfirewall firewall add rule name="Maxam Sign API HTTPS" dir=in action=allow protocol=TCP localport=7020
```

## 7) Verificación funcional

### Swagger (solo en Development)
- `https://<servidor>:7020/swagger`
- `http://<servidor>:5158/swagger`

### Endpoints de comprobación
- `GET /api/signing/status`
- `GET /api/signing/health`

Ejemplo:

```powershell
curl http://<servidor>:5158/api/signing/health
```

## 8) Prueba de firma por stream (BLOB -> BLOB)

```powershell
curl -X POST "http://<servidor>:5158/api/signing/xml-stream" `
  -H "Content-Type: application/xml" `
  -H "Accept: */*" `
  --data-binary "@C:\temp\entrada.xml" `
  -o "C:\temp\salida.xsig"
```

## 9) Problemas comunes

- `503` en `/health`: certificado no encontrado/no vigente/sin clave privada.
- `400` en `/xml-stream`: XML inválido o body vacío.
- Error de certificado HTTPS: para desarrollo usar HTTP o instalar certificado de confianza en el servidor/cliente.
- Cambios no visibles en debug: reiniciar proceso/servicio.

## 10) Checklist de puesta en marcha

- [ ] Runtime .NET 10 instalado.
- [ ] API publicada en `C:\Deploy\Maxam.DocumentSignCenter`.
- [ ] `appsettings.json` con thumbprint correcto.
- [ ] Certificado con clave privada en `CurrentUser\My` del usuario de ejecución.
- [ ] Puertos abiertos en firewall.
- [ ] `/api/signing/status` responde 200.
- [ ] `/api/signing/health` responde 200.
- [ ] Prueba `xml-stream` devuelve `.xsig`.
