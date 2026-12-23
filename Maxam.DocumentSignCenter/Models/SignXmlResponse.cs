namespace Maxam.DocumentSignCenter.Models;

public sealed class SignXmlResponse
{
    public string Message { get; set; } = string.Empty;

    public string OutputPath { get; set; } = string.Empty;

    public DateTime CertificateValidUntil { get; set; }
}
