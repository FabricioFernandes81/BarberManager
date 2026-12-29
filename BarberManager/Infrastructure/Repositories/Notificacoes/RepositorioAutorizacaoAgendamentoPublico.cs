
using Application.Interfaces.Notificacoes;
using Domain.Entities.Notificacoes;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using System.Data.Common;

namespace Infrastructure.Repositories.Notificacoes;

public sealed class RepositorioAutorizacaoAgendamentoPublico
    : IRepositorioAutorizacaoAgendamentoPublico
{
    private readonly BarbeariaOperacionalDbContext _context;

    public RepositorioAutorizacaoAgendamentoPublico(
        BarbeariaOperacionalDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(
        AutorizacaoAgendamentoPublico autorizacao,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(autorizacao);

        if (autorizacao.EmpresaId == Guid.Empty)
            throw new ArgumentException(
                "EmpresaId inválido.",
                nameof(autorizacao));

        if (autorizacao.ClienteId == Guid.Empty)
            throw new ArgumentException(
                "ClienteId inválido.",
                nameof(autorizacao));

        if (autorizacao.ServicoId == Guid.Empty)
            throw new ArgumentException(
                "ServicoId inválido.",
                nameof(autorizacao));

        if (autorizacao.ProfissionalId == Guid.Empty)
            throw new ArgumentException(
                "ProfissionalId inválido.",
                nameof(autorizacao));

        ValidarTokenHash(autorizacao.TokenHash);

        if (autorizacao.ExpiraEmUtc.Kind != DateTimeKind.Utc)
            throw new ArgumentException(
                "ExpiraEmUtc deve estar em UTC.",
                nameof(autorizacao));

        await _context.AutorizacoesAgendamentoPublico.AddAsync(
            autorizacao,
            cancellationToken);

        // A persistência será realizada pela UnitOfWork.
    }

    public async Task<AutorizacaoAgendamentoPublico?>
        ConsumirSeValidaAsync(
            Guid empresaId,
            string tokenHash,
            DateTime agoraUtc,
            CancellationToken cancellationToken)
    {
        if (empresaId == Guid.Empty)
            throw new ArgumentException(
                "EmpresaId inválido.",
                nameof(empresaId));

        ValidarTokenHash(tokenHash);

        if (agoraUtc.Kind != DateTimeKind.Utc)
            throw new ArgumentException(
                "A data deve estar em UTC.",
                nameof(agoraUtc));

        var transacao = _context.Database.CurrentTransaction
            ?? throw new InvalidOperationException(
                "O consumo da autorização exige uma transação ativa.");

        var connection = _context.Database.GetDbConnection();

        var abriuConexao = connection.State != ConnectionState.Open;

        try
        {
            if (abriuConexao)
                await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();

            command.Transaction = transacao.GetDbTransaction();

            command.CommandText = """
                UPDATE [AutorizacoesAgendamentoPublico]
                SET
                    [ConsumidoEmUtc] = @AgoraUtc,
                    [DataAtualizacao] = @AgoraUtc
                OUTPUT
                    INSERTED.[Id],
                    INSERTED.[DataCadastro],
                    INSERTED.[DataAtualizacao],
                    INSERTED.[EmpresaId],
                    INSERTED.[ClienteId],
                    INSERTED.[ServicoId],
                    INSERTED.[ProfissionalId],
                    INSERTED.[DataHoraInicio],
                    INSERTED.[TokenHash],
                    INSERTED.[ExpiraEmUtc],
                    INSERTED.[ConsumidoEmUtc]
                WHERE
                    [EmpresaId] = @EmpresaId
                    AND [TokenHash] = @TokenHash
                    AND [ConsumidoEmUtc] IS NULL
                    AND [ExpiraEmUtc] > @AgoraUtc;
                """;

            AdicionarParametro(
                command,
                "@EmpresaId",
                DbType.Guid,
                empresaId);

            AdicionarParametro(
                command,
                "@TokenHash",
                DbType.String,
                tokenHash,
                64);

            AdicionarParametro(
                command,
                "@AgoraUtc",
                DbType.DateTime2,
                agoraUtc);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
                return null;

            return new AutorizacaoAgendamentoPublico
            {
                Id = reader.GetGuid(0),
                DataCadastro = reader.GetDateTime(1),
                DataAtualizacao = reader.IsDBNull(2)
                    ? null
                    : reader.GetDateTime(2),
                EmpresaId = reader.GetGuid(3),
                ClienteId = reader.GetGuid(4),
                ServicoId = reader.GetGuid(5),
                ProfissionalId = reader.GetGuid(6),
                DataHoraInicio = reader.GetFieldValue<DateTimeOffset>(7),
                TokenHash = reader.GetString(8),
                ExpiraEmUtc = reader.GetDateTime(9),
                ConsumidoEmUtc = reader.IsDBNull(10)
                    ? null
                    : reader.GetDateTime(10)
            };
        }
        finally
        {
            if (abriuConexao)
                await connection.CloseAsync();
        }
    }

    private static void ValidarTokenHash(string tokenHash)
    {
        if (string.IsNullOrWhiteSpace(tokenHash) ||
            tokenHash.Length != 64 ||
            !tokenHash.All(Uri.IsHexDigit))
        {
            throw new ArgumentException(
                "TokenHash deve conter um SHA-256 hexadecimal válido.",
                nameof(tokenHash));
        }
    }

    private static void AdicionarParametro(
        DbCommand command,
        string nome,
        DbType tipo,
        object valor,
        int? tamanho = null)
    {
        var parametro = command.CreateParameter();

        parametro.ParameterName = nome;
        parametro.DbType = tipo;
        parametro.Value = valor;

        if (tamanho.HasValue)
            parametro.Size = tamanho.Value;

        command.Parameters.Add(parametro);
    }
}
