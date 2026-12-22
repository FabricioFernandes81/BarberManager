using Domain.Entities.Common;

namespace Application.Interfaces.Notificacoes;

public interface IRepositorioOutboxOperacional
{
    Task<OutboxOperacionalMessage?> ObterPorIdAsync(
        Guid outboxEventId,
        CancellationToken cancellationToken);
}