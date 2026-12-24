namespace Application.Saas.Notificacoes.DTOs;

public sealed record ConfirmarVerificacaoClienteResultadoDto(
    bool Confirmado,
    string Status,
    int TentativasRestantes,
    DateTime? BloqueadoAteUtc);