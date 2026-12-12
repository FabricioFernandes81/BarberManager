using Application.Interfaces.Empresas;
using Application.Saas.Modulos.DTOs;
using Domain.Entities.Common.Enuns;
using Domain.Entities.Saas;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class RepositorioModulo : IRepositorioModulo
    {
        private readonly BarbeariaSaasDbContext _dbContext;

        public RepositorioModulo(
            BarbeariaSaasDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<ModuloDisponivelDto>> ListarAtivosAsync(
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.Set<Modulo>()
                .AsNoTracking()
                .Where(m => m.Ativo == StatusGeral.Ativo)
                .OrderBy(m => m.Nome)
                .Select(m => new ModuloDisponivelDto
                {
                    Id = m.Id,
                    Nome = m.Nome,
                    Codigo = m.Codigo,
                    Descricao = m.Descricao
                })
                .ToListAsync(cancellationToken);
        }
    }
}