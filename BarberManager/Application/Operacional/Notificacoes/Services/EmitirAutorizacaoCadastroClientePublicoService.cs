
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

    private readonly IConfirmarVerificacaoWhatsAppService _confirmacaoService;
    private readonly IRepositorioDesafioVerificacaoWhatsApp _repositorioDesafio;
    private readonly IRepositorioAutorizacaoCadastroClientePublico _repositorioAutorizacao;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;

    public EmitirAutorizacaoCadastroClientePublicoService(
        IConfirmarVerificacaoWhatsAppService confirmacaoService,
        IRepositorioDesafioVerificacaoWhatsApp repositorioDesafio,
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

        // 1. Confirma o OTP exclusivamente para cadastro público.
        var confirmacao = await _confirmacaoService.ConfirmarAsync(
            empresaId,
            desafioId,
            codigo,
            cancellationToken,
            FinalidadeDesafioVerificacaoWhatsApp.CadastroClientePublico);

        if (!confirmacao.Confirmado)
        {
            return new(
                false,
                confirmacao.Status,
                null,
                null);
        }

        // 2. Recupera o desafio confirmado.
        var desafio = await _repositorioDesafio.ObterPorIdEEmpresaAsync(
            desafioId,
            empresaId,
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

        // 3. Impede a emissão baseada em uma confirmação antiga.
        if (desafio.DataConfirmacaoUtc.Value
            .AddMinutes(DuracaoAutorizacaoMinutos) <= agoraUtc)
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

        var expiraEmUtc = agoraUtc.AddMinutes(
            DuracaoAutorizacaoMinutos);

        var autorizacao = new AutorizacaoCadastroClientePublico
        {
            EmpresaId = empresaId,
            DesafioId = desafio.Id,
            TelefoneE164 = desafio.TelefoneE164,
            TokenHash = tokenHash,
            ExpiraEmUtc = expiraEmUtc
        };

        // 6. Persiste dentro da transação operacional.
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
