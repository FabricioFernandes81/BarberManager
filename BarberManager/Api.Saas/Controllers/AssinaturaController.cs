using Application.Common.Pagination;
using Application.Dispatcher;
using Application.Saas.Assinaturas.Commands;
using Application.Saas.Assinaturas.DTOs;
using Application.Saas.Assinaturas.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Saas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssinaturaController : ControllerBase
    {
        private readonly IDispatcher _dispatcher;

        public AssinaturaController(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        //  [Authorize(Roles = "Administrador")]
        [HttpGet]
        [Authorize(Policy = "assinatura.visualizar")]
        public async Task<ActionResult> ListarAssinaturas([FromQuery] PaginationFilter filter)
        {
            var result = await _dispatcher.Query<GetAssinaturaQuery, PagedResponse<List<GetAssinaturaDto>>> (
                new GetAssinaturaQuery
                {
                    pageNumber = filter.PageNumber,
                    pageSize = filter.PageSize,
                    SearchTerm = filter.SearchTerm,
                    SortBy = filter.SortBy,
                    Status = filter.Status,
                    Route = Request.Path.Value
                });

            return Ok(result);
        }


        [Authorize(Policy = "assinatura.visualizar")]
        [HttpGet("{assinaturaId:guid}/faturas")]
        public async Task<ActionResult> ListarFaturas(
    Guid assinaturaId,
    [FromQuery] PaginationFilter filter,
    CancellationToken cancellationToken)
        {
            if (assinaturaId == Guid.Empty)
            {
                return BadRequest(new
                {
                    mensagem = "Identificador da assinatura inválido."
                });
            }

            var resultado = await _dispatcher.Query<
                GetFaturasAssinaturaQuery,
                PagedResponse<List<GetFaturaAssinaturaDto>>?>(
                    new GetFaturasAssinaturaQuery
                    {
                        AssinaturaId = assinaturaId,
                        PageNumber = filter.PageNumber,
                        PageSize = filter.PageSize,
                        Route = Request.Path.Value
                    },
                    cancellationToken);

            if (resultado is null)
            {
                return NotFound(new
                {
                    mensagem = "Assinatura não encontrada."
                });
            }

            return Ok(resultado);
        }

        [Authorize(Policy = "assinatura.alterar_plano")]
        [HttpPost("{assinaturaId:guid}/alterar-plano")]
        [ProducesResponseType(
    typeof(AlterarPlanoAssinaturaDto),
    StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<AlterarPlanoAssinaturaDto>>
    AlterarPlano(
        Guid assinaturaId,
        [FromBody] AlterarPlanoAssinaturaRequest request,
        CancellationToken cancellationToken)
        {
            if (assinaturaId == Guid.Empty)
            {
                return BadRequest(new
                {
                    mensagem = "Identificador da assinatura inválido."
                });
            }

            if (request.PlanoId == Guid.Empty)
            {
                return BadRequest(new
                {
                    mensagem = "Identificador do plano inválido."
                });
            }

            var command = new AlterarPlanoAssinaturaCommand(
                assinaturaId,
                request.PlanoId);

            var resultado = await _dispatcher.Command<
                AlterarPlanoAssinaturaCommand,
                AlterarPlanoAssinaturaDto>(
                    command,
                    cancellationToken);

            return Ok(resultado);
        }
    }
}
