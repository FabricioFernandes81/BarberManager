namespace Application.Interfaces.Empresas;

public interface IValidadorElegibilidadeModuloSaas
{
    Task<bool> EmpresaPossuiAcessoAsync(
        Guid empresaId,
        string codigoModulo,
        CancellationToken cancellationToken = default);
}