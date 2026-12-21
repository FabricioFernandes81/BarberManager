namespace Application.Operacional.Notificacoes.Events;

public sealed record CodigoVerificacaoWhatsAppEvent(
    Guid DesafioId);