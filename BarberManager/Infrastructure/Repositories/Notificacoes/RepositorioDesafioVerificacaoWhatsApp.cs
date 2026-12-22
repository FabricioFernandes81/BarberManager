using Application.Interfaces.Notificacoes;
using Domain.Entities.Notificacoes;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Notificacoes;

public sealed class RepositorioDesafioVerificacaoWhatsApp
    : IRepositorioDesafioVerificacaoWhatsApp
{
    private readonly BarbeariaOperacionalDbContext _context;

    public RepositorioDesafioVerificacaoWhatsApp(
        BarbeariaOperacionalDbContext context)
    {
        _context = context;
    }

    public async Task<DesafioVerificacaoWhatsApp?>
        ObterPorIdEEmpresaAsync(
            Guid desafioId,
            Guid empresaId,
            CancellationToken cancellationToken)
    {
        return await _context.DesafiosVerificacaoWhatsApp
            .SingleOrDefaultAsync(
                x => x.Id == desafioId &&
                     x.EmpresaId == empresaId,
                cancellationToken);
    }

    public async Task<DesafioVerificacaoWhatsApp?>
        ObterUltimoPorTelefoneAsync(
            Guid empresaId,
            string telefoneE164,
            CancellationToken cancellationToken)
    {
        return await _context.DesafiosVerificacaoWhatsApp
            .Where(x =>
                x.EmpresaId == empresaId &&
                x.TelefoneE164 == telefoneE164)
            .OrderByDescending(x => x.DataCadastro)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<DesafioVerificacaoWhatsApp>>
        ObterPendentesPorTelefoneAsync(
            Guid empresaId,
            string telefoneE164,
            CancellationToken cancellationToken)
    {
        return await _context.DesafiosVerificacaoWhatsApp
            .Where(x =>
                x.EmpresaId == empresaId &&
                x.TelefoneE164 == telefoneE164 &&
                x.Status == Domain.Entities.Common.Enuns
                    .StatusDesafioVerificacaoWhatsApp.Pendente)
            .ToListAsync(cancellationToken);
    }

    public async Task AdicionarAsync(
        DesafioVerificacaoWhatsApp desafio,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(desafio);

        await _context.DesafiosVerificacaoWhatsApp.AddAsync(
            desafio,
            cancellationToken);

        // Não executar SaveChangesAsync aqui.
        // A UnitOfWork controla a persistência.
    }

    public async Task<DesafioVerificacaoWhatsApp?>
    ObterParaConfirmacaoAsync(
        Guid desafioId,
        Guid empresaId,
        CancellationToken cancellationToken)
    {
        return await _context.DesafiosVerificacaoWhatsApp
            .FromSqlInterpolated($"""
            SELECT *
            FROM [DesafiosVerificacaoWhatsApp]
                WITH (UPDLOCK, ROWLOCK)
            WHERE [Id] = {desafioId}
              AND [EmpresaId] = {empresaId}
            """)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExisteConfirmacaoConfirmadaAsync(
    Guid empresaId,
    string telefoneE164,
    CancellationToken cancellationToken)
    {
        return await _context.DesafiosVerificacaoWhatsApp
            .AnyAsync(x =>
                x.EmpresaId == empresaId &&
                x.TelefoneE164 == telefoneE164 &&
                x.Status ==
                    Domain.Entities.Common.Enuns
                        .StatusDesafioVerificacaoWhatsApp.Confirmado &&
                x.DataConfirmacaoUtc != null,
                cancellationToken);
    }
}