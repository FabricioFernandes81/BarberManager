using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Interfaces.Empresas;
using Application.Saas.Assinaturas.DTOs;
using Domain.Entities.Common.Enuns;
using Domain.Entities.Saas;

namespace Application.Saas.Assinaturas.Commands.Handlers
{
    public class AlterarPlanoAssinaturaHandler
        : ICommandHandler<AlterarPlanoAssinaturaCommand, AlterarPlanoAssinaturaDto>
    {
        private readonly IRepositorioAssinatura _repositorioAssinatura;
        private readonly IRepositorioFatura _repositorioFatura;

        public AlterarPlanoAssinaturaHandler(
            IRepositorioAssinatura repositorioAssinatura,
            IRepositorioFatura repositorioFatura)
        {
            _repositorioAssinatura = repositorioAssinatura;
            _repositorioFatura = repositorioFatura;
        }

        public async Task<AlterarPlanoAssinaturaDto> Handle(
            AlterarPlanoAssinaturaCommand command,
            CancellationToken cancellationToken)
        {
            ValidarCommand(command);

            var assinatura = await _repositorioAssinatura
    .ObterParaOperacaoComBloqueioAsync(
        command.AssinaturaId,
        cancellationToken);

            if (assinatura is null)
                throw Erro("Assinatura não encontrada.");

            if (assinatura.Trial)
                throw Erro("Não é permitido alterar o plano durante o Trial.");

            if (assinatura.Ativa is StatusAssinaturaCliente.Cancelada
                or StatusAssinaturaCliente.Expirada
                or StatusAssinaturaCliente.Suspensa)
            {
                throw Erro(
                    "Não é possível alterar o plano de uma assinatura cancelada, expirada ou suspensa.");
            }

            if (assinatura.PlanoId == command.PlanoId)
                throw Erro("O plano solicitado já é o plano atual.");

            var planoNovo = await _repositorioAssinatura
                .ObterPlanoAtivoAsync(
                    command.PlanoId,
                    cancellationToken);

            if (planoNovo is null)
                throw Erro("O plano solicitado não existe ou está inativo.");

            if (planoNovo.EhTrial)
                throw Erro("Não é permitido migrar uma assinatura comercial para um plano Trial.");

            var valorSolicitado = assinatura.PeriodicidadeCobranca switch
            {
                PeriodicidadeCobranca.Mensal => planoNovo.ValorMensal,

                PeriodicidadeCobranca.Anual => decimal.Round(
                    planoNovo.ValorAnual * 12m,
                    2,
                    MidpointRounding.AwayFromZero),

                _ => throw Erro("Periodicidade de cobrança não suportada.")
            };

            if (valorSolicitado <= 0)
                throw Erro("O plano solicitado não possui preço válido para a periodicidade da assinatura.");

            // Identifica o último período já emitido.
            var ultimoPeriodoFaturado =
                await _repositorioFatura.ObterUltimoPeriodoFaturadoAsync(
                    assinatura.Id,
                    cancellationToken);

            // A efetivação nunca pode ocorrer antes do próximo ciclo
            // ainda não faturado.
            var dataEfetivacao = assinatura.DataVencimento.Date;

            if (ultimoPeriodoFaturado.HasValue &&
                ultimoPeriodoFaturado.Value.Date > dataEfetivacao)
            {
                dataEfetivacao = ultimoPeriodoFaturado.Value.Date;
            }

            // Substitui a solicitação pendente anterior.
            var alteracaoAnterior = await _repositorioAssinatura
                .ObterAlteracaoPendenteAsync(
                    assinatura.Id,
                    cancellationToken);

            var substituiuAnterior = alteracaoAnterior is not null;


            if (alteracaoAnterior is not null &&
    alteracaoAnterior.PlanoSolicitadoId == planoNovo.Id)
            {
                return new AlterarPlanoAssinaturaDto
                {
                    AlteracaoId = alteracaoAnterior.Id,
                    AssinaturaId = assinatura.Id,

                    PlanoAtualId = assinatura.PlanoId,
                    PlanoAtual = assinatura.Plano.Nome,

                    PlanoSolicitadoId = planoNovo.Id,
                    PlanoSolicitado = planoNovo.Nome,

                    ValorAtual = assinatura.Valor,
                    ValorSolicitado = alteracaoAnterior.ValorSolicitado,

                    DataEfetivacaoPrevista =
                        alteracaoAnterior.DataEfetivacaoPrevista,

                    SubstituiuAlteracaoAnterior = false,

                    Status = alteracaoAnterior.Status.ToString()
                };
            }
            if (alteracaoAnterior is not null)
            {
                alteracaoAnterior.Status = StatusAlteracaoPlano.Substituida;
            }

            var agora = DateTime.UtcNow;

            var alteracao = new AlteracaoPlanoAssinatura
            {
                AssinaturaId = assinatura.Id,

                PlanoAnteriorId = assinatura.PlanoId,
                PlanoSolicitadoId = planoNovo.Id,

                ValorAnterior = assinatura.Valor,
                ValorSolicitado = valorSolicitado,

                DataSolicitacao = agora,
                DataEfetivacaoPrevista = dataEfetivacao,

                Status = StatusAlteracaoPlano.Pendente
            };

            assinatura.PlanoIdPendente = planoNovo.Id;
            assinatura.ValorPendente = valorSolicitado;
            assinatura.DataEfetivacaoPlano = dataEfetivacao;

            await _repositorioAssinatura.AdicionarAlteracaoPlanoAsync(
                alteracao,
                cancellationToken);

            return new AlterarPlanoAssinaturaDto
            {
                AlteracaoId = alteracao.Id,
                AssinaturaId = assinatura.Id,

                PlanoAtualId = assinatura.PlanoId,
                PlanoAtual = assinatura.Plano.Nome,

                PlanoSolicitadoId = planoNovo.Id,
                PlanoSolicitado = planoNovo.Nome,

                ValorAtual = assinatura.Valor,
                ValorSolicitado = valorSolicitado,

                DataEfetivacaoPrevista = dataEfetivacao,

                SubstituiuAlteracaoAnterior = substituiuAnterior,

                Status = StatusAlteracaoPlano.Pendente.ToString()
            };
        }

        private static void ValidarCommand(
            AlterarPlanoAssinaturaCommand command)
        {
            if (command.AssinaturaId == Guid.Empty)
                throw Erro("Identificador da assinatura inválido.");

            if (command.PlanoId == Guid.Empty)
                throw Erro("Identificador do plano inválido.");
        }

        private static CustomValidationException Erro(string mensagem)
        {
            return new CustomValidationException(new[] { mensagem });
        }
    }
}