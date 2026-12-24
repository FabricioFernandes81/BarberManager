
using Application.Interfaces.Notificacoes;
using Application.Saas.Notificacoes.DTOs;
using Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Cliente.Controllers.Integracoes;

[ApiController]
[Route("api/integracoes/n8n/plataforma-whatsapp")]
[Authorize(
    AuthenticationSchemes =
        N8nServiceDefaults.AuthenticationScheme)]
public sealed class N8nPlataformaWhatsAppController : ControllerBase
{
    private readonly IEnviarOtpInstitucionalService _service;

    public N8nPlataformaWhatsAppController(
        IEnviarOtpInstitucionalService service)
    {
        _service = service;
    }

    /// <summary>
    /// Processa o envio de um OTP pelo WhatsApp institucional
    /// do BarberManager.
    /// </summary>
    [HttpPost("verificacao/enviar")]
    [ProducesResponseType(
        typeof(EnviarOtpInstitucionalResultadoDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EnviarOtpInstitucionalResultadoDto>>
        Enviar(
            [FromBody] EnviarOtpInstitucionalRequest request,
            CancellationToken cancellationToken)
    {
        if (request.OutboxEventId == Guid.Empty)
        {
            return BadRequest(new
            {
                mensagem = "Identificador do evento inválido."
            });
        }

        var resultado = await _service.EnviarAsync(
            request.OutboxEventId,
            cancellationToken);

        return Ok(resultado);
    }
}
