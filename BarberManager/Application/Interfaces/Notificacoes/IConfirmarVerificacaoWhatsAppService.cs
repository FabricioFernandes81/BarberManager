using Application.Operacional.Notificacoes.DTOs;

namespace Application.Interfaces.Notificacoes;

public interface IConfirmarVerificacaoWhatsAppService
{
    Task<ConfirmarVerificacaoWhatsAppResultadoDto> ConfirmarAsync(
        Guid empresaId,
        Guid desafioId,
        string codigo,
        CancellationToken cancellationToken);
}