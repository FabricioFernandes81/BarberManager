using Application.Common.Middlewares.Handler;
using Application.Interfaces.Empresas;
using Application.Saas.Modulos.DTOs;
using Application.Saas.Modulos.Queries;
using Microsoft.Extensions.Logging;

namespace Application.Saas.Modulos.Queries.Handlers
{
    public class ListarModulosAtivosHandler
        : IQueryHandler<
            ListarModulosAtivosQuery,
            List<ModuloDisponivelDto>>
    {
        private readonly IRepositorioModulo _repositorio;
        private readonly ILogger<ListarModulosAtivosHandler> _logger;

        public ListarModulosAtivosHandler(
            IRepositorioModulo repositorio,
            ILogger<ListarModulosAtivosHandler> logger)
        {
            _repositorio = repositorio;
            _logger = logger;
        }

        public async Task<List<ModuloDisponivelDto>> Handle(
            ListarModulosAtivosQuery query,
            CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Consultando catálogo de módulos ativos.");

            return await _repositorio.ListarAtivosAsync(
                cancellationToken);
        }
    }
}