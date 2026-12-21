using Application.Common.Middlewares.Handler;
using Application.Interfaces.Empresas;
using Application.Interfaces.Servicos;
using Application.Publico.Servicos.DTOs;
using Application.Publico.Servicos.Queries;

namespace Application.Publico.Servicos.Queries.Handlers;

public class ListarServicosPublicosHandler
    : IQueryHandler<
        ListarServicosPublicosQuery,
        IReadOnlyCollection<ServicoPublicoDto>?>
{
    private readonly IRepositorioBarbeariaPublica _repositorioBarbearia;
    private readonly IRepositorioServico _repositorioServico;

    public ListarServicosPublicosHandler(
        IRepositorioBarbeariaPublica repositorioBarbearia,
        IRepositorioServico repositorioServico)
    {
        _repositorioBarbearia = repositorioBarbearia;
        _repositorioServico = repositorioServico;
    }

    public async Task<IReadOnlyCollection<ServicoPublicoDto>?> Handle(
        ListarServicosPublicosQuery query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.Slug))
            return null;

        var empresaId =
            await _repositorioBarbearia.ObterEmpresaIdAtivaPorSlugAsync(
                query.Slug.Trim(),
                cancellationToken);

        if (!empresaId.HasValue)
            return null;

        var servicos =
            await _repositorioServico.ListarDisponiveisAgendamentoOnlineAsync(
                empresaId.Value,
                cancellationToken);

        return servicos.Select(servico =>
            new ServicoPublicoDto(
                servico.Id,
                servico.Nome,
                servico.Descricao,
                servico.Valor,
                servico.DuracaoMinutos,
                new CategoriaServicoPublicaDto(
                    servico.CategoriaServico.Nome,
                    servico.CategoriaServico.Cor,
                    servico.CategoriaServico.Icone
                )
            )).ToList();
    }
}