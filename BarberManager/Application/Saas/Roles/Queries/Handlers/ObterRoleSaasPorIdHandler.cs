using Application.Common.Middlewares.Handler;
using Application.Interfaces;
using Application.Saas.Roles.DTOs;

namespace Application.Saas.Roles.Queries.Handlers
{
    public class ObterRoleSaasPorIdHandler :
        IQueryHandler<
            ObterRoleSaasPorIdQuery,
            RoleSaasDetalheDto?>
    {
        private readonly IRepositorioRoleSaas _repositorio;

        public ObterRoleSaasPorIdHandler(
            IRepositorioRoleSaas repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<RoleSaasDetalheDto?> Handle(
            ObterRoleSaasPorIdQuery query,
            CancellationToken cancellationToken)
        {
            if (query.RoleId == Guid.Empty)
                return null;

            return await _repositorio.ObterPorIdAsync(
                query.RoleId,
                cancellationToken);
        }
    }
}