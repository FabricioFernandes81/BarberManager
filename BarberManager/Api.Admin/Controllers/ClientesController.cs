using Application.Dispatcher;
using Application.Operacional.Clientes.DTOs;
using Application.Operacional.Clientes.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Admin.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public sealed class ClientesController : ControllerBase
{
    private readonly IDispatcher _dispatcher;

    public ClientesController(IDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpGet]
    [ProducesResponseType(
        typeof(ListarClientesAgendamentoDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ListarClientesAgendamentoDto>> Listar(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        var query = new ListarClientesAgendamentoQuery(
            pageNumber,
            pageSize,
            searchTerm);

        var resultado = await _dispatcher.Query<
            ListarClientesAgendamentoQuery,
            ListarClientesAgendamentoDto>(
                query,
                cancellationToken);

        return Ok(resultado);
    }
}