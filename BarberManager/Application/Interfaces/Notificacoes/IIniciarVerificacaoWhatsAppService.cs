using Application.Operacional.Notificacoes.DTOs;
using Domain.Entities.Common.Enuns;

namespace Application.Interfaces.Notificacoes;

public interface IIniciarVerificacaoWhatsAppService
{
    Task<IniciarVerificacaoWhatsAppResultadoDto> IniciarAsync(
        Guid empresaId,
        string telefoneE164,
        CancellationToken cancellationToken,
        FinalidadeDesafioVerificacaoWhatsApp finalidade =
            FinalidadeDesafioVerificacaoWhatsApp.ConfiguracaoWhatsApp);
}