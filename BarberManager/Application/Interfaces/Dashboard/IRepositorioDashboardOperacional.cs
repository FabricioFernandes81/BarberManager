using Application.Operacional.Dashboard.DTOs;

namespace Application.Interfaces.Dashboard;

public interface IRepositorioDashboardOperacional
{
    Task<DashboardOperacionalDto> ObterResumoAsync(
        Guid empresaId,
        Guid? profissionalId,
        DateTimeOffset inicioDia,
        DateTimeOffset fimDia,
        DateTimeOffset agora,
        CancellationToken cancellationToken);
}