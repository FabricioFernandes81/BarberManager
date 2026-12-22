using Application.Clientes.Commands;
using Application.Clientes.DTOs;

namespace Application.Interfaces.Clientes;

public interface ICadastrarClientePublicoService
{
    Task<CadastrarClientePublicoResultadoDto> CadastrarAsync(
        CadastrarClientePublicoCommand command,
        CancellationToken cancellationToken);
}