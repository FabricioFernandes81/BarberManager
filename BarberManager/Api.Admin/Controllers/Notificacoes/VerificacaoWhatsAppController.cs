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
    private readonly IConfirmarVerificacaoWhatsAppService _confirmacaoService;
    private readonly IIniciarVerificacaoWhatsAppService _iniciarService;
    private readonly ITenantContext _tenantContext;

    public VerificacaoWhatsAppController(
        IConfirmarVerificacaoWhatsAppService confirmacaoService,
        IIniciarVerificacaoWhatsAppService iniciarService,
        ITenantContext tenantContext)
    {
        _confirmacaoService = confirmacaoService;
        _iniciarService = iniciarService;
        _tenantContext = tenantContext;
    }

    /// <summary>
    /// Solicita o envio de um código de verificação WhatsApp.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(
        typeof(IniciarVerificacaoWhatsAppResultadoDto),
        StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IniciarVerificacaoWhatsAppResultadoDto>>
        Iniciar(
            [FromBody] IniciarVerificacaoWhatsAppRequest request,
            CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsAvailable)
            return Unauthorized();

        var resultado = await _iniciarService.IniciarAsync(
            _tenantContext.EmpresaId,
            request.TelefoneE164,
            cancellationToken);

        return Accepted(resultado);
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

        var resultado = await _confirmacaoService.ConfirmarAsync(
            _tenantContext.EmpresaId,
            desafioId,
            request.Codigo,
            cancellationToken);

        return Ok(resultado);
    }
}