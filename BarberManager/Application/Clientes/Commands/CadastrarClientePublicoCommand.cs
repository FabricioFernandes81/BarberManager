
namespace Application.Clientes.Commands;

public sealed record CadastrarClientePublicoCommand(
    string Slug,
    string NomeCompleto,
    string Telefone,
    string Cpf,
    string Email,
    string TokenAutorizacaoPublica,
    Guid ServicoId,
    Guid ProfissionalId,
    DateTimeOffset DataHoraInicio
);
