
using Application.Common.Pagination;
using Application.Dispatcher;
using Application.Saas.Planos.Commands;
using Application.Saas.Planos.DTOs;
using Application.Saas.Planos.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Saas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlanoController : ControllerBase
    {
        private readonly IDispatcher _dispacher;

        public PlanoController(IDispatcher dispatcher)
        {
            _dispacher = dispatcher;
        }

        [HttpGet]
        public async Task<ActionResult> ListarPlanos([FromQuery] PaginationFilter filter)
        {
            var result = await _dispacher.Query <GetPlanosQuery,PagedResponse<List<GetPlanoDto>>>
            (new GetPlanosQuery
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

        [AllowAnonymous]
        [HttpGet("listaPlanos")]
        [ProducesResponseType(
        typeof(List<PlanoPublicoDto>),
        StatusCodes.Status200OK)]
        public async Task<ActionResult> ListarPlanos(CancellationToken cancellationToken)
        {

            var planos = await _dispacher.Query<ListarPlanosPublicosQuery, List<PlanoPublicoDto>>
                (
                new ListarPlanosPublicosQuery()
                ,cancellationToken);
                
           

            return Ok(planos);
        }

        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ProducesResponseType(typeof(CriarPlanoDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> CriarPlano(
            [FromBody] CriarPlanoCommand command,
            CancellationToken cancellationToken)
        {
            var resultado = await _dispacher.Command<CriarPlanoCommand, CriarPlanoDto>(
                command,
                cancellationToken);

            return CreatedAtAction(
                nameof(ListarPlanos),
                new { },
                resultado);
        }


        [Authorize(Roles = "Administrador")]
        [HttpGet("{planoId:guid}")]
        [ProducesResponseType(
            typeof(PlanoDetalhesDto),
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PlanoDetalhesDto>> ObterDetalhes(
            Guid planoId,
            CancellationToken cancellationToken)
        {
            var resultado = await _dispacher.Query<
                ObterPlanoDetalhesQuery,
                PlanoDetalhesDto?>(
                    new ObterPlanoDetalhesQuery(planoId),
                    cancellationToken);

            if (resultado is null)
                return NotFound("Plano não encontrado.");

            return Ok(resultado);
        }



        [Authorize(Roles = "Administrador")]
        [HttpPut("{planoId:guid}")]
        [ProducesResponseType(
            typeof(AtualizarPlanoDto),
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AtualizarPlanoDto>> Atualizar(
            [FromRoute] Guid planoId,
            [FromBody] AtualizarPlanoCommand command,
            CancellationToken cancellationToken)
        {
            var comando = command with
            {
                PlanoId = planoId
            };

            var resultado = await _dispacher.Command<
                AtualizarPlanoCommand,
                AtualizarPlanoDto>(
                    comando,
                    cancellationToken);

            return Ok(resultado);
        }


    }
}
