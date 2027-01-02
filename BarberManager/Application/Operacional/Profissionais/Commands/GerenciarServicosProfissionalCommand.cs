using Application.Common.Transactions;
using Application.Operacional.Profissionais.DTOs;

namespace Application.Operacional.Profissionais.Commands
{
    public sealed record GerenciarServicosProfissionalCommand(
        Guid ProfissionalId,
        IReadOnlyCollection<GerenciarServicosProfissionalDto> Servicos
    ) : ITransactionalCommand
    {
        public TransactionContext TransactionContext =>
            TransactionContext.Operacional;
    }
}