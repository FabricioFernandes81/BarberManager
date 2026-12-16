using Application.Saas.Roles.DTOs;

namespace Application.Interfaces
{
    public interface IRepositorioRoleSaas
    {
        Task<(
            List<RoleSaasListaDto> Roles,
            int TotalRecords)> ListarAsync(
                int pageNumber,
                int pageSize,
                string? searchTerm,
                CancellationToken cancellationToken = default);

        Task<List<PermissaoSaasDto>> ListarPermissoesAsync(
            CancellationToken cancellationToken = default);

        Task<RoleSaasDetalheDto?> ObterPorIdAsync(
    Guid roleId,
    CancellationToken cancellationToken = default);

        Task<bool> ExisteNomeAsync(
        string nome,
        CancellationToken cancellationToken = default);

        Task<List<Guid>> ObterIdsPermissoesSaasAsync(
            IReadOnlyCollection<Guid> permissaoIds,
            CancellationToken cancellationToken = default);

        Task<List<string>> ObterCodigosPermissoesSaasAsync(
    IReadOnlyCollection<Guid> permissaoIds,
    CancellationToken cancellationToken = default);

        Task AssociarPermissoesAsync(
            Guid roleId,
            IReadOnlyCollection<Guid> permissaoIds,
            CancellationToken cancellationToken = default);

        Task AtualizarPermissoesAsync(
    Guid roleId,
    IReadOnlyCollection<Guid> permissaoIds,
    CancellationToken cancellationToken = default);

        Task<bool> ExisteNomeAsync(
    string nome,
    Guid roleIdIgnorada,
    CancellationToken cancellationToken = default);

        Task<bool> ExisteUsuarioVinculadoAsync(
    Guid roleId,
    CancellationToken cancellationToken = default);

        Task<int> ContarPermissoesAsync(
    Guid roleId,
    CancellationToken cancellationToken = default);

        Task<List<Guid>> ObterIdsPermissoesRoleAsync(
    Guid roleId,
    CancellationToken cancellationToken = default);
    }
}