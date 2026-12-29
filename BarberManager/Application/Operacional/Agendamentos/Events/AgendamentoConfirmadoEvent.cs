
namespace Application.Operacional.Agendamentos.Events;

public sealed record AgendamentoConfirmadoEvent(
    Guid EventId,
    Guid EmpresaId,
    Guid AgendamentoId,
    Guid ClienteId,
    string ClienteNome,
    string? TelefoneCliente,
    string ProfissionalNome,
    string ServicoNome,
    DateTimeOffset DataHoraInicio,
    DateTimeOffset DataHoraFim,
    decimal ValorTotal,
    bool Notificavel,
    string? MotivoNaoEnvio
);
