
using Application.Interfaces.Notificacoes;
using Domain.Entities.Notificacoes;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using System.Data.Common;

namespace Infrastructure.Repositories.Notificacoes;

public sealed class RepositorioAutorizacaoCadastroClientePublico
    : IRepositorioAutorizacaoCadastroClientePublico
{
    private readonly BarbeariaOperacionalDbContext _context;

    public RepositorioAutorizacaoCadastroClientePublico(
        BarbeariaOperacionalDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(
        AutorizacaoCadastroClientePublico autorizacao,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(autorizacao);

        if (autorizacao.EmpresaId == Guid.Empty)
            throw new ArgumentException(
                "EmpresaId inválido.",
                nameof(autorizacao));

        if (autorizacao.DesafioId == Guid.Empty)
            throw new ArgumentException(
                "DesafioId inválido.",
                nameof(autorizacao));

        if (string.IsNullOrWhiteSpace(autorizacao.TelefoneE164))
            throw new ArgumentException(
                "Telefone deve ser informado.",
                nameof(autorizacao));

        if (string.IsNullOrWhiteSpace(autorizacao.TokenHash) ||
            autorizacao.TokenHash.Length != 64 ||
            !autorizacao.TokenHash.All(Uri.IsHexDigit))
        {
            throw new ArgumentException(
                "TokenHash deve conter um SHA-256 hexadecimal válido.",
                nameof(autorizacao));
        }

        await _context.AutorizacoesCadastroClientePublico.AddAsync(
            autorizacao,
            cancellationToken);

        // A persistência é controlada pela UnitOfWork.
    }

    public async Task<AutorizacaoCadastroClientePublico?>
        ConsumirSeValidaAsync(
            Guid empresaId,
            string telefoneE164,
            string tokenHash,
            DateTime agoraUtc,
            CancellationToken cancellationToken)
    {
        if (empresaId == Guid.Empty)
            throw new ArgumentException(
                "EmpresaId inválido.",
                nameof(empresaId));

        if (string.IsNullOrWhiteSpace(telefoneE164))
            throw new ArgumentException(
                "Telefone deve ser informado.",
                nameof(telefoneE164));

        if (string.IsNullOrWhiteSpace(tokenHash) ||
            tokenHash.Length != 64 ||
            !tokenHash.All(Uri.IsHexDigit))
        {
            throw new ArgumentException(
                "TokenHash deve conter um SHA-256 hexadecimal válido.",
                nameof(tokenHash));
        }

        if (agoraUtc.Kind != DateTimeKind.Utc)
            throw new ArgumentException(
                "A data deve estar em UTC.",
                nameof(agoraUtc));

        var connection = _context.Database.GetDbConnection();

        var abriuConexao = connection.State != ConnectionState.Open;

        try
        {
            if (abriuConexao)
                await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();

            command.CommandText = """
                UPDATE [AutorizacoesCadastroClientePublico]
                SET
                    [ConsumidoEmUtc] = @AgoraUtc,
                    [DataAtualizacao] = @AgoraUtc
                OUTPUT
                    INSERTED.[Id],
                    INSERTED.[DataCadastro],
                    INSERTED.[DataAtualizacao],
                    INSERTED.[EmpresaId],
                    INSERTED.[DesafioId],
                    INSERTED.[TelefoneE164],
                    INSERTED.[TokenHash],
                    INSERTED.[ExpiraEmUtc],
                    INSERTED.[ConsumidoEmUtc]
                WHERE
                    [EmpresaId] = @EmpresaId
                    AND [TelefoneE164] = @TelefoneE164
                    AND [TokenHash] = @TokenHash
                    AND [ConsumidoEmUtc] IS NULL
                    AND [ExpiraEmUtc] > @AgoraUtc;
                """;

            command.Transaction = _context.Database
                .CurrentTransaction?
                .GetDbTransaction();

            AdicionarParametro(
                command,
                "@EmpresaId",
                DbType.Guid,
                empresaId);

            AdicionarParametro(
                command,
                "@TelefoneE164",
                DbType.String,
                telefoneE164,
                20);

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

            return new AutorizacaoCadastroClientePublico
            {
                Id = reader.GetGuid(0),
                DataCadastro = reader.GetDateTime(1),
                DataAtualizacao = reader.IsDBNull(2)
                    ? null
                    : reader.GetDateTime(2),
                EmpresaId = reader.GetGuid(3),
                DesafioId = reader.GetGuid(4),
                TelefoneE164 = reader.GetString(5),
                TokenHash = reader.GetString(6),
                ExpiraEmUtc = reader.GetDateTime(7),
                ConsumidoEmUtc = reader.GetDateTime(8)
            };
        }
        finally
        {
            if (abriuConexao)
                await connection.CloseAsync();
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
