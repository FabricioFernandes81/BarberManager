using Application.Common.Pagination;
using Application.Dispatcher;
using Application.Saas.Usuarios.Commands;
using Application.Saas.Usuarios.DTOs;
using Application.Saas.Usuarios.Enums;
using Application.Saas.Usuarios.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Api.Saas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly IDispatcher _dispatcher;
        public UsuariosController(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        [HttpGet("{usuarioId:guid}")]
        //[Authorize(Policy = "usuario.editar")]
        public async Task<ActionResult> ObterPorId(Guid usuarioId, CancellationToken cancellationToken)
        {
            if(usuarioId == Guid.Empty)
                return BadRequest("o Identificador do usuário é inválido");


            var result = await _dispatcher.Query<GetUsuarioDetalheQuery, GetUsuarioDetalheDto?>(
                new GetUsuarioDetalheQuery
                {
                    UsuarioId = usuarioId
                },cancellationToken);

            if (result is null)
                return NotFound();

            return Ok(result);
        }
        [HttpPost("empresa")]
        public async Task<IActionResult> VincularUsuarioEmpresa([FromBody]
        VincularUsuarioEmpresaCommand command, CancellationToken cancellationToken)
        {
            var resultado = await _dispatcher.Command<VincularUsuarioEmpresaCommand,
                ResultadoVinculoUsuarioEmpresa>(
                command, cancellationToken
                );
            return resultado switch
            {
                ResultadoVinculoUsuarioEmpresa.Criado =>
                StatusCode(StatusCodes.Status201Created,
                    new { mensagem = "Usuário vinculado à empresa." }),
                ResultadoVinculoUsuarioEmpresa.Reativado =>
                Ok(new { mensagem = "Vínculo reativado com sucesso." }),
                ResultadoVinculoUsuarioEmpresa.JaAtivo =>
                Conflict(
                    new { mensagem = "Usuário já está vinculado à empresa." }),
                ResultadoVinculoUsuarioEmpresa.UsuarioNaoEncontrado =>
                NotFound(
                    new { mensagem = "Usuário não encontrado." }),

                ResultadoVinculoUsuarioEmpresa.EmpresaNaoEncontrada =>
                NotFound(
                    new { mensagem = "Empresa nao encontrada." }),

                    _=> BadRequest(new { mensagem = "Dados do vínculo são inválidos." })
            };

        }
        [HttpGet("saas")]
        [Authorize(Policy = "usuario.visualizar")]
        [ProducesResponseType(
    typeof(PagedResponse<List<UsuarioSaasListaDto>>),
    StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResponse<List<UsuarioSaasListaDto>>>>
    ListarUsuariosSaas(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
        CancellationToken cancellationToken = default)
        {
            var query = new ListarUsuariosSaasQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                Route = Url.Action(nameof(ListarUsuariosSaas))
            };

            var resultado = await _dispatcher.Query<
                ListarUsuariosSaasQuery,
                PagedResponse<List<UsuarioSaasListaDto>>>(
                    query,
                    cancellationToken);

            return Ok(resultado);
        }


        [HttpGet("administradores-barbearias")]
        [Authorize(Policy = "usuario.visualizar")]
        [ProducesResponseType(
            typeof(PagedResponse<List<UsuarioAdministradorBarberListaDto>>),
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<
            ActionResult<PagedResponse<List<UsuarioAdministradorBarberListaDto>>>>
            ListarAdministradoresBarbearias(
                [FromQuery] int pageNumber = 1,
                [FromQuery] int pageSize = 10,
                [FromQuery] string? searchTerm = null,
                CancellationToken cancellationToken = default)
        {
            var query = new ListarAdministradoresBarbeariasQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                Route = Url.Action(nameof(ListarAdministradoresBarbearias))
            };

            var resultado = await _dispatcher.Query<
                ListarAdministradoresBarbeariasQuery,
                PagedResponse<List<UsuarioAdministradorBarberListaDto>>>(
                    query,
                    cancellationToken);

            return Ok(resultado);
        }
        [HttpPost("saas")]
        [Authorize(Policy = "usuario.criar")]
        [ProducesResponseType(
    typeof(UsuarioSaasCriadoDto),
    StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<UsuarioSaasCriadoDto>> CriarUsuarioSaas(
    [FromBody] CriarUsuarioSaasCommand command,
    CancellationToken cancellationToken)
        {
            var resultado = await _dispatcher.Command<
                CriarUsuarioSaasCommand,
                UsuarioSaasCriadoDto>(
                    command,
                    cancellationToken);

            return StatusCode(StatusCodes.Status201Created, resultado);
        }

        [HttpPut("saas/{usuarioId:guid}")]
        [Authorize(Policy = "usuario.editar")]
        [ProducesResponseType(
    typeof(UsuarioSaasAtualizadoDto),
    StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UsuarioSaasAtualizadoDto>>
    AtualizarUsuarioSaas(
        Guid usuarioId,
        [FromBody] AtualizarUsuarioSaasCommand command,
        CancellationToken cancellationToken)
        {
            if (usuarioId == Guid.Empty)
                return BadRequest("O identificador do usuário é inválido.");

            if (usuarioId != command.UsuarioId)
                return BadRequest(
                    "O identificador da rota não corresponde ao identificador do comando.");

            var resultado = await _dispatcher.Command<
                AtualizarUsuarioSaasCommand,
                UsuarioSaasAtualizadoDto>(
                    command,
                    cancellationToken);

            return Ok(resultado);
        }

        [HttpPatch("saas/{usuarioId:guid}/status")]
        [Authorize(Policy = "usuario.alterar_status")]
        [ProducesResponseType(
    typeof(UsuarioSaasStatusAlteradoDto),
    StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UsuarioSaasStatusAlteradoDto>>
    AlterarStatusUsuarioSaas(
        Guid usuarioId,
        [FromBody] AlterarStatusUsuarioSaasCommand command,
        CancellationToken cancellationToken)
        {
            if (usuarioId == Guid.Empty)
                return BadRequest("Identificador inválido.");

            if (usuarioId != command.UsuarioId)
                return BadRequest(
                    "O identificador da rota não corresponde ao comando.");

            var resultado = await _dispatcher.Command<
                AlterarStatusUsuarioSaasCommand,
                UsuarioSaasStatusAlteradoDto>(
                    command,
                    cancellationToken);

            return Ok(resultado);
        }

        [HttpGet("saas/{usuarioId:guid}")]
        [Authorize(Policy = "usuario.editar")]
        [ProducesResponseType(
    typeof(UsuarioSaasDetalheDto),
    StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UsuarioSaasDetalheDto>>
    ObterUsuarioSaasPorId(
        Guid usuarioId,
        CancellationToken cancellationToken)
        {
            if (usuarioId == Guid.Empty)
                return BadRequest(
                    "O identificador do usuário é inválido.");

            var resultado = await _dispatcher.Query<
                ObterUsuarioSaasPorIdQuery,
                UsuarioSaasDetalheDto?>(
                    new ObterUsuarioSaasPorIdQuery
                    {
                        UsuarioId = usuarioId
                    },
                    cancellationToken);

            if (resultado is null)
                return NotFound();

            return Ok(resultado);
        }
    }
}
