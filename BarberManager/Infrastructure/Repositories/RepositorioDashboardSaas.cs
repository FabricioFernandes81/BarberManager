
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

            return resultado;
        }
    }
}
