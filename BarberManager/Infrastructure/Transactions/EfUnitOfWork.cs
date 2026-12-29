using Application.Common;
using Application.Common.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Transactions;

public sealed class EfUnitOfWork<TContext> : IUnitOfWork
    where TContext : DbContext
{
    private readonly TContext _context;
    private IDbContextTransaction? _transaction;
    private readonly ILogger<EfUnitOfWork<TContext>> _logger;
    public EfUnitOfWork(
     TContext context,
     ILogger<EfUnitOfWork<TContext>> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task BeginTransactionAsync(
        CancellationToken cancellationToken = default)
    {
        if (_transaction is not null)
        {
            throw new InvalidOperationException(
                "Já existe uma transação ativa.");
        }

        _transaction = await _context.Database
            .BeginTransactionAsync(cancellationToken);
    }


    public async Task CommitTransactionAsync(
        CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
        {
            throw new InvalidOperationException(
                "Não existe uma transação ativa.");
        }

        try
        {
            // Diagnóstico: verificar entidades Outbox rastreadas.
            var eventosOutbox = _context.ChangeTracker
                .Entries()
                .Where(e =>
                    e.Metadata.ClrType.Name == "OutboxOperacionalMessage")
                .ToList();

            _logger.LogInformation(
                "[UOW] Commit iniciado. ContextId: {ContextId}, " +
                "Database: {Database}, Outbox rastreados: {Quantidade}",
                _context.ContextId.InstanceId,
                _context.Database.GetDbConnection().Database,
                eventosOutbox.Count);

            foreach (var entry in eventosOutbox)
            {
                _logger.LogInformation(
                    "[UOW] Outbox Entity State: {State}",
                    entry.State);
            }

            // Persistência.
            var registrosSalvos =
                await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "[UOW] SaveChanges concluído. Registros afetados: {Registros}",
                registrosSalvos);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogError(
                ex,
                "[UOW] Erro de concorrência durante SaveChanges.");

            throw new ConcurrencyConflictException(
                "O registro foi alterado por outra operação. " +
                "Atualize os dados e tente novamente.",
                ex);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(
                ex,
                "[UOW] Erro de persistência durante SaveChanges.");

            if (EhViolacaoDeUnicidade(
                ex,
                "IX_AlteracoesPlanoAssinatura_AssinaturaId"))
            {
                throw new IdempotencyConflictException(
                    "Já existe uma alteração de plano pendente para esta assinatura.");
            }

            if (EhViolacaoDeUnicidade(
                ex,
                "IX_AutorizacoesCadastroClientePublico_DesafioId"))
            {
                throw new IdempotencyConflictException(
                    "Já existe uma autorização emitida para este desafio.");
            }

            if (EhViolacaoDeUnicidade(
                ex,
                "IX_Faturas_AssinaturaId_PeriodoInicio_PeriodoFim"))
            {
                throw new IdempotencyConflictException(
                    "Já existe uma fatura para esta assinatura e período.");
            }

            throw;
        }

        await _transaction.CommitAsync(cancellationToken);

        _logger.LogInformation(
            "[UOW] Transação confirmada. ContextId: {ContextId}",
            _context.ContextId.InstanceId);
    }


    public async Task RollbackTransactionAsync(
        CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
            return;

        await _transaction.RollbackAsync(cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        if (_transaction is not null)
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    private static bool EhViolacaoDeUnicidade(
    DbUpdateException exception,
    params string[] indices)
    {
        var sqlException = exception
            .GetBaseException() as SqlException;

        if (sqlException is null ||
            (sqlException.Number != 2601 &&
             sqlException.Number != 2627))
        {
            return false;
        }

        return indices.Any(indice =>
            sqlException.Message.Contains(
                indice,
                StringComparison.OrdinalIgnoreCase));
    }
}