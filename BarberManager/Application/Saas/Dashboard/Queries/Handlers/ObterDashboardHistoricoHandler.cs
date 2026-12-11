
using Application.Common.Middlewares.Handler;
using Application.Interfaces.Empresas;
using Application.Saas.Dashboard.DTOs;

namespace Application.Saas.Dashboard.Queries.Handlers
{
    public class ObterDashboardHistoricoHandler
        : IQueryHandler<
            ObterDashboardHistoricoQuery,
            DashboardHistoricoDto>
    {
        private readonly IRepositorioDashboardSaas _repositorio;

        public ObterDashboardHistoricoHandler(
            IRepositorioDashboardSaas repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<DashboardHistoricoDto> Handle(
            ObterDashboardHistoricoQuery query,
            CancellationToken cancellationToken)
        {
            if (query.Meses < 1 || query.Meses > 24)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(query.Meses),
                    "A quantidade de meses deve estar entre 1 e 24.");
            }

            return await _repositorio.ObterHistoricoAsync(
                query.Meses,
                cancellationToken);
        }
    }
}
