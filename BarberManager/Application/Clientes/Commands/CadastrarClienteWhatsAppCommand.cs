namespace Application.Clientes.Commands;

public sealed record CadastrarClienteWhatsAppCommand(
    string InstanceName,
    string Telefone,
    string NomeCompleto,
    string Cpf,
    DateTime DataNascimento
);