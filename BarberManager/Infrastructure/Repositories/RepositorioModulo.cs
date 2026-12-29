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


        public async Task<bool> EmpresaPossuiModuloContratadoAsync(
            Guid empresaId,
            string codigoModulo,
            DateTime agoraUtc,
            CancellationToken cancellationToken = default)
        {
            if (empresaId == Guid.Empty)
                return false;

            if (string.IsNullOrWhiteSpace(codigoModulo))
                return false;

            if (agoraUtc.Kind != DateTimeKind.Utc)
            {
                throw new ArgumentException(
                    "A data de referência deve estar em UTC.",
                    nameof(agoraUtc));
            }

            return await _dbContext.Assinaturas
                .AsNoTracking()
                .AnyAsync(a =>
                    a.EmpresaId == empresaId &&

                    a.Empresa.Ativa == StatusGeral.Ativo &&

                    a.Ativa == StatusAssinaturaCliente.Ativa &&

                    a.DataInicio <= agoraUtc &&

                    a.Plano.Ativo == StatusGeral.Ativo &&

                    a.Plano.Modulos.Any(pm =>
                        pm.Modulo.Codigo == codigoModulo &&
                        pm.Modulo.Ativo == StatusGeral.Ativo) &&

                    (
                        // Trial: utiliza a data final do período gratuito.
                        (
                            a.Trial &&
                            a.DataFimTrial.HasValue &&
                            a.DataFimTrial.Value > agoraUtc
                        )

                        ||

                        // Assinatura paga: utiliza a data de vencimento.
                        (
                            !a.Trial &&
                            a.DataVencimento >= agoraUtc
                        )
                    ),
                    cancellationToken);
        }

    }
}