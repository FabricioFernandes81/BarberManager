
using Application.Common.Middlewares.Handler;
using Application.Interfaces.Empresas;
using Application.Saas.Dashboard.DTOs;
using Application.Saas.Dashboard.Queries;

namespace Application.Saas.Dashboard.Queries.Handlers
{
    public class ObterDashboardResumoHandler
        : IQueryHandler<ObterDashboardResumoQuery, DashboardResumoDto>
    {
        private readonly IRepositorioDashboardSaas _repositorio;

        public ObterDashboardResumoHandler(
            IRepositorioDashboardSaas repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<DashboardResumoDto> Handle(
            ObterDashboardResumoQuery query,
            CancellationToken cancellationToken)
        {
            return await _repositorio.ObterResumoAsync(
                cancellationToken);
        }
    }
}
