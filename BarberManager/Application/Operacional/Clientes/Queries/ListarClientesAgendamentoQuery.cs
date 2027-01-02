namespace Application.Operacional.Clientes.Queries;

public sealed record ListarClientesAgendamentoQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? SearchTerm = null
);