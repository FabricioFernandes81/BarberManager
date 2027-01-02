using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Common.Tenancy;
using Application.Interfaces.Clientes;
using Application.Operacional.Clientes.DTOs;

namespace Application.Operacional.Clientes.Queries.Handlers;

public sealed class ListarClientesAgendamentoHandler
    : IQueryHandler<
        ListarClientesAgendamentoQuery,
        ListarClientesAgendamentoDto>
{
    private readonly ITenantContext _tenantContext;
    private readonly IRepositorioCliente _repositorio;

    public ListarClientesAgendamentoHandler(
        ITenantContext tenantContext,
        IRepositorioCliente repositorio)
    {
        _tenantContext = tenantContext;
        _repositorio = repositorio;
    }

    public async Task<ListarClientesAgendamentoDto> Handle(
        ListarClientesAgendamentoQuery query,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsAvailable ||
            _tenantContext.EmpresaId == Guid.Empty)
        {
            throw new UnauthorizedAccessException(
                "Não foi possível identificar a empresa do usuário.");
        }

        if (query.PageNumber < 1)
        {
            throw new CustomValidationException(
                new[] { "A página deve ser maior que zero." });
        }

        if (query.PageSize < 1 || query.PageSize > 100)
        {
            throw new CustomValidationException(
                new[] { "O tamanho da página deve estar entre 1 e 100." });
        }

        var (clientes, totalRegistros) =
            await _repositorio.ListarPorEmpresaAsync(
                _tenantContext.EmpresaId,
                query.PageNumber,
                query.PageSize,
                query.SearchTerm,
                cancellationToken);

        var itens = clientes
            .Select(c => new ClienteAgendamentoListaDto(
                c.Id,
                c.Nome,
                c.Sobrenome,
                c.Cpf))
            .ToArray();

        var totalPaginas = (int)Math.Ceiling(
            totalRegistros / (double)query.PageSize);

        return new ListarClientesAgendamentoDto(
            itens,
            query.PageNumber,
            query.PageSize,
            totalRegistros,
            totalPaginas);
    }
}