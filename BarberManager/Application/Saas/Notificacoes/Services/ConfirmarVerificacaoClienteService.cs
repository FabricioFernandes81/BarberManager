
using Application.Common;
using Application.Common.Transactions;
using Application.Interfaces.Notificacoes;
using Application.Saas.Notificacoes.DTOs;
using Application.Saas.Notificacoes.Options;
using Domain.Entities.Common.Enuns;
using Domain.Entities.Notificacoes;
using Microsoft.Extensions.Options;

namespace Application.Saas.Notificacoes.Services;

public sealed class ConfirmarVerificacaoClienteService
    : IConfirmarVerificacaoClienteService
{
    private readonly IRepositorioDesafioVerificacaoCliente _repositorio;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;
    private readonly VerificacaoClienteOptions _options;

    public ConfirmarVerificacaoClienteService(
        IRepositorioDesafioVerificacaoCliente repositorio,
        IUnitOfWorkFactory unitOfWorkFactory,
        IOptions<VerificacaoClienteOptions> options)
    {
        _repositorio = repositorio;
        _unitOfWorkFactory = unitOfWorkFactory;
        _options = options.Value;
    }

    public async Task<ConfirmarVerificacaoClienteResultadoDto>
        ConfirmarAsync(
            Guid desafioId,
            string codigo,
            CancellationToken cancellationToken)
    {
        ValidarEntrada(desafioId, codigo);

        var agoraUtc = DateTime.UtcNow;

        const FinalidadeDesafioVerificacaoWhatsApp finalidade =
            FinalidadeDesafioVerificacaoWhatsApp.CadastroClientePublico;

        await using var unitOfWork =
            _unitOfWorkFactory.Create(TransactionContext.SaaS);

        await unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var desafio = await _repositorio.ObterParaConfirmacaoAsync(
                desafioId,
                finalidade,
                cancellationToken);

            if (desafio is null)
            {
                return await FinalizarAsync(
                    unitOfWork,
                    new(false, "DesafioNaoEncontrado", 0, null),
                    cancellationToken);
            }

            // Permite repetição segura da confirmação.
            if (desafio.Status ==
                StatusDesafioVerificacaoWhatsApp.Confirmado)
            {
                var hashConfirmado =
                    CodigoVerificacaoClienteHash.Calcular(
                        desafio.Id,
                        desafio.TelefoneE164,
                        codigo,
                        _options.HashSecret);

                var codigoCorreto =
                    CodigoVerificacaoClienteHash.Comparar(
                        desafio.CodigoHash,
                        hashConfirmado);

                return await FinalizarAsync(
                    unitOfWork,
                    codigoCorreto
                        ? new(true, "Confirmado", 0, null)
                        : new(false, "CodigoInvalido", 0, null),
                    cancellationToken);
            }

            if (desafio.Status ==
                StatusDesafioVerificacaoWhatsApp.Bloqueado)
            {
                if (desafio.BloqueadoAteUtc > agoraUtc)
                {
                    return await FinalizarAsync(
                        unitOfWork,
                        new(
                            false,
                            "Bloqueado",
                            0,
                            desafio.BloqueadoAteUtc),
                        cancellationToken);
                }

                // Não reutilizar um desafio que já foi bloqueado.
                desafio.Status =
                    StatusDesafioVerificacaoWhatsApp.Expirado;

                desafio.CodigoProtegido = string.Empty;

                return await FinalizarAsync(
                    unitOfWork,
                    new(false, "Expirado", 0, null),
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

                desafio.CodigoProtegido = string.Empty;

                return await FinalizarAsync(
                    unitOfWork,
                    new(false, "Expirado", 0, null),
                    cancellationToken);
            }

            var hashCalculado =
                CodigoVerificacaoClienteHash.Calcular(
                    desafio.Id,
                    desafio.TelefoneE164,
                    codigo,
                    _options.HashSecret);

            var codigoValido =
                CodigoVerificacaoClienteHash.Comparar(
                    desafio.CodigoHash,
                    hashCalculado);

            if (!codigoValido)
            {
                desafio.Tentativas++;

                var restantes = Math.Max(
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
                        new(
                            false,
                            "Bloqueado",
                            0,
                            desafio.BloqueadoAteUtc),
                        cancellationToken);
                }

                return await FinalizarAsync(
                    unitOfWork,
                    new(false, "CodigoInvalido", restantes, null),
                    cancellationToken);
            }

            desafio.Status =
                StatusDesafioVerificacaoWhatsApp.Confirmado;

            desafio.DataConfirmacaoUtc = agoraUtc;

            // O hash permanece para permitir confirmação idempotente.
            // O código reversível deixa de ser necessário.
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

    private static async Task<ConfirmarVerificacaoClienteResultadoDto>
        FinalizarAsync(
            IUnitOfWork unitOfWork,
            ConfirmarVerificacaoClienteResultadoDto resultado,
            CancellationToken cancellationToken)
    {
        await unitOfWork.CommitTransactionAsync(cancellationToken);

        return resultado;
    }

    private void ValidarEntrada(Guid desafioId, string codigo)
    {
        if (desafioId == Guid.Empty)
            throw new ArgumentException("DesafioId inválido.");

        if (string.IsNullOrWhiteSpace(codigo) ||
            codigo.Length != 6 ||
            !codigo.All(char.IsDigit))
        {
            throw new ArgumentException(
                "O código deve conter exatamente seis dígitos.");
        }

        if (string.IsNullOrWhiteSpace(_options.HashSecret) ||
            _options.HashSecret.Length < 32)
        {
            throw new InvalidOperationException(
                "A chave de hash do OTP não está configurada corretamente.");
        }

        if (_options.MaximoTentativas <= 0 ||
            _options.DuracaoBloqueioMinutos <= 0)
        {
            throw new InvalidOperationException(
                "Configurações de bloqueio do OTP inválidas.");
        }
    }
}
