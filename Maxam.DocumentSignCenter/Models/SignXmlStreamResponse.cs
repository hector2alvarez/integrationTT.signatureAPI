namespace Maxam.DocumentSignCenter.Models;

public sealed class SignXmlStreamResponse
{
    public string Message { get; set; } = string.Empty;

    public DateTime CertificateValidUntil { get; set; }

    public byte[] SignedContent { get; set; } = [];
}
