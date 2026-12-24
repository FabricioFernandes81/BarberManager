
using System.Security.Cryptography;
using System.Text;
using Application.Common;
using Application.Common.Exceptions;
using Application.Common.Transactions;
using Application.Interfaces.Notificacoes;
using Application.Operacional.Notificacoes.DTOs;
using Domain.Entities.Common.Enuns;
using Domain.Entities.Notificacoes;

namespace Application.Operacional.Notificacoes.Services;

public sealed class EmitirAutorizacaoCadastroClientePublicoService
    : IEmitirAutorizacaoCadastroClientePublicoService
{
    private const int DuracaoAutorizacaoMinutos = 10;

    private readonly IConfirmarVerificacaoClienteService
        _confirmacaoService;

    private readonly IRepositorioDesafioVerificacaoCliente
        _repositorioDesafio;

    private readonly IRepositorioAutorizacaoCadastroClientePublico
        _repositorioAutorizacao;

    private readonly IUnitOfWorkFactory _unitOfWorkFactory;

    public EmitirAutorizacaoCadastroClientePublicoService(
        IConfirmarVerificacaoClienteService confirmacaoService,
        IRepositorioDesafioVerificacaoCliente repositorioDesafio,
        IRepositorioAutorizacaoCadastroClientePublico repositorioAutorizacao,
        IUnitOfWorkFactory unitOfWorkFactory)
    {
        _confirmacaoService = confirmacaoService;
        _repositorioDesafio = repositorioDesafio;
        _repositorioAutorizacao = repositorioAutorizacao;
        _unitOfWorkFactory = unitOfWorkFactory;
    }

    public async Task<EmitirAutorizacaoCadastroClientePublicoResultadoDto>
        EmitirAsync(
            Guid empresaId,
            Guid desafioId,
            string codigo,
            CancellationToken cancellationToken)
    {
        ValidarEntrada(empresaId, desafioId, codigo);

        // 1. Confirma o OTP global no contexto SaaS.
        var confirmacao = await _confirmacaoService.ConfirmarAsync(
            desafioId,
            codigo,
            cancellationToken);

        if (!confirmacao.Confirmado)
        {
            return new(
                false,
                confirmacao.Status,
                null,
                null);
        }

        // 2. Recupera o desafio confirmado no banco SaaS.
        var desafio = await _repositorioDesafio.ObterPorIdAsync(
            desafioId,
            FinalidadeDesafioVerificacaoWhatsApp.CadastroClientePublico,
            cancellationToken);

        if (desafio is null ||
            desafio.Status != StatusDesafioVerificacaoWhatsApp.Confirmado ||
            desafio.DataConfirmacaoUtc is null)
        {
            return new(
                false,
                "DesafioNaoConfirmado",
                null,
                null);
        }

        var agoraUtc = DateTime.UtcNow;

        // 3. A confirmação não pode ser reutilizada indefinidamente.
        var expiraConfirmacaoUtc =
            desafio.DataConfirmacaoUtc.Value.AddMinutes(
                DuracaoAutorizacaoMinutos);

        if (expiraConfirmacaoUtc <= agoraUtc)
        {
            return new(
                false,
                "ConfirmacaoExpirada",
                null,
                null);
        }

        // 4. Gera token criptograficamente seguro.
        var tokenBytes = RandomNumberGenerator.GetBytes(32);

        var token = Convert.ToBase64String(tokenBytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');

        // 5. Persiste somente o SHA-256 do token.
        var tokenHash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(token)));

        // A autorização nunca ultrapassa a validade da confirmação.
        var expiraEmUtc = expiraConfirmacaoUtc;

        var autorizacao = new AutorizacaoCadastroClientePublico
        {
            EmpresaId = empresaId,
            DesafioId = desafio.Id,
            TelefoneE164 = desafio.TelefoneE164,
            TokenHash = tokenHash,
            ExpiraEmUtc = expiraEmUtc
        };

        // 6. Persiste a autorização no contexto operacional.
        await using var unitOfWork =
            _unitOfWorkFactory.Create(TransactionContext.Operacional);

        await unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            await _repositorioAutorizacao.AdicionarAsync(
                autorizacao,
                cancellationToken);

            await unitOfWork.CommitTransactionAsync(
                cancellationToken);

            // O token original só é retornado depois do commit.
            return new(
                true,
                "AutorizacaoEmitida",
                token,
                expiraEmUtc);
        }
        catch (IdempotencyConflictException)
        {
            await unitOfWork.RollbackTransactionAsync(
                CancellationToken.None);

            return new(
                false,
                "AutorizacaoJaEmitida",
                null,
                null);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(
                CancellationToken.None);

            throw;
        }
    }

    private static void ValidarEntrada(
        Guid empresaId,
        Guid desafioId,
        string codigo)
    {
        if (empresaId == Guid.Empty)
            throw new ArgumentException("EmpresaId inválido.");

        if (desafioId == Guid.Empty)
            throw new ArgumentException("DesafioId inválido.");

        if (string.IsNullOrWhiteSpace(codigo) ||
            codigo.Length != 6 ||
            !codigo.All(char.IsDigit))
        {
            throw new ArgumentException(
                "O código de verificação deve conter seis dígitos.");
        }
    }
}
