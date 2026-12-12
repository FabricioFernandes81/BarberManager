using Application.Common.Transactions;

namespace Application.Saas.Planos.Commands
{
    public sealed record AtualizarPlanoCommand(
        Guid PlanoId,
        string Nome,
        decimal ValorMensal,
        decimal ValorAnual,
        int LimiteProfissionais,
        int LimiteEmpresas,
        bool EhTrial,
        int DuracaoTrialDias,
        List<Guid> ModuloIds
    ) : ITransactionalCommand
    {
        public TransactionContext TransactionContext =>
            TransactionContext.SaaS;
    }
}