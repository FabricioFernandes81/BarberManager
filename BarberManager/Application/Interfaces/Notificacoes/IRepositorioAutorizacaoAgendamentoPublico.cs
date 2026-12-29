
using Domain.Entities.Notificacoes;

namespace Application.Interfaces.Notificacoes;

public interface IRepositorioAutorizacaoAgendamentoPublico
{
    Task AdicionarAsync(
        AutorizacaoAgendamentoPublico autorizacao,
        CancellationToken cancellationToken);

    Task<AutorizacaoAgendamentoPublico?>
        ConsumirSeValidaAsync(
            Guid empresaId,
            string tokenHash,
            DateTime agoraUtc,
            CancellationToken cancellationToken);
}
