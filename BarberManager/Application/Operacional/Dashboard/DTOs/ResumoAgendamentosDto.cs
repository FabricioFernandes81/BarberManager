namespace Application.Operacional.Dashboard.DTOs;

public sealed record ResumoAgendamentosDto(
    int Total,
    int Pendentes,
    int Confirmados,
    int EmAtendimento,
    int Concluidos,
    int Cancelados,
    int NaoCompareceu
);