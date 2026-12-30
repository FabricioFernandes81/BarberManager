using Application.Interfaces.Empresas;

namespace Application.Saas.Modulos.Services;

public sealed class ValidadorElegibilidadeModuloSaas
    : IValidadorElegibilidadeModuloSaas
{
    private readonly IRepositorioModulo _repositorioModulo;

    public ValidadorElegibilidadeModuloSaas(
        IRepositorioModulo repositorioModulo)
    {
        _repositorioModulo = repositorioModulo;
    }

    public async Task<bool> EmpresaPossuiAcessoAsync(
        Guid empresaId,
        string codigoModulo,
        CancellationToken cancellationToken = default)
    {
        if (empresaId == Guid.Empty ||
            string.IsNullOrWhiteSpace(codigoModulo))
        {
            return false;
        }

        return await _repositorioModulo.EmpresaPossuiModuloElegivelAsync(
            empresaId,
            codigoModulo,
            DateTime.UtcNow,
            cancellationToken);
    }
}