
using Application.Interfaces.Financeiro;
using Domain.Entities.Common;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Infrastructure.Notifications;

public sealed class OutboxOperacionalWriter
    : IOutboxOperacionalWriter
{
    private readonly BarbeariaOperacionalDbContext _context;
    private readonly ILogger<OutboxOperacionalWriter> _logger;
    public OutboxOperacionalWriter(
        BarbeariaOperacionalDbContext context,
    ILogger<OutboxOperacionalWriter> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task AdicionarAsync<TPayload>(
        Guid empresaId,
        Guid aggregateId,
        string eventType,
        string targetWorkflow,
        TPayload payload,
        CancellationToken cancellationToken = default,
        DateTimeOffset? scheduledAtUtc = null)
    {
        if (empresaId == Guid.Empty)
            throw new ArgumentException(
                "A empresa do evento é obrigatória.",
                nameof(empresaId));

        if (aggregateId == Guid.Empty)
            throw new ArgumentException(
                "O agregado de origem é obrigatório.",
                nameof(aggregateId));

        ArgumentException.ThrowIfNullOrWhiteSpace(eventType);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetWorkflow);
        ArgumentNullException.ThrowIfNull(payload);

        var agora = DateTime.UtcNow;

        var dataProgramada = scheduledAtUtc?
            .UtcDateTime ?? agora;

        if (dataProgramada < agora)
            throw new ArgumentException(
                "A data programada não pode estar no passado.",
                nameof(scheduledAtUtc));

        var eventoExistente = await _context.OutboxMessages
            .AnyAsync(x =>
                x.EmpresaId == empresaId &&
                x.AggregateId == aggregateId &&
                x.EventType == eventType &&
                x.TargetWorkflow == targetWorkflow,
                cancellationToken);

        if (eventoExistente)
        {
            _logger.LogWarning(
                "[OUTBOX] Evento já existente. " +
                "EventType: {EventType}, AggregateId: {AggregateId}",
                eventType,
                aggregateId);

            return;
        }

        var mensagem = new OutboxOperacionalMessage
        {
            EmpresaId = empresaId,
            AggregateId = aggregateId,
            EventType = eventType,
            TargetWorkflow = targetWorkflow,

            Payload = JsonSerializer.Serialize(
                payload,
                new JsonSerializerOptions(
                    JsonSerializerDefaults.Web)),

            Status = OutboxMessageStatus.Pendente,

            Attempts = 0,
            OccurredAtUtc = agora,
            NextAttemptAtUtc = dataProgramada
        };

        await _context.OutboxMessages.AddAsync(
            mensagem,
            cancellationToken);

        _logger.LogInformation(
    "[OUTBOX] Evento adicionado ao ChangeTracker. " +
    "EventType: {EventType}, AggregateId: {AggregateId}, " +
    "State: {State}, ContextId: {ContextId}",
    eventType,
    aggregateId,
    _context.Entry(mensagem).State,
    _context.ContextId.InstanceId);
    }
}
