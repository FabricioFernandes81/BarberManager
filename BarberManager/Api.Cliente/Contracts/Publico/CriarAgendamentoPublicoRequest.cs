
namespace Api.Cliente.Contracts.Publico;

public sealed record CriarAgendamentoPublicoRequest(
    string TokenAutorizacaoAgendamento,
    string? Observacoes
);
