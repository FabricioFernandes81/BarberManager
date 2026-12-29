
namespace Application.Clientes.DTOs;

public sealed record CadastrarClientePublicoResultadoDto(
    bool Sucesso,
    string Codigo,
    string Mensagem,
    Guid? ClienteId = null,
    bool ClienteExistente = false,
    string? TokenAutorizacaoAgendamento = null,
    DateTime? ExpiraEmUtc = null
);
