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
    public class RepositorioFatura : IRepositorioFatura
    {
        public readonly BarbeariaSaasDbContext _dbContext;

        public RepositorioFatura(BarbeariaSaasDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AdicionarAsync(Fatura fatura, CancellationToken cancellationToken = default)
        {
            await _dbContext.Faturas.AddAsync(fatura, cancellationToken);
        }

        public async Task<Assinatura?> ObterAssinaturaAsync(Guid assinaturaId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Assinaturas
                .FirstOrDefaultAsync(x => x.Id == assinaturaId, cancellationToken);

        }

        public async Task<IReadOnlyList<Assinatura>> ObterAssinaturasParaFaturamentoAsync(DateTime limiteVencimento, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Assinaturas
       .AsNoTracking()
       .Where(a =>
           !a.Trial &&
           (a.Ativa == StatusAssinaturaCliente.Ativa ||
            a.Ativa == StatusAssinaturaCliente.Pendente) &&
           a.DataVencimento < limiteVencimento)
       .OrderBy(a => a.DataVencimento)
       .ToListAsync(cancellationToken);
        }

        public async Task<Fatura?> ObterPorPeriodoAsync(Guid assinaturaId, DateTime periodoInicio, DateTime periodoFim, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Faturas
                    .FirstOrDefaultAsync(x => x.AssinaturaId == assinaturaId &&
                    x.PeriodoInicio == periodoInicio &&
                    x.PeriodoFim == periodoFim, cancellationToken);
        }

        public async Task<(
    List<GetFaturaAssinaturaDto> Faturas,
    int TotalRecords)> ListarPorAssinaturaAsync(
        Guid assinaturaId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Faturas
                .AsNoTracking()
                .Where(f => f.AssinaturaId == assinaturaId);

            var totalRecords = await query.CountAsync(
                cancellationToken);

            var faturas = await query
                .OrderByDescending(f => f.Vencimento)
                .ThenByDescending(f => f.Id)
                .Select(f => new GetFaturaAssinaturaDto
                {
                    Id = f.Id,
                    AssinaturaId = f.AssinaturaId,
                    Valor = f.Valor,
                    Vencimento = f.Vencimento,
                    DataPagamento = f.DataPagamento,
                    PeriodoInicio = f.PeriodoInicio,
                    PeriodoFim = f.PeriodoFim,
                    Status = f.Status.ToString()
                })
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (faturas, totalRecords);
        }


        public async Task<DateTime?> ObterUltimoPeriodoFaturadoAsync(
    Guid assinaturaId,
    CancellationToken cancellationToken = default)
        {
            return await _dbContext.Faturas
                .Where(x => x.AssinaturaId == assinaturaId)
                .MaxAsync(
                    x => (DateTime?)x.PeriodoFim,
                    cancellationToken);
        }


        public async Task<(
            List<GetFaturaGlobalDto> Faturas,
            int TotalRecords)> ListarGlobalAsync(
                int pageNumber,
                int pageSize,
                string? searchTerm,
                string? status,
                CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Faturas
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var termo = searchTerm.Trim();

                query = query.Where(f =>
                    f.Assinatura.Empresa.NomeFantasia.Contains(termo));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (!Enum.TryParse<StatusFatura>(
                    status,
                    true,
                    out var statusEnum))
                {
                    throw new ArgumentException(
                        "Status de fatura inválido.");
                }

                query = query.Where(f => f.Status == statusEnum);
            }

            var totalRecords = await query.CountAsync(
                cancellationToken);

            var faturas = await query
                .OrderByDescending(f => f.Vencimento)
                .ThenByDescending(f => f.Id)
                .Select(f => new GetFaturaGlobalDto
                {
                    Id = f.Id,
                    AssinaturaId = f.AssinaturaId,
                    EmpresaId = f.Assinatura.EmpresaId,
                    Empresa = f.Assinatura.Empresa.NomeFantasia,
                    Valor = f.Valor,
                    Vencimento = f.Vencimento,
                    DataPagamento = f.DataPagamento,
                    PeriodoInicio = f.PeriodoInicio,
                    PeriodoFim = f.PeriodoFim,
                    Status = f.Status.ToString()
                })
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (faturas, totalRecords);
        }

    }
}
