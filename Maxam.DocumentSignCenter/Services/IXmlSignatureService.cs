using Maxam.DocumentSignCenter.Models;

namespace Maxam.DocumentSignCenter.Services;

public interface IXmlSignatureService
{
    SignXmlResponse SignXml(string inputPath, string? outputPath);

    SignXmlStreamResponse SignXmlStream(Stream inputStream);

    SigningCertificateStatusResponse GetCertificateStatus();
}
