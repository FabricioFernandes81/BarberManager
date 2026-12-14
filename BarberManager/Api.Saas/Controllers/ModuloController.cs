using Application.Dispatcher;
using Application.Saas.Modulos.DTOs;
using Application.Saas.Modulos.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Saas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "modulo.visualizar")]
    public class ModuloController : ControllerBase
    {
        private readonly IDispatcher _dispatcher;

        public ModuloController(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        [HttpGet("ativos")]
        [ProducesResponseType(
            typeof(List<ModuloDisponivelDto>),
            StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ModuloDisponivelDto>>>
            ListarAtivos(CancellationToken cancellationToken)
        {
            var resultado = await _dispatcher.Query<
                ListarModulosAtivosQuery,
                List<ModuloDisponivelDto>>(
                    new ListarModulosAtivosQuery(),
                    cancellationToken);

            return Ok(resultado);
        }
    }
}