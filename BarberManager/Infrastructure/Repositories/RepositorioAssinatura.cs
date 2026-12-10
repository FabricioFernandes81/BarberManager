using Application.Interfaces.Empresas;
using Application.Saas.Assinaturas.DTOs;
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
    public class RepositorioAssinatura : IRepositorioAssinatura
    {
        public readonly BarbeariaSaasDbContext _dbContext;

        public RepositorioAssinatura(BarbeariaSaasDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public async Task<(List<GetAssinaturaDto> asssinaturas, int totalrecord)> ListAsync(int pageNumber, int pageSize, string? searchTerm, string? sortBy, string? Status, CancellationToken cancellationToken = default)
        {
            var queryAssinatura = _dbContext.Assinaturas
                .Include(e=>e.Empresa)
                .AsQueryable()
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                queryAssinatura = queryAssinatura.Where(c => c.Empresa.NomeFantasia.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(Status) && Status != "Todos")
            {
                if (Enum.TryParse<StatusAssinaturaCliente>(Status, out var statusEnum))
                {

                    queryAssinatura = queryAssinatura.Where(s => s.Ativa == statusEnum);

                }
            }

            var total = await queryAssinatura.CountAsync(cancellationToken);

             queryAssinatura = sortBy switch
             {

                _=> queryAssinatura.OrderBy(x=>x.Id)
             };

            var items = await queryAssinatura.Select(a => new GetAssinaturaDto
            {
                Id = a.Id,
                Empresa = a.Empresa.NomeFantasia,
                Plano = a.Plano.Nome,
                Valor = a.Valor,
                DataInicio = a.DataInicio,
                DataVencimento = a.DataVencimento,
                DataUltimoPagamento = a.DataUltimoPagamento,
                DiaVencimento = a.DiaVencimento,
                DiasParaVencer = EF.Functions.DateDiffDay(DateTime.UtcNow.Date, a.DataVencimento.Date),
                Status = a.Ativa.ToString(),
                RenovacaoAutomatica = a.RenovacaoAutomatica,
                Trial = a.Trial,

            }).Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

            return (items, total);

        }


        public async Task<Assinatura?> ObterParaAlteracaoPlanoAsync(
    Guid assinaturaId,
    CancellationToken cancellationToken = default)
        {
            return await _dbContext.Assinaturas
                .Include(x => x.Plano)
                .Include(x => x.PlanoPendente)
                .FirstOrDefaultAsync(
                    x => x.Id == assinaturaId,
                    cancellationToken);
        }

        public async Task<Plano?> ObterPlanoAtivoAsync(
            Guid planoId,
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.Planos
                .FirstOrDefaultAsync(
                    x => x.Id == planoId &&
                         x.Ativo == StatusGeral.Ativo,
                    cancellationToken);
        }


        public async Task<AlteracaoPlanoAssinatura?> ObterAlteracaoPendenteAsync(
    Guid assinaturaId,
    CancellationToken cancellationToken = default)
        {
            return await _dbContext.AlteracoesPlanoAssinatura
                .FirstOrDefaultAsync(
                    x => x.AssinaturaId == assinaturaId &&
                         x.Status == StatusAlteracaoPlano.Pendente,
                    cancellationToken);
        }

        public async Task AdicionarAlteracaoPlanoAsync(
            AlteracaoPlanoAssinatura alteracao,
            CancellationToken cancellationToken = default)
        {
            await _dbContext.AlteracoesPlanoAssinatura.AddAsync(
                alteracao,
                cancellationToken);
        }

        public async Task<Assinatura?> ObterParaOperacaoComBloqueioAsync(
    Guid assinaturaId,
    CancellationToken cancellationToken = default)
        {
            return await _dbContext.Assinaturas
                .FromSqlInterpolated($@"
            SELECT *
            FROM [Saas].[Assinaturas] WITH (UPDLOCK, HOLDLOCK)
            WHERE [Id] = {assinaturaId}")
                .AsTracking()
                .Include(x => x.Plano)
                .Include(x => x.PlanoPendente)
                .SingleOrDefaultAsync(cancellationToken);
        }
    }
}
