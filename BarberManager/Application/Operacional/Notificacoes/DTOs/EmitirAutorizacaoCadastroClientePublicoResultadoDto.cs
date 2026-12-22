namespace Application.Operacional.Notificacoes.DTOs;

public sealed record EmitirAutorizacaoCadastroClientePublicoResultadoDto(
    bool Emitida,
    string Status,
    string? Token,
    DateTime? ExpiraEmUtc);