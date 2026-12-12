
using Application.Interfaces.Empresas;
using Application.Saas.Dashboard.DTOs;
using Domain.Entities.Common.Enuns;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class RepositorioDashboardSaas : IRepositorioDashboardSaas
    {
        private readonly BarbeariaSaasDbContext _dbContext;

        public RepositorioDashboardSaas(
            BarbeariaSaasDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<DashboardResumoDto> ObterResumoAsync(
            CancellationToken cancellationToken = default)
        {
            var agora = DateTime.UtcNow;

            var inicioMes = new DateTime(
                agora.Year,
                agora.Month,
                1,
                0, 0, 0,
                DateTimeKind.Utc);

            var inicioProximoMes = inicioMes.AddMonths(1);

            var empresas = _dbContext.Empresas
                .AsNoTracking();

            var assinaturas = _dbContext.Assinaturas
                .AsNoTracking();

            var faturas = _dbContext.Faturas
                .AsNoTracking();

            var resultado = new DashboardResumoDto
            {
                DataReferencia = agora
            };

            // Empresas
            resultado.TotalEmpresas =
                await empresas.CountAsync(cancellationToken);

            resultado.EmpresasAtivas =
                await empresas.CountAsync(
                    x => x.Ativa == StatusGeral.Ativo,
                    cancellationToken);

            resultado.EmpresasSuspensas =
                await empresas.CountAsync(
                    x => x.Ativa == StatusGeral.Suspenso,
                    cancellationToken);

            resultado.EmpresasInativas =
                await empresas.CountAsync(
                    x => x.Ativa == StatusGeral.Inativo,
                    cancellationToken);

            // Assinaturas
            resultado.TotalAssinaturas =
                await assinaturas.CountAsync(cancellationToken);

            resultado.AssinaturasAtivas =
                await assinaturas.CountAsync(
                    x => x.Ativa == StatusAssinaturaCliente.Ativa,
                    cancellationToken);

            resultado.AssinaturasPendentes =
                await assinaturas.CountAsync(
                    x => x.Ativa == StatusAssinaturaCliente.Pendente,
                    cancellationToken);

            resultado.AssinaturasInadimplentes =
                await assinaturas.CountAsync(
                    x => x.Ativa == StatusAssinaturaCliente.Inadimplente,
                    cancellationToken);

            resultado.AssinaturasCanceladas =
                await assinaturas.CountAsync(
                    x => x.Ativa == StatusAssinaturaCliente.Cancelada,
                    cancellationToken);

            resultado.AssinaturasSuspensas =
    await assinaturas.CountAsync(
        x => x.Ativa == StatusAssinaturaCliente.Suspensa,
        cancellationToken);

            resultado.AssinaturasExpiradas =
                await assinaturas.CountAsync(
                    x => x.Ativa == StatusAssinaturaCliente.Expirada,
                    cancellationToken);


            // Faturas
            resultado.FaturasPendentes =
                await faturas.CountAsync(
                    x => x.Status == StatusFatura.Pendente,
                    cancellationToken);

            resultado.FaturasVencidas =
                await faturas.CountAsync(
                    x => x.Status == StatusFatura.Vencida,
                    cancellationToken);

            resultado.FaturasEmProcessamento =
                await faturas.CountAsync(
                    x => x.Status == StatusFatura.EmProcessamento,
                    cancellationToken);

            resultado.FaturasComFalha =
                await faturas.CountAsync(
                    x => x.Status == StatusFatura.FalhaPagamento,
                    cancellationToken);

            // Receita recebida no mês

            // Receita recebida no mês atual
            var faturasPagasMes = faturas.Where(x =>
                x.Status == StatusFatura.Paga &&
                x.DataPagamento.HasValue &&
                x.DataPagamento.Value >= inicioMes &&
                x.DataPagamento.Value < inicioProximoMes);

            resultado.FaturasPagasMes =
                await faturasPagasMes.CountAsync(cancellationToken);

            resultado.ReceitaRecebidaMes =
                await faturasPagasMes.SumAsync(
                    x => (decimal?)x.Valor,
                    cancellationToken) ?? 0m;

            // Receita recebida no mês anterior
            var inicioMesAnterior = inicioMes.AddMonths(-1);

            var faturasPagasMesAnterior = faturas.Where(x =>
                x.Status == StatusFatura.Paga &&
                x.DataPagamento.HasValue &&
                x.DataPagamento.Value >= inicioMesAnterior &&
                x.DataPagamento.Value < inicioMes);

            resultado.ReceitaRecebidaMesAnterior =
                await faturasPagasMesAnterior.SumAsync(
                    x => (decimal?)x.Valor,
                    cancellationToken) ?? 0m;

            // Variação percentual da receita
            if (resultado.ReceitaRecebidaMesAnterior > 0)
            {
                resultado.VariacaoReceitaPercentual =
                    decimal.Round(
                        (
                            (resultado.ReceitaRecebidaMes -
                             resultado.ReceitaRecebidaMesAnterior)
                            / resultado.ReceitaRecebidaMesAnterior
                        ) * 100m,
                        2,
                        MidpointRounding.AwayFromZero);
            }
            else
            {
                resultado.VariacaoReceitaPercentual = null;
            }

            // Taxa de inadimplência
            resultado.AssinaturasBaseInadimplencia =
                resultado.AssinaturasAtivas +
                resultado.AssinaturasInadimplentes;

            resultado.TaxaInadimplenciaPercentual =
                resultado.AssinaturasBaseInadimplencia == 0
                    ? 0m
                    : decimal.Round(
                        (
                            (decimal)resultado.AssinaturasInadimplentes /
                            resultado.AssinaturasBaseInadimplencia
                        ) * 100m,
                        2,
                        MidpointRounding.AwayFromZero);


            return resultado;
        }


        public async Task<DashboardHistoricoDto> ObterHistoricoAsync(
            int quantidadeMeses,
            CancellationToken cancellationToken = default)
        {
            if (quantidadeMeses < 1 || quantidadeMeses > 24)
                throw new ArgumentOutOfRangeException(
                    nameof(quantidadeMeses),
                    "A quantidade de meses deve estar entre 1 e 24.");

            var agora = DateTime.UtcNow;

            var inicioMesAtual = new DateTime(
                agora.Year,
                agora.Month,
                1,
                0, 0, 0,
                DateTimeKind.Utc);

            var inicioPeriodo = inicioMesAtual.AddMonths(
                -(quantidadeMeses - 1));

            var inicioProximoMes = inicioMesAtual.AddMonths(1);

            var assinaturas = _dbContext.Assinaturas
                .AsNoTracking();

            var faturas = _dbContext.Faturas
                .AsNoTracking();

            // Novas assinaturas por mês
            var novasAssinaturas = await assinaturas
                .Where(x =>
                    x.DataInicio >= inicioPeriodo &&
                    x.DataInicio < inicioProximoMes)
                .GroupBy(x => new
                {
                    x.DataInicio.Year,
                    x.DataInicio.Month
                })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Total = g.Count()
                })
                .ToListAsync(cancellationToken);

            // Cancelamentos por mês
            var cancelamentos = await assinaturas
                .Where(x =>
                    x.DataCancelamento.HasValue &&
                    x.DataCancelamento.Value >= inicioPeriodo &&
                    x.DataCancelamento.Value < inicioProximoMes)
                .GroupBy(x => new
                {
                    Ano = x.DataCancelamento!.Value.Year,
                    Mes = x.DataCancelamento!.Value.Month
                })
                .Select(g => new
                {
                    g.Key.Ano,
                    g.Key.Mes,
                    Total = g.Count()
                })
                .ToListAsync(cancellationToken);

            // Receita e quantidade de faturas pagas por mês
            var faturasPagas = await faturas
                .Where(x =>
                    x.Status == StatusFatura.Paga &&
                    x.DataPagamento.HasValue &&
                    x.DataPagamento.Value >= inicioPeriodo &&
                    x.DataPagamento.Value < inicioProximoMes)
                .GroupBy(x => new
                {
                    Ano = x.DataPagamento!.Value.Year,
                    Mes = x.DataPagamento!.Value.Month
                })
                .Select(g => new
                {
                    g.Key.Ano,
                    g.Key.Mes,
                    Receita = g.Sum(x => x.Valor),
                    Total = g.Count()
                })
                .ToListAsync(cancellationToken);

            var resultado = new DashboardHistoricoDto
            {
                DataReferencia = agora,
                QuantidadeMeses = quantidadeMeses
            };

            for (var i = 0; i < quantidadeMeses; i++)
            {
                var referencia = inicioPeriodo.AddMonths(i);

                var novas = novasAssinaturas.FirstOrDefault(x =>
                    x.Year == referencia.Year &&
                    x.Month == referencia.Month);

                var canceladas = cancelamentos.FirstOrDefault(x =>
                    x.Ano == referencia.Year &&
                    x.Mes == referencia.Month);

                var pagas = faturasPagas.FirstOrDefault(x =>
                    x.Ano == referencia.Year &&
                    x.Mes == referencia.Month);

                resultado.Meses.Add(new DashboardHistoricoMesDto
                {
                    Ano = referencia.Year,
                    Mes = referencia.Month,

                    NovasAssinaturas = novas?.Total ?? 0,

                    Cancelamentos = canceladas?.Total ?? 0,

                    ReceitaRecebida = pagas?.Receita ?? 0m,

                    FaturasPagas = pagas?.Total ?? 0
                });
            }

            return resultado;
        }

    }
}
