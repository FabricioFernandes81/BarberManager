using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Interfaces;
using Application.Saas.Usuarios.DTOs;
using Application.Saas.Usuarios.Queries;
using Microsoft.Extensions.Logging;

namespace Application.Saas.Usuarios.Queries.Handlers
{
    public class ObterUsuarioSaasPorIdHandler :
        IQueryHandler<
            ObterUsuarioSaasPorIdQuery,
            UsuarioSaasDetalheDto?>
    {
        private readonly IRepositorioUsuarioSaas _repositorio;
        private readonly ILogger<ObterUsuarioSaasPorIdHandler> _logger;

        public ObterUsuarioSaasPorIdHandler(
            IRepositorioUsuarioSaas repositorio,
            ILogger<ObterUsuarioSaasPorIdHandler> logger)
        {
            _repositorio = repositorio;
            _logger = logger;
        }

        public async Task<UsuarioSaasDetalheDto?> Handle(
            ObterUsuarioSaasPorIdQuery query,
            CancellationToken cancellationToken)
        {
            if (query.UsuarioId == Guid.Empty)
            {
                throw new CustomValidationException(
                    new[]
                    {
                        "O identificador do usuário é inválido."
                    });
            }

            _logger.LogInformation(
                "Consultando usuário SaaS {UsuarioId}",
                query.UsuarioId);

            return await _repositorio.ObterPorIdAsync(
                query.UsuarioId,
                cancellationToken);
        }
    }
}