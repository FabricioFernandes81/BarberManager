
using Application.Dispatcher;
using Application.Saas.Dashboard.DTOs;
using Application.Saas.Dashboard.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Saas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "dashboard.visualizar")]
    public class DashboardController : ControllerBase
    {
        private readonly IDispatcher _dispatcher;

        public DashboardController(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        [HttpGet("resumo")]
        [ProducesResponseType(
            typeof(DashboardResumoDto),
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<DashboardResumoDto>> ObterResumo(
            CancellationToken cancellationToken)
        {
            var resultado = await _dispatcher.Query<
                ObterDashboardResumoQuery,
                DashboardResumoDto>(
                    new ObterDashboardResumoQuery(),
                    cancellationToken);

            return Ok(resultado);
        }


        [HttpGet("historico")]
        [ProducesResponseType(
            typeof(DashboardHistoricoDto),
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<DashboardHistoricoDto>> ObterHistorico(
            [FromQuery] int meses = 12,
            CancellationToken cancellationToken = default)
        {
            var resultado = await _dispatcher.Query<
                ObterDashboardHistoricoQuery,
                DashboardHistoricoDto>(
                    new ObterDashboardHistoricoQuery(meses),
                    cancellationToken);

            return Ok(resultado);
        }


    }
}
