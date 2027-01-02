using Domain.Entities.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Clientes
{
    public interface IRepositorioCliente
    {
        Task<Cliente?> ObterPorUsuarioIdAsync(
       Guid usuarioId,
       CancellationToken cancellationToken = default);

        Task<bool> CriarAsync(
            Cliente cliente,
            CancellationToken cancellationToken = default);

        Task<Cliente?> ObterPorIdEEmpresaAsync(
      Guid clienteId,
      Guid empresaId,
      CancellationToken cancellationToken = default);

        Task<Cliente?> ObterPorUsuarioIdEEmpresaAsync(
Guid usuarioId,
Guid empresaId,
CancellationToken cancellationToken = default);

        Task<ClienteEmpresa?> ObterVinculoAsync(
            Guid clienteId,
            Guid empresaId,
            CancellationToken cancellationToken = default);

        Task CriarComVinculoAsync(
            Cliente cliente,
            ClienteEmpresa vinculo,
            CancellationToken cancellationToken = default);

        Task CriarVinculoAsync(
            ClienteEmpresa vinculo,
            CancellationToken cancellationToken = default);

        Task<bool> ExisteCpfEmOutroClienteAsync(
            string cpf,
            Guid usuarioId,
            CancellationToken cancellationToken = default);


        Task AtualizarCpfAsync(
    Guid clienteId,
    string cpf,
    CancellationToken cancellationToken = default);


        Task<(List<Cliente> Clientes, int TotalRegistros)>
    ListarPorEmpresaAsync(
        Guid empresaId,
        int pageNumber,
        int pageSize,
        string? searchTerm,
        CancellationToken cancellationToken = default);
    }
}
