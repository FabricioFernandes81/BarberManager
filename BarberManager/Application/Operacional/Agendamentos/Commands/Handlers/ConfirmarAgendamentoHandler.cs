
using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Common.Security;
using Application.Common.Tenancy;
using Application.Interfaces.Agendamentos;
using Application.Interfaces.Clientes;
using Application.Interfaces.Financeiro;
using Application.Operacional.Agendamentos.DTOs;
using Application.Operacional.Agendamentos.Events;
using Domain.Entities.Common.Enuns;

namespace Application.Operacional.Agendamentos.Commands.Handlers;

public class ConfirmarAgendamentoHandler
    : ICommandHandler<ConfirmarAgendamentoCommand, ConfirmarAgendamentoDto>
{
    private readonly IRepositorioGerenciarAgendamento _repositorio;
    private readonly ITenantContext _tenantContext;
    private readonly IUsuarioLogado _usuarioLogado;
    private readonly IConsultaUsuarioIdentity _consultaUsuarioIdentity;
    private readonly IOutboxOperacionalWriter _outboxWriter;
    private readonly IAutorizadorAgendamentoService _autorizador;


    public ConfirmarAgendamentoHandler(
        IRepositorioGerenciarAgendamento repositorio,
        ITenantContext tenantContext,
        IUsuarioLogado usuarioLogado,
        IConsultaUsuarioIdentity consultaUsuarioIdentity,
        IOutboxOperacionalWriter outboxWriter, IAutorizadorAgendamentoService autorizador)
    {
        _repositorio = repositorio;
        _tenantContext = tenantContext;
        _usuarioLogado = usuarioLogado;
        _consultaUsuarioIdentity = consultaUsuarioIdentity;
        _outboxWriter = outboxWriter;
        _autorizador = autorizador;
    }

    public async Task<ConfirmarAgendamentoDto> Handle(
        ConfirmarAgendamentoCommand command,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsAvailable ||
            _tenantContext.EmpresaId == Guid.Empty)
        {
            throw Validacao(
                "Não foi possível identificar a empresa.");
        }

        if (!_usuarioLogado.IsAuthenticated)
        {
            throw Validacao("Usuário não autenticado.");
        }

        if (command.AgendamentoId == Guid.Empty)
        {
            throw Validacao(
                "O identificador do agendamento é obrigatório.");
        }

        var empresaId = _tenantContext.EmpresaId;

        var agendamento =
            await _repositorio.ObterParaAtualizacaoAsync(
                empresaId,
                command.AgendamentoId,
                cancellationToken);

        if (agendamento is null)
        {
            throw Validacao(
                "Agendamento não encontrado para a empresa informada.");
        }

        // Validar autorização antes de qualquer alteração.
        await _autorizador.ValidarAcessoAsync(
            agendamento,
            cancellationToken);

        if (agendamento.Status != StatusAgendamento.Pendente)
        {
            throw Validacao(
                $"Não é possível confirmar um agendamento com status " +
                $"'{agendamento.Status}'. Somente agendamentos pendentes " +
                "podem ser confirmados.");
        }

        // 1. Alterar o status.
        agendamento.Status = StatusAgendamento.Confirmado;
        agendamento.DataAtualizacao = DateTime.UtcNow;

        // 2. Recuperar o contato do cliente no Identity.
        var contato = await _consultaUsuarioIdentity.ObterContatoAsync(
            agendamento.Cliente.UsuarioId,
            cancellationToken);

        var telefone = string.IsNullOrWhiteSpace(contato?.Telefone)
            ? null
            : contato.Telefone.Trim();

        var clienteNome = string.Join(
            " ",
            new[]
            {
                agendamento.Cliente.Nome,
                agendamento.Cliente.Sobrenome
            }.Where(x => !string.IsNullOrWhiteSpace(x)));

        var profissionalNome = string.Join(
            " ",
            new[]
            {
                agendamento.Profissional.Nome,
                agendamento.Profissional.Sobrenome
            }.Where(x => !string.IsNullOrWhiteSpace(x)));

        var servicoNome = string.Join(
            " + ",
            agendamento.Servicos
                .OrderBy(x => x.Ordem)
                .Select(x => x.NomeServico)
                .Where(x => !string.IsNullOrWhiteSpace(x)));

        var motivoNaoEnvio = telefone is null
            ? "Telefone não cadastrado no Identity."
            : null;

        // 3. Criar evento de confirmação.
        var evento = new AgendamentoConfirmadoEvent(
            EventId: Guid.NewGuid(),
            EmpresaId: empresaId,
            AgendamentoId: agendamento.Id,
            ClienteId: agendamento.ClienteId,
            ClienteNome: clienteNome,
            TelefoneCliente: telefone,
            ProfissionalNome: profissionalNome,
            ServicoNome: servicoNome,
            DataHoraInicio: agendamento.DataHoraInicio,
            DataHoraFim: agendamento.DataHoraFim,
            ValorTotal: agendamento.ValorTotal,
            Notificavel: telefone is not null,
            MotivoNaoEnvio: motivoNaoEnvio
        );

        // 4. Registrar o evento na mesma transação operacional.
        await _outboxWriter.AdicionarAsync(
            empresaId,
            agendamento.Id,
            "AgendamentoConfirmado",
            "NotificacaoWhatsApp",
            evento,
            cancellationToken);

        // 5. Retornar resultado.
        // O TransactionMiddleware fará o commit do agendamento
        // e da mensagem da Outbox.

        return new ConfirmarAgendamentoDto(
            agendamento.Id,
            agendamento.Status,
            agendamento.DataHoraInicio,
            agendamento.DataHoraFim);
    }

    private static CustomValidationException Validacao(
        string mensagem)
    {
        return new CustomValidationException(
            new[] { mensagem });
    }
}
