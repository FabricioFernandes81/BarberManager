using Application.Operacional.Agendamentos.DTOs;

namespace Application.Interfaces.Agendamentos;

public interface IDisponibilidadeAgendaService
{
    Task<DisponibilidadeAgendaDto> ObterAsync(
        Guid empresaId,
        Guid profissionalId,
        IReadOnlyCollection<Guid> servicoIds,
        DateOnly data,
        CancellationToken cancellationToken);
}