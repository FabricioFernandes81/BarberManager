using Application.Dispatcher;
using Application.Operacional.Agendamentos.DTOs;
using Application.Publico.Agendamentos.Queries;
using Application.Publico.Barbearias.DTOs;
using Application.Publico.Barbearias.Queries;
using Application.Publico.Profissionais.DTOs;
using Application.Publico.Profissionais.Queries;
using Application.Publico.Servicos.DTOs;
using Application.Publico.Servicos.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Cliente.Controllers.Publico;

[ApiController]
[Route("api/publico/barbearias")]
public class BarbeariasPublicasController : ControllerBase
{
    private readonly IDispatcher _dispatcher;

    public BarbeariasPublicasController(IDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpGet("{slug}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(BarbeariaPublicaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BarbeariaPublicaDto>> ObterPorSlug(
        string slug,
        CancellationToken cancellationToken)
    {
        var barbearia = await _dispatcher.Query<
            ObterBarbeariaPublicaQuery,
            BarbeariaPublicaDto?>(
                new ObterBarbeariaPublicaQuery(slug),
                cancellationToken);

        if (barbearia is null)
            return NotFound();

        return Ok(barbearia);
    }

    [HttpGet("{slug}/servicos")]
    [AllowAnonymous]
    [ProducesResponseType(
    typeof(IReadOnlyCollection<ServicoPublicoDto>),
    StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyCollection<ServicoPublicoDto>>>
    ListarServicos(
        string slug,
        CancellationToken cancellationToken)
    {
        var servicos = await _dispatcher.Query<
            ListarServicosPublicosQuery,
            IReadOnlyCollection<ServicoPublicoDto>?>(
                new ListarServicosPublicosQuery(slug),
                cancellationToken);

        if (servicos is null)
            return NotFound();

        return Ok(servicos);
    }


    [HttpGet("{slug}/servicos/{servicoId:guid}/profissionais")]
    [AllowAnonymous]
    [ProducesResponseType(
    typeof(IReadOnlyCollection<ProfissionalPublicoDto>),
    StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyCollection<ProfissionalPublicoDto>>>
    ListarProfissionais(
        string slug,
        Guid servicoId,
        CancellationToken cancellationToken)
    {
        var profissionais = await _dispatcher.Query<
            ListarProfissionaisPublicosQuery,
            IReadOnlyCollection<ProfissionalPublicoDto>?>(
                new ListarProfissionaisPublicosQuery(slug, servicoId),
                cancellationToken);

        if (profissionais is null)
            return NotFound();

        return Ok(profissionais);
    }

    [HttpGet("{slug}/servicos/{servicoId:guid}/profissionais/{profissionalId:guid}/disponibilidade")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(DisponibilidadeAgendaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DisponibilidadeAgendaDto>> ObterDisponibilidade(
    string slug,
    Guid servicoId,
    Guid profissionalId,
    [FromQuery] DateOnly data,
    CancellationToken cancellationToken)
    {
        var resultado = await _dispatcher.Query<
            ObterDisponibilidadePublicaQuery,
            DisponibilidadeAgendaDto?>(
                new ObterDisponibilidadePublicaQuery(
                    slug,
                    profissionalId,
                    servicoId,
                    data),
                cancellationToken);

        if (resultado is null)
            return NotFound();

        return Ok(resultado);
    }
}