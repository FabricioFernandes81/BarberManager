using Application.Common.Transactions;

namespace Application.Saas.Assinaturas.Commands
{
    public sealed record AlterarPlanoAssinaturaCommand(
        Guid AssinaturaId,
        Guid PlanoId
    ) : ITransactionalCommand
    {
        public TransactionContext TransactionContext =>
            TransactionContext.SaaS;
    }
}