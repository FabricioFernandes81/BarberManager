namespace Application.Publico.Profissionais.Queries;

public record ListarProfissionaisPublicosQuery(
    string Slug,
    Guid ServicoId
);