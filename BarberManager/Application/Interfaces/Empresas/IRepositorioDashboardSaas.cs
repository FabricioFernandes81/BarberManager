
using Application.Saas.Dashboard.DTOs;

namespace Application.Interfaces.Empresas
{
    public interface IRepositorioDashboardSaas
    {
        Task<DashboardResumoDto> ObterResumoAsync(
            CancellationToken cancellationToken = default);


        Task<DashboardHistoricoDto> ObterHistoricoAsync(
            int quantidadeMeses,
            CancellationToken cancellationToken = default);

    }
}
