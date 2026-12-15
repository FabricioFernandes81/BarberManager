using Application.Common.Transactions;

namespace Application.Saas.Roles.Commands
{
    public sealed record CriarRoleSaasCommand(
        string Nome,
        string? Descricao,
        IReadOnlyCollection<Guid> PermissaoIds
    ) : ITransactionalCommand
    {
        public TransactionContext TransactionContext =>
            TransactionContext.Auth;
    }
}