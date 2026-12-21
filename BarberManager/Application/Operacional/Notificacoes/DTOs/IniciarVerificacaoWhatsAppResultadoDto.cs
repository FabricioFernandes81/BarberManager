namespace Application.Operacional.Notificacoes.DTOs;

public sealed record IniciarVerificacaoWhatsAppResultadoDto(
    Guid DesafioId,
    DateTime ExpiraEmUtc,
    DateTime ProximoReenvioEmUtc);