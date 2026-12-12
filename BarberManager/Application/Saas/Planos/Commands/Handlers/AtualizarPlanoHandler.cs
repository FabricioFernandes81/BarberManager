
using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Interfaces.Empresas;
using Application.Saas.Planos.DTOs;
using Domain.Entities.Saas;

namespace Application.Saas.Planos.Commands.Handlers
{
    public class AtualizarPlanoHandler
        : ICommandHandler<AtualizarPlanoCommand, AtualizarPlanoDto>
    {
        private readonly IRepositórioPlano _repositorioPlano;

        public AtualizarPlanoHandler(
            IRepositórioPlano repositorioPlano)
        {
            _repositorioPlano = repositorioPlano;
        }

        public async Task<AtualizarPlanoDto> Handle(
            AtualizarPlanoCommand command,
            CancellationToken cancellationToken)
        {
            ValidarDados(command);

            // 1. Buscar plano rastreado pelo EF Core.
            var plano = await _repositorioPlano.ObterParaAtualizacaoAsync(
                command.PlanoId,
                cancellationToken);

            if (plano is null)
            {
                throw ErroValidacao("Plano não encontrado.");
            }

            // 2. Impedir edição caso exista qualquer assinatura vinculada.
            var possuiAssinaturas =
                await _repositorioPlano.PossuiAssinaturasAsync(
                    plano.Id,
                    cancellationToken);

            if (possuiAssinaturas)
            {
                throw ErroValidacao(
                    "Este plano possui histórico de assinaturas e não pode ser editado. " +
                    "Você pode desativá-lo para impedir novas assinaturas.");
            }

            // 3. Validar módulos informados.
            var moduloIds = command.ModuloIds
                .Distinct()
                .ToList();

            var modulos = await _repositorioPlano.ObterModulosAtivosAsync(
                moduloIds,
                cancellationToken);

            if (modulos.Count != moduloIds.Count)
            {
                throw ErroValidacao(
                    "Um ou mais módulos informados não existem ou estão inativos.");
            }

            // 4. Atualizar os dados principais.
            plano.Nome = command.Nome.Trim();
            plano.ValorMensal = command.ValorMensal;
            plano.ValorAnual = command.ValorAnual;
            plano.LimiteProfissionais = command.LimiteProfissionais;
            plano.LimiteEmpresas = command.LimiteEmpresas;
            plano.EhTrial = command.EhTrial;
            plano.DuracaoTrialDias = command.DuracaoTrialDias;
            plano.DataAtualizacao = DateTime.UtcNow;

            // 5. Substituir todas as associações de módulos.
            plano.Modulos.Clear();

            foreach (var modulo in modulos)
            {
                plano.Modulos.Add(new PlanoModulo
                {
                    PlanoId = plano.Id,
                    ModuloId = modulo.Id
                });
            }

            // 6. O TransactionMiddleware controla a persistência.
            return new AtualizarPlanoDto
            {
                Id = plano.Id,
                Nome = plano.Nome,
                ValorMensal = plano.ValorMensal,
                ValorAnual = plano.ValorAnual,
                LimiteProfissionais = plano.LimiteProfissionais,
                LimiteEmpresas = plano.LimiteEmpresas,
                EhTrial = plano.EhTrial,
                DuracaoTrialDias = plano.DuracaoTrialDias,
                ModuloIds = moduloIds
            };
        }

        private static void ValidarDados(
            AtualizarPlanoCommand command)
        {
            var erros = new List<string>();

            if (command.PlanoId == Guid.Empty)
                erros.Add("O identificador do plano é obrigatório.");

            if (string.IsNullOrWhiteSpace(command.Nome))
                erros.Add("O nome do plano é obrigatório.");

            if (command.ValorMensal < 0)
                erros.Add("O valor mensal não pode ser negativo.");

            if (command.ValorAnual < 0)
                erros.Add("O valor anual não pode ser negativo.");

            if (command.LimiteProfissionais <= 0)
                erros.Add("O limite de profissionais deve ser maior que zero.");

            if (command.LimiteEmpresas <= 0)
                erros.Add("O limite de empresas deve ser maior que zero.");

            if (command.ModuloIds is null)
                erros.Add("A lista de módulos deve ser informada.");

            if (command.EhTrial)
            {
                if (command.ValorMensal != 0m ||
                    command.ValorAnual != 0m)
                {
                    erros.Add(
                        "Planos Trial devem possuir valores mensal e anual iguais a zero.");
                }

                if (command.DuracaoTrialDias <= 0)
                {
                    erros.Add(
                        "A duração do Trial deve ser maior que zero.");
                }
            }
            else
            {
                if (command.DuracaoTrialDias != 0)
                {
                    erros.Add(
                        "Planos comerciais não devem possuir duração de Trial.");
                }

                if (command.ValorMensal <= 0 ||
                    command.ValorAnual <= 0)
                {
                    erros.Add(
                        "Planos comerciais devem possuir valores mensal e anual maiores que zero.");
                }
            }

            if (erros.Count > 0)
                throw new CustomValidationException(erros);
        }

        private static CustomValidationException ErroValidacao(
            string mensagem)
        {
            return new CustomValidationException(
                new[] { mensagem });
        }
    }
}
