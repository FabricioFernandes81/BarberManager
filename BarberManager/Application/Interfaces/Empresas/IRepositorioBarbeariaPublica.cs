using Application.Publico.Barbearias.DTOs;

namespace Application.Interfaces.Empresas;

public interface IRepositorioBarbeariaPublica
{
    Task<BarbeariaPublicaDto?> ObterPorSlugAsync(
        string slug,
        CancellationToken cancellationToken = default);

    Task<Guid?> ObterEmpresaIdAtivaPorSlugAsync(
    string slug,
    CancellationToken cancellationToken = default);
}