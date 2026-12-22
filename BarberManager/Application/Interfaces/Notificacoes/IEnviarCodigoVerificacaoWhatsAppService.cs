using Application.Operacional.Notificacoes.DTOs;

namespace Application.Interfaces.Notificacoes;

public interface IEnviarCodigoVerificacaoWhatsAppService
{
    Task<EnviarCodigoVerificacaoWhatsAppResultadoDto> EnviarAsync(
        Guid outboxEventId,
        CancellationToken cancellationToken);
}