using Application.Common.Middlewares.Handler;
using Application.Interfaces.Empresas;
using Application.Publico.Barbearias.DTOs;

namespace Application.Publico.Barbearias.Queries.Handlers;

public class ObterBarbeariaPublicaHandler
    : IQueryHandler<
        ObterBarbeariaPublicaQuery,
        BarbeariaPublicaDto?>
{
    private readonly IRepositorioBarbeariaPublica _repositorio;

    public ObterBarbeariaPublicaHandler(
        IRepositorioBarbeariaPublica repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<BarbeariaPublicaDto?> Handle(
        ObterBarbeariaPublicaQuery query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.Slug))
            return null;

        return await _repositorio.ObterPorSlugAsync(
            query.Slug.Trim(),
            cancellationToken);
    }
}