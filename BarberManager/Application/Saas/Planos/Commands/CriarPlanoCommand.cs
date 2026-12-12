
using Application.Common.Transactions;

namespace Application.Saas.Planos.Commands
{
    public sealed record CriarPlanoCommand(
        string Nome,
        decimal ValorMensal,
        decimal ValorAnual,
        int LimiteProfissionais,
        int LimiteEmpresas,
        bool EhTrial,
        int DuracaoTrialDias,
        IReadOnlyCollection<Guid> ModulosIds
    ) : ITransactionalCommand
    {
        public TransactionContext TransactionContext =>
            TransactionContext.SaaS;
    }
}
