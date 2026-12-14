using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Common.Pagination;
using Application.Interfaces;
using Application.Interfaces.Empresas;
using Application.Saas.Usuarios.DTOs;

namespace Application.Saas.Usuarios.Queries.Handlers
{
    public class ListarUsuariosSaasHandler :
        IQueryHandler<
            ListarUsuariosSaasQuery,
            PagedResponse<List<UsuarioSaasListaDto>>>
    {
        private readonly IRepositorioUsuarioSaas _repositorio;
        private readonly IUrlService _urlService;

        public ListarUsuariosSaasHandler(
            IRepositorioUsuarioSaas repositorio,
            IUrlService urlService)
        {
            _repositorio = repositorio;
            _urlService = urlService;
        }

        public async Task<
            PagedResponse<List<UsuarioSaasListaDto>>> Handle(
                ListarUsuariosSaasQuery query,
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
                    new[] {
                        "A quantidade por página deve estar entre 1 e 50."
                    });
            }

            var filtro = new PaginationFilter(
                query.PageNumber,
                query.PageSize);

            var (usuarios, totalRecords) =
                await _repositorio.ListarAsync(
                    filtro.PageNumber,
                    filtro.PageSize,
                    query.SearchTerm,
                    cancellationToken);

            return PaginationHelper.CreatePagedReponse(
                usuarios,
                filtro,
                totalRecords,
                _urlService,
                query.Route ?? string.Empty);
        }
    }
}