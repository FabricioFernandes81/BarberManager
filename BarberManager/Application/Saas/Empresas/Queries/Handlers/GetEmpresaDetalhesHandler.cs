using Application.Common.Middlewares.Handler;
using Application.Interfaces.Empresas;
using Application.Saas.Empresas.DTOs;
using Application.Saas.Empresas.Queries;

namespace Application.Saas.Empresas.Queries.Handlers
{
    public class GetEmpresaDetalhesHandler
        : IQueryHandler<GetEmpresaDetalhesQuery, GetEmpresaDetalhesDto?>
    {
        private readonly IRepositorioEmpresa _repositorio;

        public GetEmpresaDetalhesHandler(
            IRepositorioEmpresa repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<GetEmpresaDetalhesDto?> Handle(
            GetEmpresaDetalhesQuery query,
            CancellationToken cancellationToken)
        {
            if (query.EmpresaId == Guid.Empty)
                throw new ArgumentException("Identificador da empresa inválido.");

            return await _repositorio.ObterDetalhesAsync(
                query.EmpresaId,
                cancellationToken);
        }
    }
}