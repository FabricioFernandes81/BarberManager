namespace Application.Interfaces.Notificacoes;

public interface IEnviarOtpInstitucionalService
{
    Task<EnviarOtpInstitucionalResultadoDto> EnviarAsync(
        Guid outboxEventId,
        CancellationToken cancellationToken);
}

public sealed record EnviarOtpInstitucionalResultadoDto(
    bool Enviado,
    bool JaProcessado,
    bool Indeterminado,
    string? ProviderMessageId,
    string? Mensagem);