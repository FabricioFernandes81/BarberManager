
using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Interfaces.Empresas;
using Application.Saas.Planos.DTOs;
using Domain.Entities.Common.Enuns;

namespace Application.Saas.Planos.Commands.Handlers
{
    public sealed class ReativarPlanoHandler
        : ICommandHandler<ReativarPlanoCommand, ReativarPlanoDto>
    {
        private readonly IRepositórioPlano _repositorioPlano;

        public ReativarPlanoHandler(
            IRepositórioPlano repositorioPlano)
        {
            _repositorioPlano = repositorioPlano;
        }

        public async Task<ReativarPlanoDto> Handle(
            ReativarPlanoCommand command,
            CancellationToken cancellationToken)
        {
            if (command.PlanoId == Guid.Empty)
            {
                throw new CustomValidationException(
                    new[]
                    {
                        "O identificador do plano é inválido."
                    });
            }

            var plano = await _repositorioPlano.ObterParaAtualizacaoAsync(
                command.PlanoId,
                cancellationToken);

            if (plano is null)
            {
                throw new CustomValidationException(
                    new[]
                    {
                        "Plano não encontrado."
                    });
            }

            // Operação idempotente.
            if (plano.Ativo == StatusGeral.Ativo)
            {
                return CriarResultado(plano);
            }

            // Não confundir suspensão com desativação.
            if (plano.Ativo != StatusGeral.Inativo)
            {
                throw new CustomValidationException(
                    new[]
                    {
                        "Somente planos inativos podem ser reativados."
                    });
            }

            plano.Ativo = StatusGeral.Ativo;
            plano.DataAtualizacao = DateTime.UtcNow;

            // Não alterar valores, módulos ou assinaturas.
            // A persistência será realizada pelo TransactionMiddleware.

            return CriarResultado(plano);
        }

        private static ReativarPlanoDto CriarResultado(
            Domain.Entities.Saas.Plano plano)
        {
            return new ReativarPlanoDto
            {
                Id = plano.Id,
                Nome = plano.Nome,
                Ativo = plano.Ativo,
                DataAtualizacao = plano.DataAtualizacao
            };
        }
    }
}
