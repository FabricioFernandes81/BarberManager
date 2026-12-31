using Application.Operacional.Agendamentos.DTOs;

namespace Application.Operacional.Dashboard.DTOs;

public sealed record DashboardOperacionalDto(
    DateOnly DataReferencia,
    ResumoAgendamentosDto Agendamentos,
    IReadOnlyCollection<AgendamentoListaDto> ProximosAtendimentos
);