
using Application.Common;
using Application.Common.Transactions;
using Application.Interfaces.Notificacoes;
using Application.Operacional.Notificacoes.DTOs;
using Application.Operacional.Notificacoes.Options;
using Domain.Entities.Common.Enuns;
using Microsoft.Extensions.Options;

namespace Application.Operacional.Notificacoes.Services;

public sealed class ConfirmarVerificacaoWhatsAppService
    : IConfirmarVerificacaoWhatsAppService
{
    private readonly IRepositorioDesafioVerificacaoWhatsApp _repositorio;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;
    private readonly VerificacaoWhatsAppOptions _options;

    public ConfirmarVerificacaoWhatsAppService(
        IRepositorioDesafioVerificacaoWhatsApp repositorio,
        IUnitOfWorkFactory unitOfWorkFactory,
        IOptions<VerificacaoWhatsAppOptions> options)
    {
        _repositorio = repositorio;
        _unitOfWorkFactory = unitOfWorkFactory;
        _options = options.Value;
    }

    public async Task<ConfirmarVerificacaoWhatsAppResultadoDto>
        ConfirmarAsync(
            Guid empresaId,
            Guid desafioId,
            string codigo,
            CancellationToken cancellationToken,
            FinalidadeDesafioVerificacaoWhatsApp finalidade =
                FinalidadeDesafioVerificacaoWhatsApp.ConfiguracaoWhatsApp)
    {
        ValidarEntrada(empresaId, desafioId);

        var agoraUtc = DateTime.UtcNow;

        await using var unitOfWork =
            _unitOfWorkFactory.Create(TransactionContext.Operacional);

        await unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var desafio = await _repositorio.ObterParaConfirmacaoAsync(
                desafioId,
                empresaId,
                finalidade,
                cancellationToken);

            if (desafio is null)
            {
                throw new InvalidOperationException(
                    "Desafio de verificação não encontrado.");
            }

            // Desafio já confirmado:
            // valida novamente o código para permitir uma nova
            // tentativa segura de emissão da autorização.
            if (desafio.Status ==
                StatusDesafioVerificacaoWhatsApp.Confirmado)
            {
                var hashCalculado =
                    CodigoVerificacaoWhatsAppHash.Calcular(
                        empresaId,
                        desafio.Id,
                        desafio.TelefoneE164,
                        codigo ?? string.Empty,
                        _options.HashSecret);

                var codigoValido =
                    CodigoVerificacaoWhatsAppHash.Comparar(
                        desafio.CodigoHash,
                        hashCalculado);

                return await FinalizarAsync(
                    unitOfWork,
                    codigoValido
                        ? new(true, "Confirmado", 0, null)
                        : new(false, "CodigoInvalido", 0, null),
                    cancellationToken);
            }

            if (desafio.Status ==
                    StatusDesafioVerificacaoWhatsApp.Bloqueado &&
                desafio.BloqueadoAteUtc > agoraUtc)
            {
                return await FinalizarAsync(
                    unitOfWork,
                    ResultadoBloqueado(desafio),
                    cancellationToken);
            }

            if (desafio.Status !=
                StatusDesafioVerificacaoWhatsApp.Pendente)
            {
                return await FinalizarAsync(
                    unitOfWork,
                    new(false, "DesafioInvalido", 0, null),
                    cancellationToken);
            }

            if (desafio.ExpiraEmUtc <= agoraUtc)
            {
                desafio.Status =
                    StatusDesafioVerificacaoWhatsApp.Expirado;

                return await FinalizarAsync(
                    unitOfWork,
                    new(false, "Expirado", 0, null),
                    cancellationToken);
            }

            var hashCalculado =
                CodigoVerificacaoWhatsAppHash.Calcular(
                    empresaId,
                    desafio.Id,
                    desafio.TelefoneE164,
                    codigo ?? string.Empty,
                    _options.HashSecret);

            var codigoValido =
                CodigoVerificacaoWhatsAppHash.Comparar(
                    desafio.CodigoHash,
                    hashCalculado);

            if (!codigoValido)
            {
                desafio.Tentativas++;

                var tentativasRestantes = Math.Max(
                    0,
                    _options.MaximoTentativas - desafio.Tentativas);

                if (desafio.Tentativas >= _options.MaximoTentativas)
                {
                    desafio.Status =
                        StatusDesafioVerificacaoWhatsApp.Bloqueado;

                    desafio.BloqueadoAteUtc =
                        agoraUtc.AddMinutes(
                            _options.DuracaoBloqueioMinutos);

                    return await FinalizarAsync(
                        unitOfWork,
                        ResultadoBloqueado(desafio),
                        cancellationToken);
                }

                return await FinalizarAsync(
                    unitOfWork,
                    new(
                        false,
                        "CodigoInvalido",
                        tentativasRestantes,
                        null),
                    cancellationToken);
            }

            desafio.Status =
                StatusDesafioVerificacaoWhatsApp.Confirmado;

            desafio.DataConfirmacaoUtc = agoraUtc;

            // Não precisamos mais manter o OTP reversível.
            desafio.CodigoProtegido = string.Empty;

            return await FinalizarAsync(
                unitOfWork,
                new(true, "Confirmado", 0, null),
                cancellationToken);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(
                CancellationToken.None);

            throw;
        }
    }

    private static ConfirmarVerificacaoWhatsAppResultadoDto
        ResultadoBloqueado(
            Domain.Entities.Notificacoes.DesafioVerificacaoWhatsApp desafio)
    {
        return new(
            false,
            "Bloqueado",
            0,
            desafio.BloqueadoAteUtc);
    }

    private static async Task<ConfirmarVerificacaoWhatsAppResultadoDto>
        FinalizarAsync(
            IUnitOfWork unitOfWork,
            ConfirmarVerificacaoWhatsAppResultadoDto resultado,
            CancellationToken cancellationToken)
    {
        await unitOfWork.CommitTransactionAsync(cancellationToken);

        return resultado;
    }

    private void ValidarEntrada(
        Guid empresaId,
        Guid desafioId)
    {
        if (empresaId == Guid.Empty || desafioId == Guid.Empty)
        {
            throw new ArgumentException(
                "Empresa ou desafio inválido.");
        }

        if (_options.MaximoTentativas <= 0 ||
            _options.DuracaoBloqueioMinutos <= 0)
        {
            throw new InvalidOperationException(
                "As configurações de bloqueio do OTP são inválidas.");
        }

        if (string.IsNullOrWhiteSpace(_options.HashSecret) ||
            _options.HashSecret.Length < 32)
        {
            throw new InvalidOperationException(
                "A chave de hash do OTP não está configurada corretamente.");
        }
    }
}
