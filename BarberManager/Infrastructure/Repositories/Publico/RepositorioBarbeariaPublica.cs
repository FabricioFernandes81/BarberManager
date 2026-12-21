using Application.Interfaces.Empresas;
using Application.Publico.Barbearias.DTOs;
using Domain.Entities.Common.Enuns;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Publico;

public class RepositorioBarbeariaPublica
    : IRepositorioBarbeariaPublica
{
    private readonly BarbeariaSaasDbContext _dbContext;

    public RepositorioBarbeariaPublica(
        BarbeariaSaasDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<BarbeariaPublicaDto?> ObterPorSlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Empresas
            .AsNoTracking()
            .Where(empresa =>
                empresa.Slug == slug &&
                empresa.Ativa == StatusGeral.Ativo &&
                empresa.DataBloqueio == null)
            .Select(empresa => new BarbeariaPublicaDto(
                empresa.NomeFantasia,
                empresa.Slug,
                empresa.Telefone,
                empresa.LogoUrl
            ))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Guid?> ObterEmpresaIdAtivaPorSlugAsync(
    string slug,
    CancellationToken cancellationToken = default)
    {
        return await _dbContext.Empresas
            .AsNoTracking()
            .Where(empresa =>
                empresa.Slug == slug &&
                empresa.Ativa == StatusGeral.Ativo &&
                empresa.DataBloqueio == null)
            .Select(empresa => (Guid?)empresa.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }
}