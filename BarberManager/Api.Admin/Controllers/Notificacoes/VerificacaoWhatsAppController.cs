using Application.Common.Tenancy;
using Application.Interfaces.Notificacoes;
using Application.Operacional.Notificacoes.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Admin.Controllers.Notificacoes;

[ApiController]
[Route("api/notificacoes/whatsapp/verificacao")]
[Authorize]
public sealed class VerificacaoWhatsAppController : ControllerBase
{
    private readonly IConfirmarVerificacaoWhatsAppService _service;
    private readonly ITenantContext _tenantContext;

    public VerificacaoWhatsAppController(
        IConfirmarVerificacaoWhatsAppService service,
        ITenantContext tenantContext)
    {
        _service = service;
        _tenantContext = tenantContext;
    }

    /// <summary>
    /// Confirma o código de verificação do WhatsApp
    /// da empresa autenticada.
    /// </summary>
    [HttpPost("{desafioId:guid}/confirmar")]
    [ProducesResponseType(
        typeof(ConfirmarVerificacaoWhatsAppResultadoDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<
        ActionResult<ConfirmarVerificacaoWhatsAppResultadoDto>>
        Confirmar(
            Guid desafioId,
            [FromBody] ConfirmarVerificacaoWhatsAppRequest request,
            CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsAvailable)
            return Unauthorized();

        var resultado = await _service.ConfirmarAsync(
            _tenantContext.EmpresaId,
            desafioId,
            request.Codigo,
            cancellationToken);

        return Ok(resultado);
    }
}