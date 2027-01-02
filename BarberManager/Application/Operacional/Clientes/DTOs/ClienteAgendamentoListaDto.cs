namespace Application.Operacional.Clientes.DTOs;

public sealed record ClienteAgendamentoListaDto(
    Guid Id,
    string Nome,
    string? Sobrenome,
    string? Cpf
);