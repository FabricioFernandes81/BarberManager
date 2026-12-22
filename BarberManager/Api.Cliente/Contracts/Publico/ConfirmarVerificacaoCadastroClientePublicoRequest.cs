namespace Api.Cliente.Contracts.Publico;

public sealed record ConfirmarVerificacaoCadastroClientePublicoRequest(
    Guid DesafioId,
    string Codigo);