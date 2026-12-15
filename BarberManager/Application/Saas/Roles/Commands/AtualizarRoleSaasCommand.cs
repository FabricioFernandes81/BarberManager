using Application.Common.Transactions;

namespace Application.Saas.Roles.Commands;

public sealed record AtualizarRoleSaasCommand(
    Guid RoleId,
    string Nome,
    string? Descricao,
    IReadOnlyCollection<Guid> PermissaoIds
) : ITransactionalCommand
{
    public TransactionContext TransactionContext =>
        TransactionContext.Auth;
}