
using Application.Common.Middlewares.Handler;
using Application.Interfaces.Empresas;
using Application.Saas.Planos.DTOs;
using Application.Saas.Planos.Queries;

namespace Application.Saas.Planos.Queries.Handlers
{
    public class ObterPlanoDetalhesHandler
        : IQueryHandler<ObterPlanoDetalhesQuery, PlanoDetalhesDto?>
    {
        private readonly IRepositórioPlano _repositorioPlano;

        public ObterPlanoDetalhesHandler(
            IRepositórioPlano repositorioPlano)
        {
            _repositorioPlano = repositorioPlano;
        }

        public async Task<PlanoDetalhesDto?> Handle(
            ObterPlanoDetalhesQuery query,
            CancellationToken cancellationToken)
        {
            if (query.PlanoId == Guid.Empty)
                throw new ArgumentException(
                    "Identificador do plano inválido.");

            return await _repositorioPlano.ObterDetalhesAsync(
                query.PlanoId,
                cancellationToken);
        }
    }
}
