using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Common.Pagination;
using Application.Interfaces;
using Application.Interfaces.Empresas;
using Application.Saas.Assinaturas.DTOs;
using Application.Saas.Assinaturas.Queries;

namespace Application.Saas.Assinaturas.Queries.Handlers
{
    public class GetFaturasAssinaturaHandler :
        IQueryHandler<
            GetFaturasAssinaturaQuery,
            PagedResponse<List<GetFaturaAssinaturaDto>>?>
    {
        private readonly IRepositorioFatura _repositorio;
        private readonly IUrlService _urlService;

        public GetFaturasAssinaturaHandler(
            IRepositorioFatura repositorio,
            IUrlService urlService)
        {
            _repositorio = repositorio;
            _urlService = urlService;
        }

        public async Task<
            PagedResponse<List<GetFaturaAssinaturaDto>>?>
            Handle(
                GetFaturasAssinaturaQuery query,
                CancellationToken cancellationToken)
        {
            if (query.AssinaturaId == Guid.Empty)
            {
                throw new CustomValidationException(
                    new[]
                    {
                        "O identificador da assinatura é obrigatório."
                    });
            }

            var assinatura = await _repositorio.ObterAssinaturaAsync(
                query.AssinaturaId,
                cancellationToken);

            if (assinatura is null)
                return null;

            var filtro = new PaginationFilter(
                query.PageNumber,
                query.PageSize);

            var (faturas, totalRecords) =
                await _repositorio.ListarPorAssinaturaAsync(
                    query.AssinaturaId,
                    filtro.PageNumber,
                    filtro.PageSize,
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