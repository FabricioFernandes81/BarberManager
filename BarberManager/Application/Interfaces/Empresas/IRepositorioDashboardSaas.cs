
using Application.Saas.Dashboard.DTOs;

namespace Application.Interfaces.Empresas
{
    public interface IRepositorioDashboardSaas
    {
        Task<DashboardResumoDto> ObterResumoAsync(
            CancellationToken cancellationToken = default);
    }
}
