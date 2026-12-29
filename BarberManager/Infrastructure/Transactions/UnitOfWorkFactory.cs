
using Application.Common;
using Application.Common.Transactions;
using Infrastructure.Context;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Transactions;

public sealed class UnitOfWorkFactory : IUnitOfWorkFactory
{
    private readonly BarbeariaSaasDbContext _saasContext;
    private readonly BarbeariaOperacionalDbContext _operacionalContext;
    private readonly AuthDbContext _authContext;
    private readonly ILoggerFactory _loggerFactory;

    public UnitOfWorkFactory(
        BarbeariaSaasDbContext saasContext,
        BarbeariaOperacionalDbContext operacionalContext,
        AuthDbContext authContext,
        ILoggerFactory loggerFactory)
    {
        _saasContext = saasContext;
        _operacionalContext = operacionalContext;
        _authContext = authContext;
        _loggerFactory = loggerFactory;
    }

    public IUnitOfWork Create(TransactionContext context)
    {
        return context switch
        {
            TransactionContext.SaaS =>
                new EfUnitOfWork<BarbeariaSaasDbContext>(
                    _saasContext,
                    _loggerFactory.CreateLogger<
                        EfUnitOfWork<BarbeariaSaasDbContext>>()),

            TransactionContext.Operacional =>
                new EfUnitOfWork<BarbeariaOperacionalDbContext>(
                    _operacionalContext,
                    _loggerFactory.CreateLogger<
                        EfUnitOfWork<BarbeariaOperacionalDbContext>>()),

            TransactionContext.Auth =>
                new EfUnitOfWork<AuthDbContext>(
                    _authContext,
                    _loggerFactory.CreateLogger<
                        EfUnitOfWork<AuthDbContext>>()),

            _ => throw new ArgumentOutOfRangeException(
                nameof(context),
                context,
                "Contexto transacional não suportado.")
        };
    }
}
