using Application.Saas.Planos.DTOs;
using Domain.Entities.Saas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Empresas
{
    public interface IRepositórioPlano
    {
        Task<(List<GetPlanoDto> planos, int totalRecords)> ListarAsync(
            int pageNumber, int pageSize, string? searchTerm, string? sortBy, string? Status,
                                            CancellationToken cancellationToken = default);

        Task<bool> ExisteNomeAsync(
    string nome,
    CancellationToken cancellationToken = default);

        Task<List<Modulo>> ObterModulosAtivosAsync(
            IReadOnlyCollection<Guid> modulosIds,
            CancellationToken cancellationToken = default);

        Task AdicionarAsync(
            Plano plano,
            CancellationToken cancellationToken = default);


        Task<PlanoDetalhesDto?> ObterDetalhesAsync(
    Guid planoId,
    CancellationToken cancellationToken = default);


        Task<Plano?> ObterParaAtualizacaoAsync(
    Guid planoId,
    CancellationToken cancellationToken = default);

        Task<bool> PossuiAssinaturasAsync(
            Guid planoId,
            CancellationToken cancellationToken = default);

        Task<List<Modulo>> ObterModulosAtivosAsync(
            List<Guid> moduloIds,
            CancellationToken cancellationToken = default);

        Task<Plano?> ObterParaAtualizacaoComBloqueioAsync(
    Guid planoId,
    CancellationToken cancellationToken = default);
    }
}
