using Application.Operacional.Notificacoes.DTOs;
using Domain.Entities.Common.Enuns;

namespace Application.Interfaces.Notificacoes;

public interface IConfirmarVerificacaoWhatsAppService
{
    Task<ConfirmarVerificacaoWhatsAppResultadoDto> ConfirmarAsync(
        Guid empresaId,
        Guid desafioId,
        string codigo,
        CancellationToken cancellationToken,
        FinalidadeDesafioVerificacaoWhatsApp finalidade =
            FinalidadeDesafioVerificacaoWhatsApp.ConfiguracaoWhatsApp);
}