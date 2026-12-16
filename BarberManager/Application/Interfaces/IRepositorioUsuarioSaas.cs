using Application.Saas.Usuarios.DTOs;

namespace Application.Interfaces
{
    public interface IRepositorioUsuarioSaas
    {
        Task<(
            List<UsuarioSaasListaDto> Usuarios,
            int TotalRecords)> ListarAsync(
                int pageNumber,
                int pageSize,
                string? searchTerm,
                CancellationToken cancellationToken = default);

        Task<bool> EstaAtivoAsync(
       Guid usuarioId,
       CancellationToken cancellationToken = default);

        Task AlterarStatusAsync(
            Guid usuarioId,
            bool ativo,
            DateTime dataAtualizacaoUtc,
            CancellationToken cancellationToken = default);

        Task<UsuarioSaasDetalheDto?> ObterPorIdAsync(
    Guid usuarioId,
    CancellationToken cancellationToken = default);

        Task<bool> PodeAutenticarSaasAsync(
    Guid usuarioId,
    CancellationToken cancellationToken = default);
    }
}