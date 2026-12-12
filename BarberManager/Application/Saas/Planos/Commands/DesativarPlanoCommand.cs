
using Application.Common.Transactions;

namespace Application.Saas.Planos.Commands
{
    public sealed record DesativarPlanoCommand(
        Guid PlanoId
    ) : ITransactionalCommand
    {
        public TransactionContext TransactionContext =>
            TransactionContext.SaaS;
    }
}
