
using System.Globalization;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Application.Common;
using Application.Common.Outbox;
using Application.Common.Transactions;
using Application.Interfaces.Notificacoes;
using Application.Operacional.Notificacoes.DTOs;
using Application.Operacional.Notificacoes.Events;
using Application.Operacional.Notificacoes.Options;
using Domain.Entities.Common.Enuns;
using Domain.Entities.Notificacoes;
using Microsoft.Extensions.Options;

namespace Application.Saas.Notificacoes.Services;

public sealed class IniciarVerificacaoClienteService
    : IIniciarVerificacaoClienteService
{
    private const string EventType =
        "CodigoVerificacaoWhatsAppSolicitado";

    private const string TargetWorkflow =
        "plataforma-whatsapp";

    private readonly IRepositorioDesafioVerificacaoCliente _repositorio;
    private readonly IOutboxWriter _outboxWriter;
    private readonly IProtecaoCodigoVerificacaoWhatsApp _protecao;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;
    private readonly VerificacaoWhatsAppOptions _options;

    public IniciarVerificacaoClienteService(
        IRepositorioDesafioVerificacaoCliente repositorio,
        IOutboxWriter outboxWriter,
        IProtecaoCodigoVerificacaoWhatsApp protecao,
        IUnitOfWorkFactory unitOfWorkFactory,
        IOptions<VerificacaoWhatsAppOptions> options)
    {
        _repositorio = repositorio;
        _outboxWriter = outboxWriter;
        _protecao = protecao;
        _unitOfWorkFactory = unitOfWorkFactory;
        _options = options.Value;
    }

    public async Task<IniciarVerificacaoWhatsAppResultadoDto> IniciarAsync(
        string telefoneE164,
        CancellationToken cancellationToken)
    {
        ValidarEntrada(telefoneE164);

        var agoraUtc = DateTime.UtcNow;

        await using var unitOfWork =
            _unitOfWorkFactory.Create(TransactionContext.SaaS);

        await unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            const FinalidadeDesafioVerificacaoWhatsApp finalidade =
                FinalidadeDesafioVerificacaoWhatsApp.CadastroClientePublico;

            var ultimoDesafio =
                await _repositorio.ObterUltimoPorTelefoneAsync(
                    telefoneE164,
                    finalidade,
                    cancellationToken);

            if (ultimoDesafio?.BloqueadoAteUtc is DateTime bloqueadoAte &&
                bloqueadoAte > agoraUtc)
            {
                throw new InvalidOperationException(
                    "A solicitação está temporariamente bloqueada.");
            }

            if (ultimoDesafio?.UltimoEnvioEmUtc is DateTime ultimoEnvio &&
                agoraUtc < ultimoEnvio.AddSeconds(
                    _options.IntervaloReenvioSegundos))
            {
                throw new InvalidOperationException(
                    "Aguarde antes de solicitar outro código.");
            }

            var pendentes =
                await _repositorio.ObterPendentesPorTelefoneAsync(
                    telefoneE164,
                    finalidade,
                    cancellationToken);

            foreach (var pendente in pendentes)
            {
                pendente.Status = pendente.ExpiraEmUtc <= agoraUtc
                    ? StatusDesafioVerificacaoWhatsApp.Expirado
                    : StatusDesafioVerificacaoWhatsApp.Cancelado;

                pendente.CodigoProtegido = string.Empty;
            }

            var desafioId = Guid.NewGuid();

            var codigo = RandomNumberGenerator
                .GetInt32(0, 1_000_000)
                .ToString("D6", CultureInfo.InvariantCulture);

            var hash = CodigoVerificacaoClienteHash.Calcular(
                desafioId,
                telefoneE164,
                codigo,
                _options.HashSecret);

            var desafio = new DesafioVerificacaoCliente
            {
                Id = desafioId,
                TelefoneE164 = telefoneE164,
                CodigoHash = hash,
                CodigoProtegido = _protecao.Proteger(codigo),
                Status = StatusDesafioVerificacaoWhatsApp.Pendente,
                Tentativas = 0,
                ExpiraEmUtc = agoraUtc.AddMinutes(
                    _options.DuracaoCodigoMinutos),
                UltimoEnvioEmUtc = agoraUtc,
                Finalidade = finalidade
            };

            await _repositorio.AdicionarAsync(
                desafio,
                cancellationToken);

            await _outboxWriter.AdicionarAsync(
                EventType,
                TargetWorkflow,
                new CodigoVerificacaoWhatsAppEvent(desafio.Id),
                cancellationToken);

            await unitOfWork.CommitTransactionAsync(cancellationToken);

            return new IniciarVerificacaoWhatsAppResultadoDto(
                desafio.Id,
                desafio.ExpiraEmUtc,
                agoraUtc.AddSeconds(
                    _options.IntervaloReenvioSegundos));
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(
                CancellationToken.None);

            throw;
        }
    }

    private void ValidarEntrada(string telefoneE164)
    {
        if (string.IsNullOrWhiteSpace(telefoneE164) ||
            !Regex.IsMatch(telefoneE164, @"^\+[1-9]\d{7,14}$"))
        {
            throw new ArgumentException(
                "Telefone inválido. Utilize o formato E.164.");
        }

        if (_options.DuracaoCodigoMinutos <= 0 ||
            _options.IntervaloReenvioSegundos <= 0 ||
            _options.MaximoTentativas <= 0 ||
            _options.DuracaoBloqueioMinutos <= 0)
        {
            throw new InvalidOperationException(
                "As configurações de verificação WhatsApp são inválidas.");
        }
    }
}
