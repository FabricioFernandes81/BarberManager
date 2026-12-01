using Application.Dispatcher;
using Application.Operacional.Agendamentos.DTOs;
using Application.Operacional.Agendamentos.Queries;
using Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Admin.Controllers.Integracoes;

[ApiController]
[Route("api/integracoes/n8n/horarios-funcionamento")]
/*[Authorize(
    AuthenticationSchemes =
        N8nServiceDefaults.AuthenticationScheme)]*/
[AllowAnonymous]
public sealed class N8nHorarioFuncionamentoController : ControllerBase
{
    private readonly IDispatcher _dispatcher;

    public N8nHorarioFuncionamentoController(
        IDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpGet]
    [ProducesResponseType(
        typeof(HorarioFuncionamentoDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<HorarioFuncionamentoDto>> Listar(
        [FromQuery] string instance,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(instance))
        {
            return BadRequest(
                "A instância WhatsApp é obrigatória.");
        }

        var query =
            new ListarHorariosFuncionamentoWhatsAppQuery(instance);

        var resultado =
            await _dispatcher.Query<
                ListarHorariosFuncionamentoWhatsAppQuery,
                HorarioFuncionamentoDto>(
                    query,
                    cancellationToken);

        return Ok(resultado);
    }
}