using Application.Common.Middlewares.Handler;
using Application.Interfaces.Empresas;
using Application.Interfaces.Profissionais;
using Application.Interfaces.Servicos;
using Application.Publico.Profissionais.DTOs;
using Domain.Entities.Common.Enuns;

namespace Application.Publico.Profissionais.Queries.Handlers;

public class ListarProfissionaisPublicosHandler
    : IQueryHandler<
        ListarProfissionaisPublicosQuery,
        IReadOnlyCollection<ProfissionalPublicoDto>?>
{
    private readonly IRepositorioBarbeariaPublica _repositorioBarbearia;
    private readonly IRepositorioServico _repositorioServico;
    private readonly IRepositorioProfissionais _repositorioProfissionais;

    public ListarProfissionaisPublicosHandler(
        IRepositorioBarbeariaPublica repositorioBarbearia,
        IRepositorioServico repositorioServico,
        IRepositorioProfissionais repositorioProfissionais)
    {
        _repositorioBarbearia = repositorioBarbearia;
        _repositorioServico = repositorioServico;
        _repositorioProfissionais = repositorioProfissionais;
    }

    public async Task<IReadOnlyCollection<ProfissionalPublicoDto>?> Handle(
        ListarProfissionaisPublicosQuery query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.Slug) ||
            query.ServicoId == Guid.Empty)
        {
            return null;
        }

        var empresaId =
            await _repositorioBarbearia.ObterEmpresaIdAtivaPorSlugAsync(
                query.Slug.Trim(),
                cancellationToken);

        if (!empresaId.HasValue)
            return null;

        // Confirma que o serviço pertence à empresa
        // e está disponível para agendamento online.
        var servico = await _repositorioServico.ObterPorIdAsync(
            empresaId.Value,
            query.ServicoId,
            cancellationToken);

        if (servico is null ||
            servico.Ativo != StatusGeral.Ativo ||
            !servico.PermiteAgendamentoOnline)
        {
            return null;
        }

        var profissionais =
            await _repositorioProfissionais.ListarParaAgendamentoWhatsAppAsync(
                empresaId.Value,
                query.ServicoId,
                cancellationToken);

        return profissionais.Select(profissional =>
        {
            var vinculo = profissional.Servicos
                .FirstOrDefault(x =>
                    x.EmpresaId == empresaId.Value &&
                    x.ServicoId == query.ServicoId &&
                    x.Ativo == StatusGeral.Ativo);

            return new ProfissionalPublicoDto(
                profissional.Id,
                profissional.Nome,
                profissional.Sobrenome,
                profissional.Foto,
                profissional.Biografia,
                profissional.Especialidade,
                profissional.AvaliacaoMedia,
                profissional.TotalAvaliacoes,
                profissional.Destaque,
                vinculo?.ValorPersonalizado,
                vinculo?.DuracaoPersonalizada
            );
        }).ToList();
    }
}