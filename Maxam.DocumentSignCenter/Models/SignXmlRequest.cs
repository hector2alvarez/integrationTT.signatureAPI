namespace Maxam.DocumentSignCenter.Models;

public sealed class SignXmlRequest
{
    public string InputPath { get; set; } = string.Empty;

    public string? OutputPath { get; set; }
}
