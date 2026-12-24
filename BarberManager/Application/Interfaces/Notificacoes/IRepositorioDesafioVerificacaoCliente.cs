
using Domain.Entities.Common.Enuns;
using Domain.Entities.Notificacoes;

namespace Application.Interfaces.Notificacoes;

public interface IRepositorioDesafioVerificacaoCliente
{
    Task<DesafioVerificacaoCliente?>
        ObterPorIdAsync(
            Guid desafioId,
            FinalidadeDesafioVerificacaoWhatsApp finalidade,
            CancellationToken cancellationToken);

    Task<DesafioVerificacaoCliente?>
        ObterUltimoPorTelefoneAsync(
            string telefoneE164,
            FinalidadeDesafioVerificacaoWhatsApp finalidade,
            CancellationToken cancellationToken);

    Task<IReadOnlyList<DesafioVerificacaoCliente>>
        ObterPendentesPorTelefoneAsync(
            string telefoneE164,
            FinalidadeDesafioVerificacaoWhatsApp finalidade,
            CancellationToken cancellationToken);

    Task AdicionarAsync(
        DesafioVerificacaoCliente desafio,
        CancellationToken cancellationToken);

    Task<DesafioVerificacaoCliente?>
        ObterParaConfirmacaoAsync(
            Guid desafioId,
            FinalidadeDesafioVerificacaoWhatsApp finalidade,
            CancellationToken cancellationToken);

    Task<bool> ExisteConfirmacaoConfirmadaAsync(
        string telefoneE164,
        FinalidadeDesafioVerificacaoWhatsApp finalidade,
        CancellationToken cancellationToken);
}
