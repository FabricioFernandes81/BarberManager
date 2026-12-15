namespace Application.Saas.Roles.DTOs;

public sealed record RoleSaasAtualizadaDto(
    Guid Id,
    string Nome,
    string? Descricao,
    bool Ativo,
    int QuantidadePermissoes
);