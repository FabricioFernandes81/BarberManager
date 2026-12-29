
namespace Api.Cliente.Contracts.Publico;

public sealed record CadastrarClientePublicoRequest(
    string NomeCompleto,
    string Telefone,
    string Cpf,
    string Email,
    string TokenAutorizacaoPublica,
    Guid ServicoId,
    Guid ProfissionalId,
    DateTimeOffset DataHoraInicio
);
