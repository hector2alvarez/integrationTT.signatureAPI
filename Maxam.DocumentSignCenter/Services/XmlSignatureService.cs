using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;
using Maxam.DocumentSignCenter.Models;

namespace Maxam.DocumentSignCenter.Services;

public sealed class XmlSignatureService : IXmlSignatureService
{
    private readonly IConfiguration _configuration;

    public XmlSignatureService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public SignXmlResponse SignXml(string inputPath, string? outputPath)
    {
        if (string.IsNullOrWhiteSpace(inputPath))
        {
            throw new ArgumentException("La ruta del XML es obligatoria.", nameof(inputPath));
        }

        if (!File.Exists(inputPath))
        {
            throw new FileNotFoundException("El fichero XML indicado no existe.", inputPath);
        }

        if (!string.Equals(Path.GetExtension(inputPath), ".xml", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("El fichero debe tener extensión .xml.");
        }

        X509Certificate2 certificate = SelectCertificate();
        string signedFilePath = SignDocument(inputPath, outputPath, certificate);

        return new SignXmlResponse
        {
            Message = $"El certificado es válido hasta el {certificate.NotAfter:yyyy-MM-dd HH:mm:ss}.",
            OutputPath = signedFilePath,
            CertificateValidUntil = certificate.NotAfter
        };
    }

    public SignXmlStreamResponse SignXmlStream(Stream inputStream)
    {
        if (inputStream is null || !inputStream.CanRead)
        {
            throw new ArgumentException("El stream de entrada no es válido.", nameof(inputStream));
        }

        if (inputStream.CanSeek)
        {
            inputStream.Position = 0;
        }

        X509Certificate2 certificate = SelectCertificate();
        var xmlDoc = new XmlDocument { PreserveWhitespace = true };

        try
        {
            xmlDoc.Load(inputStream);
        }
        catch (XmlException ex)
        {
            throw new InvalidOperationException("El contenido recibido no es un XML válido.", ex);
        }

        SignXmlDocument(xmlDoc, certificate);

        byte[] signedContent;
        using (var output = new MemoryStream())
        {
            xmlDoc.Save(output);
            signedContent = output.ToArray();
        }

        return new SignXmlStreamResponse
        {
            Message = $"El certificado es válido hasta el {certificate.NotAfter:yyyy-MM-dd HH:mm:ss}.",
            CertificateValidUntil = certificate.NotAfter,
            SignedContent = signedContent
        };
    }

    public SigningCertificateStatusResponse GetCertificateStatus()
    {
        string thumbprintConfigured = _configuration["Signing:CertificateThumbprint"] ?? string.Empty;
        string thumbprintToSearch = NormalizeThumbprint(thumbprintConfigured);

        var response = new SigningCertificateStatusResponse
        {
            ConfiguredThumbprint = thumbprintConfigured,
            IsConfigured = !string.IsNullOrWhiteSpace(thumbprintToSearch)
        };

        if (!response.IsConfigured)
        {
            response.Message = "Falta configurar Signing:CertificateThumbprint en appsettings.";
            return response;
        }

        using var store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
        store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);

        foreach (X509Certificate2 cert in store.Certificates)
        {
            if (NormalizeThumbprint(cert.Thumbprint ?? string.Empty) != thumbprintToSearch)
            {
                continue;
            }

            bool isCurrentlyValid = cert.NotBefore <= DateTime.Now && cert.NotAfter >= DateTime.Now;

            response.CertificateThumbprint = cert.Thumbprint;
            response.Subject = cert.Subject;
            response.NotBefore = cert.NotBefore;
            response.NotAfter = cert.NotAfter;
            response.IsFound = true;
            response.HasPrivateKey = cert.HasPrivateKey;
            response.IsCurrentlyValid = isCurrentlyValid;
            response.Message = isCurrentlyValid
                ? $"Certificado encontrado y vigente hasta {cert.NotAfter:yyyy-MM-dd HH:mm:ss}."
                : "Certificado encontrado, pero no está vigente en este momento.";

            return response;
        }

        response.Message = "No se encontró el certificado configurado en el almacén de máquina local.";
        return response;
    }

    private X509Certificate2 SelectCertificate()
    {
        string thumbprintConfigured = _configuration["Signing:CertificateThumbprint"] ?? string.Empty;
        string thumbprintToSearch = NormalizeThumbprint(thumbprintConfigured);

        if (string.IsNullOrWhiteSpace(thumbprintToSearch))
        {
            throw new InvalidOperationException("Falta configurar Signing:CertificateThumbprint en appsettings.");
        }

        using var store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
        store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);

        foreach (X509Certificate2 cert in store.Certificates)
        {
            if (NormalizeThumbprint(cert.Thumbprint ?? string.Empty) != thumbprintToSearch)
            {
                continue;
            }

            if (!cert.HasPrivateKey)
            {
                throw new InvalidOperationException("El certificado configurado no tiene clave privada.");
            }

            if (cert.NotBefore > DateTime.Now || cert.NotAfter < DateTime.Now)
            {
                throw new InvalidOperationException("El certificado configurado no está vigente en este momento.");
            }

            return cert;
        }

        throw new InvalidOperationException("No se encontró el certificado configurado en el almacén de máquina local.");
    }

    private static string SignDocument(string inputPath, string? outputPath, X509Certificate2 certificate)
    {
        var xmlDoc = new XmlDocument { PreserveWhitespace = true };
        xmlDoc.Load(inputPath);

        SignXmlDocument(xmlDoc, certificate);

        string finalOutputPath = string.IsNullOrWhiteSpace(outputPath)
            ? Path.ChangeExtension(inputPath, ".xsig")
            : outputPath;

        xmlDoc.Save(finalOutputPath);
        return finalOutputPath;
    }

    private static void SignXmlDocument(XmlDocument xmlDoc, X509Certificate2 certificate)
    {
        var signedXml = new SignedXml(xmlDoc);
        RSA? rsaKey = certificate.GetRSAPrivateKey();

        if (rsaKey is null)
        {
            throw new InvalidOperationException("El certificado seleccionado no tiene clave privada RSA disponible.");
        }

        signedXml.SigningKey = rsaKey;
        if (signedXml.SignedInfo is null)
        {
            throw new InvalidOperationException("No se pudo inicializar SignedInfo para la firma XML.");
        }

        signedXml.SignedInfo.SignatureMethod = SignedXml.XmlDsigRSASHA256Url;

        var reference = new Reference(string.Empty)
        {
            DigestMethod = SignedXml.XmlDsigSHA256Url
        };
        reference.AddTransform(new XmlDsigEnvelopedSignatureTransform());
        reference.AddTransform(new XmlDsigC14NTransform());
        signedXml.AddReference(reference);

        var keyInfo = new KeyInfo();
        keyInfo.AddClause(new KeyInfoX509Data(certificate));
        signedXml.KeyInfo = keyInfo;

        signedXml.ComputeSignature();

        XmlElement signatureElement = signedXml.GetXml();
        xmlDoc.DocumentElement!.AppendChild(xmlDoc.ImportNode(signatureElement, true));
    }

    private static string NormalizeThumbprint(string thumbprint)
    {
        return thumbprint.Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();
    }
}
