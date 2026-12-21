namespace Application.Publico.Profissionais.DTOs;

public record ProfissionalPublicoDto(
    Guid Id,
    string Nome,
    string? Sobrenome,
    string? Foto,
    string? Biografia,
    string? Especialidade,
    decimal AvaliacaoMedia,
    int TotalAvaliacoes,
    bool Destaque,
    decimal? ValorPersonalizado,
    int? DuracaoPersonalizada
);