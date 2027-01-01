using Domain.Entities.Common.Enuns;

namespace Application.Operacional.Agendamentos.DTOs;

public sealed record AgendamentoDetalhesDto(
    Guid Id,
    Guid ClienteId,
    string NomeCliente,
    Guid ProfissionalId,
    string NomeProfissional,
    DateTimeOffset DataHoraInicio,
    DateTimeOffset DataHoraFim,
    StatusAgendamento Status,
    decimal ValorTotal,
    string? Observacoes,
    DateTimeOffset? DataCancelamento,
    string? MotivoCancelamento,
    IReadOnlyList<AgendamentoServicoDetalhesDto> Servicos
);

public sealed record AgendamentoServicoDetalhesDto(
    Guid ServicoId,
    string NomeServico,
    decimal Valor,
    int DuracaoMinutos,
    int Ordem
);