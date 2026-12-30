using Application.Saas.Modulos.DTOs;

namespace Application.Interfaces.Empresas
{
    public interface IRepositorioModulo
    {
        Task<List<ModuloDisponivelDto>> ListarAtivosAsync(
            CancellationToken cancellationToken = default);

        Task<bool> EmpresaPossuiModuloContratadoAsync(
    Guid empresaId,
    string codigoModulo,
    DateTime agoraUtc,
    CancellationToken cancellationToken = default);


        Task<bool> EmpresaPossuiModuloElegivelAsync(
    Guid empresaId,
    string codigoModulo,
    DateTime agoraUtc,
    CancellationToken cancellationToken = default);
    }
}