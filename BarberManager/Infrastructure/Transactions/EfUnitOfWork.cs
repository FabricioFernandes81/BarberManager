using Application.Common;
using Application.Common.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Transactions;

public sealed class EfUnitOfWork<TContext> : IUnitOfWork
    where TContext : DbContext
{
    private readonly TContext _context;
    private IDbContextTransaction? _transaction;

    public EfUnitOfWork(TContext context)
    {
        _context = context;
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
        /*  try
          {
              await _context.SaveChangesAsync(cancellationToken);
          }
          catch (DbUpdateConcurrencyException ex)
          {
              foreach (var entry in ex.Entries)
              {
                  Console.WriteLine(
                      $"Entidade: {entry.Metadata.ClrType.Name}");

                  Console.WriteLine(
                      $"Estado: {entry.State}");

                  foreach (var property in entry.Properties
                               .Where(p => p.Metadata.IsPrimaryKey()))
                  {
                      Console.WriteLine(
                          $"Chave {property.Metadata.Name}: {property.CurrentValue}");
                  }
              }

              throw;
          }*/


        //  await _context.SaveChangesAsync(cancellationToken);

        //   await _transaction.CommitAsync(cancellationToken);
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrencyConflictException(
                "O registro foi alterado por outra operação. " +
                "Atualize os dados e tente novamente.",
                ex);
        }
        catch (DbUpdateException ex)
        {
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