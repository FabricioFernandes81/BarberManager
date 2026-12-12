using Application.Interfaces.Empresas;
using Application.Saas.Planos.DTOs;
using Domain.Entities.Common.Enuns;
using Domain.Entities.Saas;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class RepositórioPlano : IRepositórioPlano
    {

        private readonly BarbeariaSaasDbContext _dbContext;

        public RepositórioPlano(BarbeariaSaasDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<(List<GetPlanoDto> planos, int totalRecords)> ListarAsync(int pageNumber, int pageSize, string? searchTerm, string? sortBy, string? Status, CancellationToken cancellationToken = default)
        {
            var queryPlanos = _dbContext.Planos
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = $"%{searchTerm}%";
                queryPlanos = queryPlanos.Where(c => c.Nome.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(Status) && Status != "Todos")
            {
                if (Enum.TryParse<StatusGeral>(Status, out var statusEnum))
                {

                    queryPlanos = queryPlanos.Where(s => s.Ativo == statusEnum);

                }
            }

            var total = await queryPlanos.CountAsync(cancellationToken);

            var queryPlano = sortBy switch
            {
                _ => queryPlanos.OrderBy(c => c.Id)
            };

            var items = await queryPlano
                .Select(p => new GetPlanoDto
                {
                    Id = p.Id,
                    ValorMensal = p.ValorMensal,
                    ValorAnual = p.ValorAnual,
                    LimiteProfissionais = p.LimiteProfissionais,
                    LimiteEmpresa = p.LimiteEmpresas,
                    Ativo = p.Ativo.ToString(),
                    Nome = p.Nome
                })
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, total);
        }


        public async Task<bool> ExisteNomeAsync(
            string nome,
            CancellationToken cancellationToken = default)
        {
            var nomeNormalizado = nome.Trim().ToUpper();

            return await _dbContext.Planos
                .AsNoTracking()
                .AnyAsync(
                    p => p.Nome.ToUpper() == nomeNormalizado,
                    cancellationToken);
        }

        public async Task<List<Modulo>> ObterModulosAtivosAsync(
            IReadOnlyCollection<Guid> modulosIds,
            CancellationToken cancellationToken = default)
        {
            var ids = modulosIds.Distinct().ToList();

            return await _dbContext.Set<Modulo>()
                .Where(m =>
                    ids.Contains(m.Id) &&
                    m.Ativo == StatusGeral.Ativo)
                .ToListAsync(cancellationToken);
        }

        public Task AdicionarAsync(
            Plano plano,
            CancellationToken cancellationToken = default)
        {
            _dbContext.Planos.Add(plano);

            return Task.CompletedTask;
        }

        public async Task<PlanoDetalhesDto?> ObterDetalhesAsync(
            Guid planoId,
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.Planos
                .AsNoTracking()
                .Where(p => p.Id == planoId)
                .Select(p => new PlanoDetalhesDto
                {
                    Id = p.Id,
                    Nome = p.Nome,
                    ValorMensal = p.ValorMensal,
                    ValorAnual = p.ValorAnual,
                    LimiteProfissionais = p.LimiteProfissionais,
                    LimiteEmpresas = p.LimiteEmpresas,
                    Ativo = p.Ativo.ToString(),
                    EhTrial = p.EhTrial,
                    DuracaoTrialDias = p.DuracaoTrialDias,

                    Modulos = p.Modulos
                        .OrderBy(pm => pm.Modulo.Nome)
                        .Select(pm => new ModuloPlanoDto
                        {
                            Id = pm.Modulo.Id,
                            Nome = pm.Modulo.Nome,
                            Codigo = pm.Modulo.Codigo,
                            Descricao = pm.Modulo.Descricao
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);
        }


        public async Task<Plano?> ObterParaAtualizacaoAsync(
    Guid planoId,
    CancellationToken cancellationToken = default)
        {
            return await _dbContext.Planos
                .Include(p => p.Modulos)
                .FirstOrDefaultAsync(
                    p => p.Id == planoId,
                    cancellationToken);
        }

        public async Task<bool> PossuiAssinaturasAsync(
            Guid planoId,
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.Assinaturas
                .AnyAsync(
                    a => a.PlanoId == planoId,
                    cancellationToken);
        }

        public async Task<List<Modulo>> ObterModulosAtivosAsync(
            List<Guid> moduloIds,
            CancellationToken cancellationToken = default)
        {
            var ids = moduloIds.Distinct().ToList();

            return await _dbContext.Set<Modulo>()
                .Where(m =>
                    ids.Contains(m.Id) &&
                    m.Ativo == StatusGeral.Ativo)
                .ToListAsync(cancellationToken);
        }
        public async Task<Plano?> ObterParaAtualizacaoComBloqueioAsync(
    Guid planoId,
    CancellationToken cancellationToken = default)
        {
            return await _dbContext.Planos
                .FromSqlInterpolated($@"
            SELECT *
            FROM [Saas].[Planos] WITH (UPDLOCK, HOLDLOCK)
            WHERE [Id] = {planoId}")
                .AsTracking()
                .Include(p => p.Modulos)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
