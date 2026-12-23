using Maxam.DocumentSignCenter.Models;
using Maxam.DocumentSignCenter.Services;
using Microsoft.AspNetCore.Mvc;

namespace Maxam.DocumentSignCenter.Controllers;

[ApiController]
[Route("api/signing")]
public sealed class SignaturesController : ControllerBase
{
    private readonly IXmlSignatureService _xmlSignatureService;

    public SignaturesController(IXmlSignatureService xmlSignatureService)
    {
        _xmlSignatureService = xmlSignatureService;
    }

    [HttpPost("xml")]
    [ProducesResponseType(typeof(SignXmlResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult SignXml([FromBody] SignXmlRequest request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.InputPath))
        {
            return BadRequest("Debes informar InputPath.");
        }

        try
        {
            SignXmlResponse response = _xmlSignatureService.SignXml(request.InputPath, request.OutputPath);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("xml-stream")]
    [Consumes("application/xml", "text/xml", "application/octet-stream")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SignXmlStream()
    {
        try
        {
            if (Request.Body is null)
            {
                return BadRequest("El cuerpo de la petición está vacío.");
            }

            await using var buffer = new MemoryStream();
            await Request.Body.CopyToAsync(buffer);
            buffer.Position = 0;

            SignXmlStreamResponse response = _xmlSignatureService.SignXmlStream(buffer);
            Response.Headers["X-Certificate-Valid-Until"] = response.CertificateValidUntil.ToString("yyyy-MM-dd HH:mm:ss");
            return File(response.SignedContent, "application/octet-stream", "signed.xsig");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("status")]
    [ProducesResponseType(typeof(SigningCertificateStatusResponse), StatusCodes.Status200OK)]
    public IActionResult GetStatus()
    {
        SigningCertificateStatusResponse response = _xmlSignatureService.GetCertificateStatus();
        return Ok(response);
    }

    [HttpGet("health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetHealth()
    {
        SigningCertificateStatusResponse status = _xmlSignatureService.GetCertificateStatus();

        bool isHealthy = status.IsConfigured && status.IsFound && status.HasPrivateKey && status.IsCurrentlyValid;

        var response = new
        {
            Status = isHealthy ? "Healthy" : "Unhealthy",
            status.Message,
            status.IsConfigured,
            status.IsFound,
            status.HasPrivateKey,
            status.IsCurrentlyValid,
            CheckedAt = DateTime.UtcNow
        };

        return isHealthy
            ? Ok(response)
            : StatusCode(StatusCodes.Status503ServiceUnavailable, response);
    }
}
