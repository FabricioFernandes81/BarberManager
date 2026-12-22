namespace Application.Operacional.Notificacoes.DTOs;

public sealed record EnviarCodigoVerificacaoWhatsAppRequest(
    Guid OutboxEventId);