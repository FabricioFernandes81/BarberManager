namespace Application.Operacional.Agendamentos.Queries;

public sealed record CriarAgendamentoDto(
    Guid Id,
    Guid ClienteId,
    Guid ProfissionalId,
    IReadOnlyCollection<Guid> ServicoIds,
    DateTimeOffset DataHoraInicio,
    DateTimeOffset DataHoraFim,
    string? Observacoes,
    decimal ValorTotal,
    string Status);