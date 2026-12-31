namespace Application.Autenticacao.DTOs;

public sealed record EmpresaDisponivelLoginDto(
    Guid EmpresaId,
    string NomeFantasia,
    string Slug,
    string? LogoUrl);