namespace Application.Operacional.Notificacoes.DTOs;

public sealed record EnviarCodigoVerificacaoWhatsAppResultadoDto(
    bool Enviado,
    bool Ignorado,
    string? Motivo,
    string? ProviderMessageId,
    string? Status);