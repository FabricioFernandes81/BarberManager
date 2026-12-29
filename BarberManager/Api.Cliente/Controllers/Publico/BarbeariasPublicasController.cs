using Api.Cliente.Contracts.Publico;
using Application.Clientes.Commands;
using Application.Clientes.DTOs;
using Application.Dispatcher;
using Application.Interfaces.Empresas;
using Application.Interfaces.Notificacoes;
using Application.Operacional.Agendamentos.DTOs;
using Application.Operacional.Agendamentos.Queries;
using Application.Operacional.Notificacoes.DTOs;
using Application.Publico.Agendamentos.Commands;
using Application.Publico.Agendamentos.Queries;
using Application.Publico.Barbearias.DTOs;
using Application.Publico.Barbearias.Queries;
using Application.Publico.Profissionais.DTOs;
using Application.Publico.Profissionais.Queries;
using Application.Publico.Servicos.DTOs;
using Application.Publico.Servicos.Queries;
using Domain.Entities.Common.Enuns;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Cliente.Controllers.Publico;

[ApiController]
[Route("api/publico/barbearias")]
public class BarbeariasPublicasController : ControllerBase
{
    private readonly IDispatcher _dispatcher;
    private readonly IRepositorioBarbeariaPublica _repositorioBarbearia;
    private readonly IIniciarVerificacaoClienteService _iniciarVerificacao;

    private readonly IEmitirAutorizacaoCadastroClientePublicoService _emitirAutorizacao;


    public BarbeariasPublicasController(
    IDispatcher dispatcher,
    IRepositorioBarbeariaPublica repositorioBarbearia,
   IIniciarVerificacaoClienteService iniciarVerificacao,
    IEmitirAutorizacaoCadastroClientePublicoService emitirAutorizacao)
    {
        _dispatcher = dispatcher;
        _repositorioBarbearia = repositorioBarbearia;
        _iniciarVerificacao = iniciarVerificacao;
        _emitirAutorizacao = emitirAutorizacao;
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


    [HttpPost("{slug}/cadastro/verificacao")]
    [AllowAnonymous]
    [ProducesResponseType(
        typeof(IniciarVerificacaoWhatsAppResultadoDto),
        StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> SolicitarVerificacaoCadastro(
        string slug,
        [FromBody] SolicitarVerificacaoCadastroClientePublicoRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return BadRequest("Slug da barbearia não informado.");

        if (string.IsNullOrWhiteSpace(request.Telefone))
            return BadRequest("Telefone obrigatório.");

        // 1. Validar se a barbearia existe e está ativa.
        var empresaId =
            await _repositorioBarbearia.ObterEmpresaIdAtivaPorSlugAsync(
                slug.Trim(),
                cancellationToken);

        if (empresaId is null)
            return NotFound("Barbearia não encontrada ou indisponível.");

        // 2. Normalizar telefone brasileiro.
        var telefoneE164 = NormalizarTelefoneBrasil(request.Telefone);

        if (telefoneE164 is null)
            return BadRequest(
                "Telefone inválido. Informe um celular brasileiro com DDD.");

        // 3. Criar desafio global, sem vinculação à empresa.
        var resultado = await _iniciarVerificacao.IniciarAsync(
            telefoneE164,
            cancellationToken);

        // 4. A Outbox SaaS encaminhará o evento ao workflow institucional.
        return Accepted(resultado);
    }


    private static string? NormalizarTelefoneBrasil(string telefone)
    {
        var numeros = new string(
            telefone.Where(c => c >= '0' && c <= '9').ToArray());

        // Aceita telefone local ou com código do Brasil.
        if (numeros.StartsWith("55"))
            numeros = numeros[2..];

        // Celular brasileiro: DDD + nove dígitos.
        if (numeros.Length != 11)
            return null;

        if (numeros[2] != '9')
            return null;

        return $"+55{numeros}";
    }

    [HttpPost("{slug}/cadastro/verificacao/confirmar")]
    [AllowAnonymous]
    [ProducesResponseType(
    typeof(EmitirAutorizacaoCadastroClientePublicoResultadoDto),
    StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ConfirmarVerificacaoCadastro(
    string slug,
    [FromBody] ConfirmarVerificacaoCadastroClientePublicoRequest request,
    CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return BadRequest("Slug da barbearia não informado.");

        if (request.DesafioId == Guid.Empty)
            return BadRequest("Desafio de verificação inválido.");

        if (string.IsNullOrWhiteSpace(request.Codigo))
            return BadRequest("Código de verificação obrigatório.");
        if (request.Codigo.Length != 6 ||
    !request.Codigo.All(char.IsDigit))
        {
            return BadRequest(
                "O código de verificação deve conter seis dígitos.");
        }

        var empresaId =
            await _repositorioBarbearia.ObterEmpresaIdAtivaPorSlugAsync(
                slug.Trim(),
                cancellationToken);

        if (empresaId is null)
            return NotFound("Barbearia não encontrada ou indisponível.");

        var resultado = await _emitirAutorizacao.EmitirAsync(
            empresaId.Value,
            request.DesafioId,
            request.Codigo,
            cancellationToken);

        if (resultado.Emitida)
            return Ok(resultado);

        if (resultado.Status == "AutorizacaoJaEmitida")
            return Conflict(resultado);

        return BadRequest(resultado);
    }


    [HttpPost("{slug}/cadastro")]
    [AllowAnonymous]
    [ProducesResponseType(
        typeof(CadastrarClientePublicoResultadoDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CadastrarClientePublicoResultadoDto>>
        CadastrarCliente(
            string slug,
            [FromBody] CadastrarClientePublicoRequest request,
            CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return BadRequest("Slug da barbearia não informado.");

        if (request.ServicoId == Guid.Empty)
            return BadRequest("Serviço não informado.");

        if (request.ProfissionalId == Guid.Empty)
            return BadRequest("Profissional não informado.");

        if (request.DataHoraInicio <= DateTimeOffset.UtcNow)
            return BadRequest("O horário do agendamento deve ser futuro.");

        var command = new CadastrarClientePublicoCommand(
            slug,
            request.NomeCompleto,
            request.Telefone,
            request.Cpf,
            request.Email,
            request.TokenAutorizacaoPublica,
            request.ServicoId,
            request.ProfissionalId,
            request.DataHoraInicio);

        var resultado = await _dispatcher.Command<
            CadastrarClientePublicoCommand,
            CadastrarClientePublicoResultadoDto>(
                command,
                cancellationToken);

        return Ok(resultado);
    }


    [HttpPost("{slug}/agendamentos")]
    [AllowAnonymous]
    [ProducesResponseType(
        typeof(CriarAgendamentoDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CriarAgendamentoDto>>
        CriarAgendamentoPublico(
            string slug,
            [FromBody] CriarAgendamentoPublicoRequest request,
            CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return BadRequest("Slug da barbearia não informado.");

        if (string.IsNullOrWhiteSpace(
            request.TokenAutorizacaoAgendamento))
        {
            return BadRequest("Autorização de agendamento obrigatória.");
        }

        var command = new CriarAgendamentoPublicoCommand(
            slug,
            request.TokenAutorizacaoAgendamento,
            request.Observacoes);

        var resultado = await _dispatcher.Command<
            CriarAgendamentoPublicoCommand,
            CriarAgendamentoDto>(
                command,
                cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            resultado);
    }


}