namespace Application.Saas.Notificacoes.DTOs;

public sealed record EnviarOtpInstitucionalRequest(
    Guid OutboxEventId);