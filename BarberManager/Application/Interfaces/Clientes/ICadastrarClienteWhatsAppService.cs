
using Application.Clientes.Commands;
using Application.Clientes.DTOs;

namespace Application.Interfaces.Clientes;

public interface ICadastrarClienteWhatsAppService
{
    Task<CadastrarClienteWhatsAppResultadoDto> CadastrarAsync(
        CadastrarClienteWhatsAppCommand command,
        CancellationToken cancellationToken);
}
