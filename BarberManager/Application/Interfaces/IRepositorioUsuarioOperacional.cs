using Application.Operacional.Usuarios.DTOs;

namespace Application.Interfaces
{
    public interface IRepositorioUsuarioOperacional
    {
        Task<(
            List<UsuarioOperacionalListaDto> Usuarios,
            int TotalRecords)> ListarAsync(
                int pageNumber,
                int pageSize,
                string? searchTerm,
                CancellationToken cancellationToken = default);
    }
}