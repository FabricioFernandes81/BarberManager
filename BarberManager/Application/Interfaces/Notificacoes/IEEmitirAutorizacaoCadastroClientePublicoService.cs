using Application.Operacional.Notificacoes.DTOs;

namespace Application.Interfaces.Notificacoes;

public interface IEmitirAutorizacaoCadastroClientePublicoService
{
    Task<EmitirAutorizacaoCadastroClientePublicoResultadoDto>
        EmitirAsync(
            Guid empresaId,
            Guid desafioId,
            string codigo,
            CancellationToken cancellationToken);
}