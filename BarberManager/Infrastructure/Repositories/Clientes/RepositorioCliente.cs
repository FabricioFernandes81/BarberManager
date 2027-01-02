using Application.Interfaces.Clientes;
using Domain.Entities.Clientes;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Clientes
{
    public class RepositorioCliente : IRepositorioCliente
    {

        private readonly BarbeariaOperacionalDbContext _dbContext;


        public RepositorioCliente(BarbeariaOperacionalDbContext dbContext)
        {
            _dbContext = dbContext;
        }



        public async Task<bool> CriarAsync(Cliente cliente, CancellationToken cancellationToken = default)
        {
            await _dbContext.Clientes.AddAsync(
          cliente,
          cancellationToken);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
                return true;
            }
            catch (DbUpdateException)
            {
                // A restrição única em UsuarioId protege contra
                // duas requisições simultâneas para a mesma conta.
                var perfilExistente = await _dbContext.Clientes
                    .AsNoTracking()
                    .AnyAsync(
                        x => x.UsuarioId == cliente.UsuarioId,
                        cancellationToken);

                if (perfilExistente)
                {
                    _dbContext.Entry(cliente).State =
                        EntityState.Detached;

                    return false;
                }

                // Não mascarar erros de banco que não sejam
                // a duplicidade do perfil.
                throw;
            }

        }

        public async Task<Cliente?> ObterPorIdEEmpresaAsync(
    Guid clienteId,Guid empresaId,CancellationToken cancellationToken = default)
        {
            return await _dbContext.Clientes
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    x => x.Id == clienteId
                        && x.Ativo
                        && x.Empresas.Any(e =>
                            e.EmpresaId == empresaId &&
                            e.Ativo),
                    cancellationToken);
        }

        public async Task<Cliente?> ObterPorUsuarioIdAsync(Guid usuarioId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Clientes
                .AsNoTracking()
                .SingleOrDefaultAsync(
                x => x.UsuarioId == usuarioId, cancellationToken);
        }

        public async Task<Cliente?> ObterPorUsuarioIdEEmpresaAsync(
 Guid usuarioId,
 Guid empresaId,
 CancellationToken cancellationToken = default)
        {
            return await _dbContext.Clientes
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    c =>
                        c.UsuarioId == usuarioId &&
                        c.Ativo &&
                        c.Empresas.Any(e =>
                            e.EmpresaId == empresaId &&
                            e.Ativo),
                    cancellationToken);
        }

        public async Task<ClienteEmpresa?> ObterVinculoAsync(
         Guid clienteId,
         Guid empresaId,
         CancellationToken cancellationToken = default)
        {
            return await _dbContext.ClientesEmpresas
                .SingleOrDefaultAsync(
                    x => x.ClienteId == clienteId &&
                         x.EmpresaId == empresaId,
                    cancellationToken);
        }

        public async Task CriarComVinculoAsync(
            Cliente cliente,
            ClienteEmpresa vinculo,
            CancellationToken cancellationToken = default)
        {
            cliente.Empresas = new List<ClienteEmpresa>
    {
        vinculo
    };

            await _dbContext.Clientes.AddAsync(
                cliente,
                cancellationToken);

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task CriarVinculoAsync(
            ClienteEmpresa vinculo,
            CancellationToken cancellationToken = default)
        {
            await _dbContext.ClientesEmpresas.AddAsync(
                vinculo,
                cancellationToken);

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> ExisteCpfEmOutroClienteAsync(
    string cpf,
    Guid usuarioId,
    CancellationToken cancellationToken = default)
        {
            var cpfNormalizado = new string(
                cpf.Where(char.IsDigit).ToArray());

            return await _dbContext.Clientes
                .AsNoTracking()
                .AnyAsync(
                    x => x.Cpf == cpfNormalizado &&
                         x.UsuarioId != usuarioId,
                    cancellationToken);
        }


        public async Task AtualizarCpfAsync(
    Guid clienteId,
    string cpf,
    CancellationToken cancellationToken = default)
        {
            if (clienteId == Guid.Empty)
                throw new ArgumentException("ClienteId inválido.");

            if (string.IsNullOrWhiteSpace(cpf))
                throw new ArgumentException("CPF obrigatório.");

            var cliente = await _dbContext.Clientes
                .SingleOrDefaultAsync(
                    x => x.Id == clienteId,
                    cancellationToken);

            if (cliente is null)
                throw new InvalidOperationException(
                    "Cliente não encontrado para atualização.");

            cliente.Cpf = cpf;

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<(List<Cliente> Clientes, int TotalRegistros)>
    ListarPorEmpresaAsync(
        Guid empresaId,
        int pageNumber,
        int pageSize,
        string? searchTerm,
        CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Clientes
                .AsNoTracking()
                .Where(c =>
                    c.Ativo &&
                    c.Empresas.Any(e =>
                        e.EmpresaId == empresaId &&
                        e.Ativo));

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var termo = searchTerm.Trim();

                query = query.Where(c =>
                    c.Nome.Contains(termo) ||
                    (c.Sobrenome != null &&
                     c.Sobrenome.Contains(termo)) ||
                    (c.Cpf != null &&
                     c.Cpf.Contains(termo)));
            }

            var totalRegistros = await query.CountAsync(
                cancellationToken);

            var clientes = await query
                .OrderBy(c => c.Nome)
                .ThenBy(c => c.Sobrenome)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (clientes, totalRegistros);
        }
    }
}
