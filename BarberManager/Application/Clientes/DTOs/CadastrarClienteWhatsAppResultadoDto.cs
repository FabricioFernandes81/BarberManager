
namespace Application.Clientes.DTOs;

public sealed record CadastrarClienteWhatsAppResultadoDto(
    bool Sucesso,
    string Codigo,
    string Mensagem,
    Guid? ClienteId = null,
    bool ClienteExistente = false
);
