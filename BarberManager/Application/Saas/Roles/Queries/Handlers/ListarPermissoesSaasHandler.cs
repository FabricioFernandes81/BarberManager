using Application.Common.Middlewares.Handler;
using Application.Interfaces;
using Application.Saas.Roles.DTOs;

namespace Application.Saas.Roles.Queries.Handlers
{
    public class ListarPermissoesSaasHandler :
        IQueryHandler<
            ListarPermissoesSaasQuery,
            List<PermissaoSaasDto>>
    {
        private readonly IRepositorioRoleSaas _repositorio;

        public ListarPermissoesSaasHandler(
            IRepositorioRoleSaas repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<List<PermissaoSaasDto>> Handle(
            ListarPermissoesSaasQuery query,
            CancellationToken cancellationToken)
        {
            return await _repositorio.ListarPermissoesAsync(
                cancellationToken);
        }
    }
}