using Application.Saas.Modulos.DTOs;

namespace Application.Interfaces.Empresas
{
    public interface IRepositorioModulo
    {
        Task<List<ModuloDisponivelDto>> ListarAtivosAsync(
            CancellationToken cancellationToken = default);
    }
}