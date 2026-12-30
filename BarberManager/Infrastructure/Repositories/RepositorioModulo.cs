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
        public async Task<bool> EmpresaPossuiModuloElegivelAsync(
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
                    "A data de consulta deve estar em UTC.",
                    nameof(agoraUtc));
            }

            return await _dbContext.Empresas
                .AsNoTracking()
                .Where(empresa =>
                    empresa.Id == empresaId &&
                    empresa.Ativa == StatusGeral.Ativo &&
                    empresa.DataBloqueio == null)
                .Where(empresa =>
                    empresa.Assinaturas
                        .OrderByDescending(assinatura => assinatura.DataInicio)
                        .ThenByDescending(assinatura => assinatura.Id)
                        .Take(1)
                        .Any(assinatura =>
                            assinatura.Ativa == StatusAssinaturaCliente.Ativa &&
                            assinatura.DataInicio <= agoraUtc &&

                            // Trial precisa estar dentro da validade.
                            (!assinatura.Trial ||
                             (assinatura.DataFimTrial.HasValue &&
                              assinatura.DataFimTrial.Value > agoraUtc)) &&

                            assinatura.Plano.Ativo == StatusGeral.Ativo &&

                            assinatura.Plano.Modulos.Any(planoModulo =>
                                planoModulo.Modulo.Codigo == codigoModulo &&
                                planoModulo.Modulo.Ativo == StatusGeral.Ativo)))
                .AnyAsync(cancellationToken);
        }
    }
}