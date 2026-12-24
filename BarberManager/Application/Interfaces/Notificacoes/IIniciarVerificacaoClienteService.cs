
using Application.Operacional.Notificacoes.DTOs;

namespace Application.Interfaces.Notificacoes;

public interface IIniciarVerificacaoClienteService
{
    Task<IniciarVerificacaoWhatsAppResultadoDto> IniciarAsync(
        string telefoneE164,
        CancellationToken cancellationToken);
}
