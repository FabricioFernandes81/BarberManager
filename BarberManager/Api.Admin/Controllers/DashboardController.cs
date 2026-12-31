using Application.Dispatcher;
using Application.Operacional.Dashboard.DTOs;
using Application.Operacional.Dashboard.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Admin.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public sealed class DashboardController : ControllerBase
{
    private readonly IDispatcher _dispatcher;

    public DashboardController(IDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpGet("operacional")]
    [ProducesResponseType(
        typeof(DashboardOperacionalDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<DashboardOperacionalDto>>
        ObterDashboardOperacional(
            CancellationToken cancellationToken)
    {
        var resultado = await _dispatcher.Query<
            ObterDashboardOperacionalQuery,
            DashboardOperacionalDto>(
                new ObterDashboardOperacionalQuery(),
                cancellationToken);

        return Ok(resultado);
    }
}