using Application.Common.Transactions;

namespace Application.Saas.Roles.Commands;

public sealed record AlterarStatusRoleSaasCommand(
    Guid RoleId,
    bool Ativo
) : ITransactionalCommand
{
    public TransactionContext TransactionContext =>
        TransactionContext.Auth;
}