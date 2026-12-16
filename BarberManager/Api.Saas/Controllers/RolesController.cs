using Application.Common.Pagination;
using Application.Dispatcher;
using Application.Saas.Roles.Commands;
using Application.Saas.Roles.DTOs;
using Application.Saas.Roles.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Saas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RolesController : ControllerBase
    {
        private readonly IDispatcher _dispatcher;

        public RolesController(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        [HttpGet("saas")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Policy = "role.visualizar")]
        public async Task<
            ActionResult<PagedResponse<List<RoleSaasListaDto>>>>
            ListarRolesSaas(
                [FromQuery] int pageNumber = 1,
                [FromQuery] int pageSize = 10,
                [FromQuery] string? searchTerm = null,
                CancellationToken cancellationToken = default)
        {
            var query = new ListarRolesSaasQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                Route = Url.Action(nameof(ListarRolesSaas))
            };

            var resultado = await _dispatcher.Query<
                ListarRolesSaasQuery,
                PagedResponse<List<RoleSaasListaDto>>>(
                    query,
                    cancellationToken);

            return Ok(resultado);
        }

        [HttpGet("saas/permissoes-disponiveis")]
        [Authorize(Policy = "role.visualizar")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<List<PermissaoSaasDto>>>
            ListarPermissoesSaas(
                CancellationToken cancellationToken)
        {
            var resultado = await _dispatcher.Query<
                ListarPermissoesSaasQuery,
                List<PermissaoSaasDto>>(
                    new ListarPermissoesSaasQuery(),
                    cancellationToken);

            return Ok(resultado);
        }

        [HttpGet("saas/{roleId:guid}")]
        [Authorize(Policy = "role.visualizar")]
        [ProducesResponseType(
    typeof(RoleSaasDetalheDto),
    StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<RoleSaasDetalheDto>>
    ObterRoleSaasPorId(
        Guid roleId,
        CancellationToken cancellationToken)
        {
            if (roleId == Guid.Empty)
                return BadRequest("O identificador da Role é inválido.");

            var resultado = await _dispatcher.Query<
                ObterRoleSaasPorIdQuery,
                RoleSaasDetalheDto?>(
                    new ObterRoleSaasPorIdQuery
                    {
                        RoleId = roleId
                    },
                    cancellationToken);

            if (resultado is null)
                return NotFound();

            return Ok(resultado);
        }

        [HttpPost("saas")]
        [Authorize(Policy = "role.criar")]
        [ProducesResponseType(
    typeof(RoleSaasCriadaDto),
    StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<RoleSaasCriadaDto>>
    CriarRoleSaas(
        [FromBody] CriarRoleSaasCommand command,
        CancellationToken cancellationToken)
        {
            var resultado = await _dispatcher.Command<
                CriarRoleSaasCommand,
                RoleSaasCriadaDto>(
                    command,
                    cancellationToken);

            return CreatedAtAction(
                nameof(ObterRoleSaasPorId),
                new { roleId = resultado.Id },
                resultado);
        }

        [HttpPut("saas/{roleId:guid}")]
        [Authorize(Policy = "role.editar")]
        [ProducesResponseType(typeof(RoleSaasAtualizadaDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<RoleSaasAtualizadaDto>> AtualizarRoleSaas(
    Guid roleId,
    [FromBody] AtualizarRoleSaasRequest request,
    CancellationToken cancellationToken)
        {
            var command = new AtualizarRoleSaasCommand(
                roleId,
                request.Nome,
                request.Descricao,
                request.PermissaoIds);

            var resultado = await _dispatcher.Command<
                AtualizarRoleSaasCommand,
                RoleSaasAtualizadaDto>(command);

            return Ok(resultado);
        }

        [HttpPatch("saas/{roleId:guid}/status")]
        [Authorize(Policy = "role.alterar_status")]
        [ProducesResponseType(typeof(RoleSaasAtualizadaDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<RoleSaasAtualizadaDto>> AlterarStatusRoleSaas(
    Guid roleId,
    [FromBody] AlterarStatusRoleSaasRequest request,
    CancellationToken cancellationToken)
        {
            var command = new AlterarStatusRoleSaasCommand(
                roleId,
                request.Ativo);

            var resultado = await _dispatcher.Command<
                AlterarStatusRoleSaasCommand,
                RoleSaasAtualizadaDto>(command);

            return Ok(resultado);
        }
    }
}