
using Application.Common.Transactions;

namespace Application.Publico.Agendamentos.Commands;

public sealed record CriarAgendamentoPublicoCommand(
    string Slug,
    string TokenAutorizacaoAgendamento,
    string? Observacoes
) : ITransactionalCommand
{
    public TransactionContext TransactionContext =>
        TransactionContext.Operacional;
}
