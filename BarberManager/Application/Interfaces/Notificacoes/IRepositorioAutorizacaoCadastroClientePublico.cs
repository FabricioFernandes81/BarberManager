using Domain.Entities.Notificacoes;

namespace Application.Interfaces.Notificacoes;

public interface IRepositorioAutorizacaoCadastroClientePublico
{
    Task AdicionarAsync(
        AutorizacaoCadastroClientePublico autorizacao,
        CancellationToken cancellationToken);

    Task<AutorizacaoCadastroClientePublico?> ObterValidaAsync(
        Guid empresaId,
        string telefoneE164,
        string tokenHash,
        CancellationToken cancellationToken);

    Task<bool> ConsumirAsync(
        Guid autorizacaoId,
        CancellationToken cancellationToken);
}