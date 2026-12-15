using Application.Common.Transactions;

namespace Application.Saas.Usuarios.Commands
{
    public sealed record AtualizarUsuarioSaasCommand(
        Guid UsuarioId,
        string Nome,
        string Email,
        string? Telefone,
        Guid RoleId
    ) : ITransactionalCommand
    {
        public TransactionContext TransactionContext =>
            TransactionContext.Auth;
    }
}