
using Domain.Enums.AuthUsers;

namespace Application.Interfaces
{
    public interface IResolvedorPermissoes
    {
        Task<IReadOnlyList<string>> ObterCodigosAsync(
            Guid usuarioId,
            ContextoRole contexto,
            CancellationToken cancellationToken = default);
    }
}
