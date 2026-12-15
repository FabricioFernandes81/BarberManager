
using Application.Common.Transactions;

namespace Application.Saas.Usuarios.Commands
{
    public sealed record CriarUsuarioSaasCommand(
        string Nome,
        string Email,
        string? Telefone,
        string Senha,
        Guid RoleId
    ) : ITransactionalCommand
    {
        public TransactionContext TransactionContext =>
            TransactionContext.Auth;
    }
}
