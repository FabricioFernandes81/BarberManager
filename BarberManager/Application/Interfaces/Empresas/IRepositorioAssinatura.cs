using Application.Saas.Assinaturas.DTOs;
using Domain.Entities.Saas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Empresas
{
    public interface IRepositorioAssinatura
    {
        Task<(List<GetAssinaturaDto> asssinaturas, int totalrecord)> ListAsync(int pageNumber, int pageSize, string? searchTerm, string? sortBy, string? Status,
                                            CancellationToken cancellationToken = default);


        Task<Assinatura?> ObterParaAlteracaoPlanoAsync(
    Guid assinaturaId,
    CancellationToken cancellationToken = default);

        Task<Plano?> ObterPlanoAtivoAsync(
            Guid planoId,
            CancellationToken cancellationToken = default);


        Task<AlteracaoPlanoAssinatura?> ObterAlteracaoPendenteAsync(
    Guid assinaturaId,
    CancellationToken cancellationToken = default);

        Task AdicionarAlteracaoPlanoAsync(
            AlteracaoPlanoAssinatura alteracao,
            CancellationToken cancellationToken = default);


        Task<Assinatura?> ObterParaOperacaoComBloqueioAsync(
    Guid assinaturaId,
    CancellationToken cancellationToken = default);
    }
}
