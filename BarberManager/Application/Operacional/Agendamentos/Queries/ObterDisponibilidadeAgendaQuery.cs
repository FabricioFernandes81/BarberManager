namespace Application.Operacional.Agendamentos.Queries;

public sealed record ObterDisponibilidadeAgendaQuery(
    Guid ProfissionalId,
    IReadOnlyCollection<Guid> ServicoIds,
    DateOnly Data);