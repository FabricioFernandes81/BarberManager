using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Common.Tenancy;
using Application.Interfaces.Profissionais;
using Application.Interfaces.Servicos;
using Application.Operacional.Profissionais.Commands;
using Application.Operacional.Profissionais.DTOs;
using Domain.Entities.Common.Enuns;
using Domain.Entities.Servicos;

namespace Application.Operacional.Profissionais.Commands.Handlers
{
    public sealed class GerenciarServicosProfissionalHandler
        : ICommandHandler<GerenciarServicosProfissionalCommand, bool>
    {
        private readonly ITenantContext _tenantContext;
        private readonly IRepositorioProfissionais _repositorioProfissionais;
        private readonly IRepositorioServico _repositorioServico;

        public GerenciarServicosProfissionalHandler(
            ITenantContext tenantContext,
            IRepositorioProfissionais repositorioProfissionais,
            IRepositorioServico repositorioServico)
        {
            _tenantContext = tenantContext;
            _repositorioProfissionais = repositorioProfissionais;
            _repositorioServico = repositorioServico;
        }

        public async Task<bool> Handle(
            GerenciarServicosProfissionalCommand command,
            CancellationToken cancellationToken)
        {
            // 1. Validar o contexto da empresa.
            if (!_tenantContext.IsAvailable ||
                _tenantContext.EmpresaId == Guid.Empty)
            {
                throw new UnauthorizedAccessException(
                    "Não foi possível identificar a empresa do usuário.");
            }

            var erros = new List<string>();

            if (command.ProfissionalId == Guid.Empty)
                erros.Add("O profissional informado é inválido.");

            var servicosInformados = command.Servicos?.ToArray()
                ?? Array.Empty<GerenciarServicosProfissionalDto>();

            // 2. Validar os dados dos vínculos.
            foreach (var servico in servicosInformados)
            {
                if (servico.ServicoId == Guid.Empty)
                    erros.Add("Um dos serviços informados possui ID inválido.");

                if (servico.ValorPersonalizado < 0)
                    erros.Add(
                        "O valor personalizado não pode ser negativo.");

                if (servico.DuracaoPersonalizada.HasValue &&
                    servico.DuracaoPersonalizada.Value <= 0)
                {
                    erros.Add(
                        "A duração personalizada deve ser maior que zero.");
                }
            }

            var idsServicos = servicosInformados
                .Select(s => s.ServicoId)
                .ToArray();

            if (idsServicos.Distinct().Count() != idsServicos.Length)
            {
                erros.Add("A lista contém serviços duplicados.");
            }

            if (erros.Count > 0)
                throw new CustomValidationException(erros);

            cancellationToken.ThrowIfCancellationRequested();

            var empresaId = _tenantContext.EmpresaId;

            // 3. Buscar profissional com tracking.
            var profissional = await _repositorioProfissionais
                .ObterPorIdAsync(
                    empresaId,
                    command.ProfissionalId,
                    cancellationToken,
                    rastrearAlteracoes: true);

            if (profissional is null)
            {
                throw new CustomValidationException(
                    new[]
                    {
                        "Profissional não encontrado nesta empresa."
                    });
            }

            // 4. Validar os serviços em uma única consulta.
            var servicosValidos = await _repositorioServico
                .ObterPorIdsAsync(
                    empresaId,
                    idsServicos,
                    cancellationToken);

            if (servicosValidos.Count != idsServicos.Length)
            {
                throw new CustomValidationException(
                    new[]
                    {
                        "Um ou mais serviços não existem, estão inativos ou não pertencem a esta empresa."
                    });
            }

            // 5. Criar um índice dos vínculos existentes.
            var vinculosExistentes = profissional.Servicos
                .ToDictionary(v => v.ServicoId);

            var idsMantidos = new HashSet<Guid>(idsServicos);

            // 6. Atualizar ou criar vínculos.
            foreach (var servicoInput in servicosInformados)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (vinculosExistentes.TryGetValue(
                    servicoInput.ServicoId,
                    out var vinculoExistente))
                {
                    // Atualiza e reativa o vínculo existente.
                    vinculoExistente.ValorPersonalizado =
                        servicoInput.ValorPersonalizado;

                    vinculoExistente.DuracaoPersonalizada =
                        servicoInput.DuracaoPersonalizada;

                    vinculoExistente.Ativo = StatusGeral.Ativo;
                    vinculoExistente.DataAtualizacao = DateTime.UtcNow;
                }
                else
                {
                    // Cria um novo vínculo.
                    profissional.Servicos.Add(
                        new ProfissionalServicos
                        {
                            EmpresaId = empresaId,
                            ProfissionalId = profissional.Id,
                            ServicoId = servicoInput.ServicoId,
                            ValorPersonalizado =
                                servicoInput.ValorPersonalizado,
                            DuracaoPersonalizada =
                                servicoInput.DuracaoPersonalizada,
                            DataVinculo = DateTime.UtcNow,
                            Ativo = StatusGeral.Ativo
                        });
                }
            }

            // 7. Desativar vínculos omitidos da lista.
            foreach (var vinculo in profissional.Servicos)
            {
                if (!idsMantidos.Contains(vinculo.ServicoId) &&
                    vinculo.Ativo != StatusGeral.Inativo)
                {
                    vinculo.Ativo = StatusGeral.Inativo;
                    vinculo.DataAtualizacao = DateTime.UtcNow;
                }
            }

            // 8. O TransactionMiddleware fará a persistência.
            return true;
        }
    }
}