using Application.Operacional.Notificacoes.DTOs;

namespace Application.Interfaces.Notificacoes;

public interface IIniciarVerificacaoWhatsAppService
{
    Task<IniciarVerificacaoWhatsAppResultadoDto> IniciarAsync(
        Guid empresaId,
        string telefoneE164,
        CancellationToken cancellationToken);
}