
using Domain.Entities.Common;
using Domain.Entities.Notificacoes;

namespace Application.Interfaces.Notificacoes;

public interface IRepositorioEnvioOtpInstitucional
{
    Task<OutboxMessage?> ObterEventoParaProcessamentoAsync(
        Guid outboxEventId,
        CancellationToken cancellationToken);

    Task<DesafioVerificacaoCliente?> ObterDesafioParaEnvioAsync(
        Guid desafioId,
        CancellationToken cancellationToken);

    Task<EnvioOtpInstitucional?> ObterPorEventoAsync(
        Guid outboxEventId,
        CancellationToken cancellationToken);

    Task AdicionarReservaAsync(
        EnvioOtpInstitucional envio,
        CancellationToken cancellationToken);

    Task AtualizarResultadoAsync(
    Guid outboxEventId,
    StatusEnvioOtpInstitucional status,
    string? providerMessageId,
    string? erro,
    DateTime finalizadoEmUtc,
    CancellationToken cancellationToken);
}
