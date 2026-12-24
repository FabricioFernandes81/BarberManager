using Application.Saas.Notificacoes.DTOs;

namespace Application.Interfaces.Notificacoes;

public interface IConfirmarVerificacaoClienteService
{
    Task<ConfirmarVerificacaoClienteResultadoDto> ConfirmarAsync(
        Guid desafioId,
        string codigo,
        CancellationToken cancellationToken);
}