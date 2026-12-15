using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Common.Pagination;
using Application.Interfaces;
using Application.Saas.Roles.DTOs;

namespace Application.Saas.Roles.Queries.Handlers
{
    public class ListarRolesSaasHandler :
        IQueryHandler<
            ListarRolesSaasQuery,
            PagedResponse<List<RoleSaasListaDto>>>
    {
        private readonly IRepositorioRoleSaas _repositorio;
        private readonly IUrlService _urlService;

        public ListarRolesSaasHandler(
            IRepositorioRoleSaas repositorio,
            IUrlService urlService)
        {
            _repositorio = repositorio;
            _urlService = urlService;
        }

        public async Task<
            PagedResponse<List<RoleSaasListaDto>>> Handle(
                ListarRolesSaasQuery query,
                CancellationToken cancellationToken)
        {
            if (query.PageNumber < 1)
            {
                throw new CustomValidationException(
                    new[]
                    {
                        "A página deve ser maior que zero."
                    });
            }

            if (query.PageSize < 1 || query.PageSize > 50)
            {
                throw new CustomValidationException(
                    new[]
                    {
                        "A quantidade por página deve estar entre 1 e 50."
                    });
            }

            var filtro = new PaginationFilter(
                query.PageNumber,
                query.PageSize);

            var (roles, totalRecords) =
                await _repositorio.ListarAsync(
                    filtro.PageNumber,
                    filtro.PageSize,
                    query.SearchTerm,
                    cancellationToken);

            return PaginationHelper.CreatePagedReponse(
                roles,
                filtro,
                totalRecords,
                _urlService,
                query.Route ?? string.Empty);
        }
    }
}