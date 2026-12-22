
using Domain.Entities.Notificacoes;

namespace Application.Interfaces.Notificacoes;

public interface IRepositorioAutorizacaoCadastroClientePublico
{
    Task AdicionarAsync(
        AutorizacaoCadastroClientePublico autorizacao,
        CancellationToken cancellationToken);

    Task<AutorizacaoCadastroClientePublico?>
        ConsumirSeValidaAsync(
            Guid empresaId,
            string telefoneE164,
            string tokenHash,
            DateTime agoraUtc,
            CancellationToken cancellationToken);
}
