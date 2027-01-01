using Domain.Entities.Agendamentos;

namespace Application.Interfaces.Agendamentos;

public interface IAutorizadorAgendamentoService
{
    Task ValidarAcessoAsync(
        Agendamento agendamento,
        CancellationToken cancellationToken);
}