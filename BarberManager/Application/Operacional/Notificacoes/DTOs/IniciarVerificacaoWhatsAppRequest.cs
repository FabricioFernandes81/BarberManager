namespace Application.Operacional.Notificacoes.DTOs;

public sealed record IniciarVerificacaoWhatsAppRequest(
    string TelefoneE164);