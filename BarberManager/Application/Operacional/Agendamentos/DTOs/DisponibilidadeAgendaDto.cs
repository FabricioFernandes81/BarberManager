namespace Application.Operacional.Agendamentos.DTOs;

public sealed record DisponibilidadeAgendaDto(
    Guid ProfissionalId,
    IReadOnlyCollection<Guid> ServicoIds,
    DateOnly Data,
    IReadOnlyCollection<HorarioDisponivelDto> Horarios);