namespace Application.Publico.Agendamentos.Queries;

public sealed record ObterDisponibilidadePublicaQuery(
    string Slug,
    Guid ProfissionalId,
    Guid ServicoId,
    DateOnly Data
);