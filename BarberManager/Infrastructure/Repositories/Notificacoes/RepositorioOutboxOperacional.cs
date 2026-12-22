using Application.Interfaces.Notificacoes;
using Domain.Entities.Common;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Notificacoes;

public sealed class RepositorioOutboxOperacional
    : IRepositorioOutboxOperacional
{
    private readonly BarbeariaOperacionalDbContext _context;

    public RepositorioOutboxOperacional(
        BarbeariaOperacionalDbContext context)
    {
        _context = context;
    }

    public async Task<OutboxOperacionalMessage?> ObterPorIdAsync(
        Guid outboxEventId,
        CancellationToken cancellationToken)
    {
        if (outboxEventId == Guid.Empty)
            throw new ArgumentException(
                "Identificador do evento inválido.");

        return await _context.OutboxMessages
            .AsNoTracking()
            .SingleOrDefaultAsync(
                x => x.Id == outboxEventId,
                cancellationToken);
    }
}