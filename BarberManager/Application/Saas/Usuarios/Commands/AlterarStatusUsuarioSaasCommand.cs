using Application.Common.Transactions;

namespace Application.Saas.Usuarios.Commands
{
    public sealed record AlterarStatusUsuarioSaasCommand(
        Guid UsuarioId,
        bool Ativo
    ) : ITransactionalCommand
    {
        public TransactionContext TransactionContext =>
            TransactionContext.Auth;
    }
}