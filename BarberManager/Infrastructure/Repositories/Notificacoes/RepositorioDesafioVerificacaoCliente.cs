
using Application.Interfaces.Notificacoes;
using Domain.Entities.Common.Enuns;
using Domain.Entities.Notificacoes;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Notificacoes;

public sealed class RepositorioDesafioVerificacaoCliente
    : IRepositorioDesafioVerificacaoCliente
{
    private readonly BarbeariaSaasDbContext _context;

    public RepositorioDesafioVerificacaoCliente(
        BarbeariaSaasDbContext context)
    {
        _context = context;
    }

    public async Task<DesafioVerificacaoCliente?>
        ObterPorIdAsync(
            Guid desafioId,
            FinalidadeDesafioVerificacaoWhatsApp finalidade,
            CancellationToken cancellationToken)
    {
        return await _context.DesafiosVerificacaoCliente
            .SingleOrDefaultAsync(
                x => x.Id == desafioId &&
                     x.Finalidade == finalidade,
                cancellationToken);
    }

    public async Task<DesafioVerificacaoCliente?>
        ObterUltimoPorTelefoneAsync(
            string telefoneE164,
            FinalidadeDesafioVerificacaoWhatsApp finalidade,
            CancellationToken cancellationToken)
    {
        return await _context.DesafiosVerificacaoCliente
            .Where(x =>
                x.TelefoneE164 == telefoneE164 &&
                x.Finalidade == finalidade)
            .OrderByDescending(x => x.DataCadastro)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<DesafioVerificacaoCliente>>
        ObterPendentesPorTelefoneAsync(
            string telefoneE164,
            FinalidadeDesafioVerificacaoWhatsApp finalidade,
            CancellationToken cancellationToken)
    {
        return await _context.DesafiosVerificacaoCliente
            .Where(x =>
                x.TelefoneE164 == telefoneE164 &&
                x.Finalidade == finalidade &&
                x.Status == StatusDesafioVerificacaoWhatsApp.Pendente)
            .ToListAsync(cancellationToken);
    }

    public async Task AdicionarAsync(
        DesafioVerificacaoCliente desafio,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(desafio);

        if (string.IsNullOrWhiteSpace(desafio.TelefoneE164))
            throw new ArgumentException(
                "Telefone deve ser informado.",
                nameof(desafio));

        await _context.DesafiosVerificacaoCliente.AddAsync(
            desafio,
            cancellationToken);

        // A persistência será controlada pela UnitOfWork SaaS.
    }

    public async Task<DesafioVerificacaoCliente?>
        ObterParaConfirmacaoAsync(
            Guid desafioId,
            FinalidadeDesafioVerificacaoWhatsApp finalidade,
            CancellationToken cancellationToken)
    {
        return await _context.DesafiosVerificacaoCliente
            .FromSqlInterpolated($"""
                SELECT *
                FROM [Saas].[DesafiosVerificacaoCliente]
                    WITH (UPDLOCK, ROWLOCK)
                WHERE [Id] = {desafioId}
                  AND [Finalidade] = {(int)finalidade}
                """)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExisteConfirmacaoConfirmadaAsync(
        string telefoneE164,
        FinalidadeDesafioVerificacaoWhatsApp finalidade,
        CancellationToken cancellationToken)
    {
        return await _context.DesafiosVerificacaoCliente
            .AnyAsync(x =>
                x.TelefoneE164 == telefoneE164 &&
                x.Finalidade == finalidade &&
                x.Status == StatusDesafioVerificacaoWhatsApp.Confirmado &&
                x.DataConfirmacaoUtc != null,
                cancellationToken);
    }
}
