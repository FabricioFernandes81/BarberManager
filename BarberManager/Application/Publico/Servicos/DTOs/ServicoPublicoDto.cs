namespace Application.Publico.Servicos.DTOs;

public record ServicoPublicoDto(
    Guid Id,
    string Nome,
    string? Descricao,
    decimal Valor,
    int DuracaoMinutos,
    CategoriaServicoPublicaDto Categoria
);