
using Application.Interfaces.Notificacoes;
using Domain.Entities.Common;
using Domain.Entities.Notificacoes;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Notificacoes;

public sealed class RepositorioEnvioOtpInstitucional
    : IRepositorioEnvioOtpInstitucional
{
    private readonly BarbeariaSaasDbContext _context;

    public RepositorioEnvioOtpInstitucional(
        BarbeariaSaasDbContext context)
    {
        _context = context;
    }

    public async Task<OutboxMessage?> ObterEventoParaProcessamentoAsync(
        Guid outboxEventId,
        CancellationToken cancellationToken)
    {
        if (outboxEventId == Guid.Empty)
            return null;

        return await _context.OutboxMessages
            .FromSqlInterpolated($"""
                SELECT *
                FROM [Saas].[OutboxMessages]
                    WITH (UPDLOCK, HOLDLOCK, ROWLOCK)
                WHERE [Id] = {outboxEventId}
                """)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<DesafioVerificacaoCliente?>
        ObterDesafioParaEnvioAsync(
            Guid desafioId,
            CancellationToken cancellationToken)
    {
        if (desafioId == Guid.Empty)
            return null;

        return await _context.DesafiosVerificacaoCliente
            .FromSqlInterpolated($"""
                SELECT *
                FROM [Saas].[DesafiosVerificacaoCliente]
                    WITH (UPDLOCK, ROWLOCK)
                WHERE [Id] = {desafioId}
                """)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<EnvioOtpInstitucional?> ObterPorEventoAsync(
        Guid outboxEventId,
        CancellationToken cancellationToken)
    {
        return await _context.EnviosOtpInstitucionais
            .SingleOrDefaultAsync(
                x => x.OutboxEventId == outboxEventId,
                cancellationToken);
    }

    public async Task AdicionarReservaAsync(
        EnvioOtpInstitucional envio,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envio);

        if (envio.OutboxEventId == Guid.Empty)
            throw new ArgumentException(
                "O evento da Outbox deve ser informado.");

        if (envio.DesafioId == Guid.Empty)
            throw new ArgumentException(
                "O desafio OTP deve ser informado.");

        await _context.EnviosOtpInstitucionais.AddAsync(
            envio,
            cancellationToken);

        // Não executar SaveChanges aqui.
        // O UnitOfWork SaaS controla a transação.
    }

    public async Task AtualizarResultadoAsync(
    Guid outboxEventId,
    StatusEnvioOtpInstitucional status,
    string? providerMessageId,
    string? erro,
    DateTime finalizadoEmUtc,
    CancellationToken cancellationToken)
    {
        var envio = await _context.EnviosOtpInstitucionais
            .SingleOrDefaultAsync(
                x => x.OutboxEventId == outboxEventId,
                cancellationToken);

        if (envio is null)
            throw new InvalidOperationException(
                "Registro de envio OTP não encontrado.");

        envio.Status = status;
        envio.ProviderMessageId = providerMessageId;
        envio.Erro = erro;
        envio.FinalizadoEmUtc = finalizadoEmUtc;
    }
}
