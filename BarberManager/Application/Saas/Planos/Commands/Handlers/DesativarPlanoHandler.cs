
using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Interfaces.Empresas;
using Application.Saas.Planos.DTOs;
using Domain.Entities.Common.Enuns;

namespace Application.Saas.Planos.Commands.Handlers
{
    public sealed class DesativarPlanoHandler
        : ICommandHandler<DesativarPlanoCommand, DesativarPlanoDto>
    {
        private readonly IRepositórioPlano _repositorioPlano;

        public DesativarPlanoHandler(
            IRepositórioPlano repositorioPlano)
        {
            _repositorioPlano = repositorioPlano;
        }

        public async Task<DesativarPlanoDto> Handle(
            DesativarPlanoCommand command,
            CancellationToken cancellationToken)
        {
            if (command.PlanoId == Guid.Empty)
            {
                throw new CustomValidationException(
                    new[] { "O identificador do plano é inválido." });
            }

            var plano = await _repositorioPlano.ObterParaAtualizacaoAsync(
                command.PlanoId,
                cancellationToken);

            if (plano is null)
            {
                throw new CustomValidationException(
                    new[] { "Plano não encontrado." });
            }

            // Operação idempotente: se já estiver inativo,
            // mantém o estado sem produzir nova alteração.
            if (plano.Ativo != StatusGeral.Inativo)
            {
                plano.Ativo = StatusGeral.Inativo;
                plano.DataAtualizacao = DateTime.UtcNow;
            }

            // Não alterar nem cancelar assinaturas existentes.
            // O TransactionMiddleware controla a persistência.

            return new DesativarPlanoDto
            {
                Id = plano.Id,
                Nome = plano.Nome,
                Ativo = plano.Ativo,
                DataAtualizacao = plano.DataAtualizacao
                    ?? plano.DataCadastro
            };
        }
    }
}
