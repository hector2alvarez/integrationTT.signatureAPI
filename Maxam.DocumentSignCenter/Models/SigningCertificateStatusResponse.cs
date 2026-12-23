namespace Maxam.DocumentSignCenter.Models;

public sealed class SigningCertificateStatusResponse
{
    public string ConfiguredThumbprint { get; set; } = string.Empty;

    public string? CertificateThumbprint { get; set; }

    public string? Subject { get; set; }

    public DateTime? NotBefore { get; set; }

    public DateTime? NotAfter { get; set; }

    public bool IsConfigured { get; set; }

    public bool IsFound { get; set; }

    public bool HasPrivateKey { get; set; }

    public bool IsCurrentlyValid { get; set; }

    public string Message { get; set; } = string.Empty;
}
