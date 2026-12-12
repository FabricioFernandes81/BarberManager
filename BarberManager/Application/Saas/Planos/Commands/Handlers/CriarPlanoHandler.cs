
using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Interfaces.Empresas;
using Application.Saas.Planos.Commands;
using Application.Saas.Planos.DTOs;
using Domain.Entities.Common.Enuns;
using Domain.Entities.Saas;

namespace Application.Saas.Planos.Commands.Handlers
{
    public class CriarPlanoHandler
        : ICommandHandler<CriarPlanoCommand, CriarPlanoDto>
    {
        private readonly IRepositórioPlano _repositorioPlano;

        public CriarPlanoHandler(
            IRepositórioPlano repositorioPlano)
        {
            _repositorioPlano = repositorioPlano;
        }

        public async Task<CriarPlanoDto> Handle(
            CriarPlanoCommand command,
            CancellationToken cancellationToken)
        {
            ValidarCommand(command);

            var nome = command.Nome.Trim();

            if (await _repositorioPlano.ExisteNomeAsync(
                nome,
                cancellationToken))
            {
                throw Erro("Já existe um plano cadastrado com esse nome.");
            }

            var idsModulos = command.ModulosIds
                .Distinct()
                .ToList();

            if (idsModulos.Count != command.ModulosIds.Count)
            {
                throw Erro("Existem módulos duplicados na seleção.");
            }

            var modulos = await _repositorioPlano.ObterModulosAtivosAsync(
                idsModulos,
                cancellationToken);

            if (modulos.Count != idsModulos.Count)
            {
                throw Erro(
                    "Um ou mais módulos informados não existem ou estão inativos.");
            }

            var plano = new Plano
            {
                Nome = nome,
                ValorMensal = command.ValorMensal,
                ValorAnual = command.ValorAnual,
                LimiteProfissionais = command.LimiteProfissionais,
                LimiteEmpresas = command.LimiteEmpresas,
                EhTrial = command.EhTrial,
                DuracaoTrialDias = command.EhTrial
                    ? command.DuracaoTrialDias
                    : 0,
                Ativo = StatusGeral.Ativo,
                Modulos = modulos.Select(modulo => new PlanoModulo
                {
                    ModuloId = modulo.Id
                }).ToList()
            };

            await _repositorioPlano.AdicionarAsync(
                plano,
                cancellationToken);

            return new CriarPlanoDto
            {
                Id = plano.Id,
                Nome = plano.Nome,
                ValorMensal = plano.ValorMensal,
                ValorAnual = plano.ValorAnual,
                LimiteProfissionais = plano.LimiteProfissionais,
                LimiteEmpresas = plano.LimiteEmpresas,
                EhTrial = plano.EhTrial,
                DuracaoTrialDias = plano.DuracaoTrialDias,
                Ativo = plano.Ativo.ToString(),
                ModulosIds = idsModulos
            };
        }

        private static void ValidarCommand(
            CriarPlanoCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.Nome))
                throw Erro("O nome do plano é obrigatório.");

            if (command.ValorMensal < 0 ||
                command.ValorAnual < 0)
            {
                throw Erro("Os valores do plano não podem ser negativos.");
            }

            if (command.LimiteProfissionais <= 0)
                throw Erro("O limite de profissionais deve ser maior que zero.");

            if (command.LimiteEmpresas <= 0)
                throw Erro("O limite de empresas deve ser maior que zero.");

            if (command.ModulosIds is null ||
                command.ModulosIds.Count == 0)
            {
                throw Erro("Selecione pelo menos um módulo para o plano.");
            }

            if (command.ModulosIds.Any(id => id == Guid.Empty))
                throw Erro("A seleção contém um identificador de módulo inválido.");

            if (command.EhTrial)
            {
                if (command.ValorMensal != 0 ||
                    command.ValorAnual != 0)
                {
                    throw Erro("Planos Trial devem possuir valores mensal e anual iguais a zero.");
                }

                if (command.DuracaoTrialDias <= 0)
                    throw Erro("A duração do Trial deve ser maior que zero.");
            }
            else
            {
                if (command.ValorMensal <= 0)
                    throw Erro("Planos comerciais devem possuir valor mensal maior que zero.");

                if (command.DuracaoTrialDias != 0)
                    throw Erro("Planos comerciais não devem possuir duração de Trial.");
            }
        }

        private static CustomValidationException Erro(
            string mensagem)
        {
            return new CustomValidationException(
                new[] { mensagem });
        }
    }
}
