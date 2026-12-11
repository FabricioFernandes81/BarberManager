
using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Common.Pagination;
using Application.Interfaces;
using Application.Interfaces.Empresas;
using Application.Saas.Assinaturas.DTOs;
using Application.Saas.Assinaturas.Queries;

namespace Application.Saas.Assinaturas.Queries.Handlers
{
    public class GetFaturasGlobalHandler :
        IQueryHandler<
            GetFaturasGlobalQuery,
            PagedResponse<List<GetFaturaGlobalDto>>>
    {
        private readonly IRepositorioFatura _repositorio;
        private readonly IUrlService _urlService;

        public GetFaturasGlobalHandler(
            IRepositorioFatura repositorio,
            IUrlService urlService)
        {
            _repositorio = repositorio;
            _urlService = urlService;
        }

        public async Task<
            PagedResponse<List<GetFaturaGlobalDto>>> Handle(
                GetFaturasGlobalQuery query,
                CancellationToken cancellationToken)
        {
            if (query.PageNumber < 1)
            {
                throw new CustomValidationException(
                    new[] { "A página deve ser maior que zero." });
            }

            if (query.PageSize < 1 || query.PageSize > 50)
            {
                throw new CustomValidationException(
                    new[] { "A quantidade por página deve estar entre 1 e 50." });
            }

            var filtro = new PaginationFilter(
                query.PageNumber,
                query.PageSize);

            var (faturas, totalRecords) =
                await _repositorio.ListarGlobalAsync(
                    filtro.PageNumber,
                    filtro.PageSize,
                    query.SearchTerm,
                    query.Status,
                    cancellationToken);

            return PaginationHelper.CreatePagedReponse(
                faturas,
                filtro,
                totalRecords,
                _urlService,
                query.Route ?? string.Empty);
        }
    }
}
