namespace Application.Operacional.Notificacoes.DTOs;

public sealed record ConfirmarVerificacaoWhatsAppResultadoDto(
    bool Confirmado,
    string Status,
    int TentativasRestantes,
    DateTime? BloqueadoAteUtc);