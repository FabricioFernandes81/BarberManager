namespace Application.Operacional.Clientes.DTOs;

public sealed record ListarClientesAgendamentoDto(
    IReadOnlyCollection<ClienteAgendamentoListaDto> Itens,
    int Pagina,
    int TamanhoPagina,
    int TotalRegistros,
    int TotalPaginas
);