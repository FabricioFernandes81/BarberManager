
using System.Security.Cryptography;
using System.Text;
using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Interfaces.Agendamentos;
using Application.Interfaces.Empresas;
using Application.Interfaces.Notificacoes;
using Application.Operacional.Agendamentos.Commands;
using Application.Operacional.Agendamentos.Queries;
using Application.Publico.Agendamentos.Commands;

namespace Application.Publico.Agendamentos.Commands.Handlers;

public sealed class CriarAgendamentoPublicoHandler
    : ICommandHandler<CriarAgendamentoPublicoCommand, CriarAgendamentoDto>
{
    private readonly IRepositorioBarbeariaPublica _repositorioBarbearia;
    private readonly IRepositorioAutorizacaoAgendamentoPublico
        _repositorioAutorizacao;
    private readonly ICriarAgendamentoService _criarAgendamentoService;

    public CriarAgendamentoPublicoHandler(
        IRepositorioBarbeariaPublica repositorioBarbearia,
        IRepositorioAutorizacaoAgendamentoPublico repositorioAutorizacao,
        ICriarAgendamentoService criarAgendamentoService)
    {
        _repositorioBarbearia = repositorioBarbearia;
        _repositorioAutorizacao = repositorioAutorizacao;
        _criarAgendamentoService = criarAgendamentoService;
    }

    public async Task<CriarAgendamentoDto> Handle(
        CriarAgendamentoPublicoCommand command,
        CancellationToken cancellationToken)
    {
        // 1. Validar os dados de entrada.

        if (string.IsNullOrWhiteSpace(command.Slug))
            throw Erro("Barbearia não informada.");

        if (string.IsNullOrWhiteSpace(
            command.TokenAutorizacaoAgendamento))
        {
            throw Erro("Autorização de agendamento não informada.");
        }

        if (command.TokenAutorizacaoAgendamento.Length > 128)
            throw Erro("Token de autorização inválido.");

        // 2. Resolver a empresa pelo slug.

        var empresaId =
            await _repositorioBarbearia.ObterEmpresaIdAtivaPorSlugAsync(
                command.Slug.Trim(),
                cancellationToken);

        if (empresaId is null || empresaId == Guid.Empty)
            throw Erro("Barbearia não encontrada ou indisponível.");

        // 3. Calcular o hash do token recebido.

        var tokenHash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(
                    command.TokenAutorizacaoAgendamento.Trim())));

        // 4. Consumir a autorização dentro da transação operacional.

        var agoraUtc = DateTime.UtcNow;

        var autorizacao =
            await _repositorioAutorizacao.ConsumirSeValidaAsync(
                empresaId.Value,
                tokenHash,
                agoraUtc,
                cancellationToken);

        if (autorizacao is null)
        {
            throw Erro(
                "Autorização inválida, expirada ou já utilizada. " +
                "Realize novamente a etapa de confirmação.");
        }

        // 5. Montar o comando operacional exclusivamente
        // com os dados recuperados da autorização.


        var criarAgendamentoCommand = new CriarAgendamentoCommand(
            ClienteId: autorizacao.ClienteId,
            ProfissionalId: autorizacao.ProfissionalId,
            ServicoIds: new[] { autorizacao.ServicoId },
            DataHoraInicio: autorizacao.DataHoraInicio,
            Observacoes: command.Observacoes);


        // 6. Executar as regras operacionais existentes.

        // O serviço valida novamente:
        // - Cliente e vínculo com a empresa;
        // - Profissional e serviço;
        // - Vínculo profissional/serviço;
        // - Funcionamento e jornada;
        // - Feriados e bloqueios;
        // - Conflitos com outros agendamentos;
        // - Criação do lembrete na Outbox.

        return await _criarAgendamentoService.CriarAsync(
            empresaId.Value,
            criarAgendamentoCommand,
            cancellationToken);
    }

    private static CustomValidationException Erro(string mensagem)
        => new(new[] { mensagem });
}
