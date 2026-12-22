using Domain.Entities.Notificacoes;

namespace Application.Interfaces.Notificacoes;

public interface IRepositorioDesafioVerificacaoWhatsApp
{
    Task<DesafioVerificacaoWhatsApp?> ObterPorIdEEmpresaAsync(
        Guid desafioId,
        Guid empresaId,
        CancellationToken cancellationToken);

    Task<DesafioVerificacaoWhatsApp?> ObterUltimoPorTelefoneAsync(
        Guid empresaId,
        string telefoneE164,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<DesafioVerificacaoWhatsApp>>
        ObterPendentesPorTelefoneAsync(
            Guid empresaId,
            string telefoneE164,
            CancellationToken cancellationToken);

    Task AdicionarAsync(
        DesafioVerificacaoWhatsApp desafio,
        CancellationToken cancellationToken);

    Task<DesafioVerificacaoWhatsApp?>
    ObterParaConfirmacaoAsync(
        Guid desafioId,
        Guid empresaId,
        CancellationToken cancellationToken);

    Task<bool> ExisteConfirmacaoConfirmadaAsync(
    Guid empresaId,
    string telefoneE164,
    CancellationToken cancellationToken);
}