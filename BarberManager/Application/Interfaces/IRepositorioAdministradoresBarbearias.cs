using Application.Saas.Usuarios.DTOs;

namespace Application.Interfaces
{
    public interface IRepositorioAdministradoresBarbearias
    {
        Task<(
            List<UsuarioAdministradorBarberListaDto> Usuarios,
            int TotalRegistros
        )> ListarAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            CancellationToken cancellationToken = default);
    }
}