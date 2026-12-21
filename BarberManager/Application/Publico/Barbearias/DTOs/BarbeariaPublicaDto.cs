namespace Application.Publico.Barbearias.DTOs;

public record BarbeariaPublicaDto(
    string NomeFantasia,
    string Slug,
    string Telefone,
    string? LogoUrl
);