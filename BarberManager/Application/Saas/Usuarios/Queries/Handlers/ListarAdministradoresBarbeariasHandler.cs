using Application.Common.Middlewares.Handler;
using Application.Common.Pagination;
using Application.Interfaces;
using Application.Saas.Usuarios.DTOs;
using Application.Saas.Usuarios.Queries;
using Microsoft.Extensions.Logging;

namespace Application.Saas.Usuarios.Queries.Handlers
{
    public class ListarAdministradoresBarbeariasHandler
        : IQueryHandler<
            ListarAdministradoresBarbeariasQuery,
            PagedResponse<List<UsuarioAdministradorBarberListaDto>>>
    {
        private readonly IRepositorioAdministradoresBarbearias _repositorio;
        private readonly IUrlService _urlService;
        private readonly ILogger<ListarAdministradoresBarbeariasHandler> _logger;

        public ListarAdministradoresBarbeariasHandler(
            IRepositorioAdministradoresBarbearias repositorio,
            IUrlService urlService,
            ILogger<ListarAdministradoresBarbeariasHandler> logger)
        {
            _repositorio = repositorio;
            _urlService = urlService;
            _logger = logger;
        }

        public async Task<PagedResponse<List<UsuarioAdministradorBarberListaDto>>> Handle(
            ListarAdministradoresBarbeariasQuery query,
            CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Iniciando listagem de administradores das barbearias.");

            var validFilter = new PaginationFilter(
                query.PageNumber,
                query.PageSize);

            var (usuarios, totalRegistros) =
                await _repositorio.ListarAsync(
                    validFilter.PageNumber,
                    validFilter.PageSize,
                    query.SearchTerm,
                    cancellationToken);

            var route = query.Route ?? string.Empty;

            return PaginationHelper.CreatePagedReponse(
                usuarios,
                validFilter,
                totalRegistros,
                _urlService,
                route);
        }
    }
}