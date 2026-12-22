using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Application.Common;
using Application.Common.Transactions;
using Application.Interfaces.Financeiro;
using Application.Interfaces.Notificacoes;
using Application.Operacional.Notificacoes.DTOs;
using Application.Operacional.Notificacoes.Events;
using Application.Operacional.Notificacoes.Options;
using Domain.Entities.Common.Enuns;
using Domain.Entities.Notificacoes;
using Microsoft.Extensions.Options;

namespace Application.Operacional.Notificacoes.Services;

public sealed class IniciarVerificacaoWhatsAppService
    : IIniciarVerificacaoWhatsAppService
{
    private const string EventType =
        "CodigoVerificacaoWhatsAppSolicitado";

    private const string TargetWorkflow =
        "NotificacaoWhatsApp";

    private readonly IRepositorioDesafioVerificacaoWhatsApp _repositorio;
    private readonly IOutboxOperacionalWriter _outboxWriter;
    private readonly IProtecaoCodigoVerificacaoWhatsApp _protecao;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;
    private readonly VerificacaoWhatsAppOptions _options;

    public IniciarVerificacaoWhatsAppService(
        IRepositorioDesafioVerificacaoWhatsApp repositorio,
        IOutboxOperacionalWriter outboxWriter,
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
    Guid empresaId,
    string telefoneE164,
    CancellationToken cancellationToken,
    FinalidadeDesafioVerificacaoWhatsApp finalidade =
        FinalidadeDesafioVerificacaoWhatsApp.ConfiguracaoWhatsApp)
    {
        ValidarEntrada(empresaId, telefoneE164);

        var agoraUtc = DateTime.UtcNow;

        await using var unitOfWork =
            _unitOfWorkFactory.Create(TransactionContext.Operacional);

        await unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var ultimoDesafio =
                await _repositorio.ObterUltimoPorTelefoneAsync(
                    empresaId,
                    telefoneE164,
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
                    empresaId,
                    telefoneE164,
                    cancellationToken);

            foreach (var pendente in pendentes)
            {
                pendente.Status = pendente.ExpiraEmUtc <= agoraUtc
                    ? StatusDesafioVerificacaoWhatsApp.Expirado
                    : StatusDesafioVerificacaoWhatsApp.Cancelado;
            }

            var desafioId = Guid.NewGuid();

            var codigo = RandomNumberGenerator
                .GetInt32(0, 1_000_000)
                .ToString("D6", CultureInfo.InvariantCulture);

            var hash = CodigoVerificacaoWhatsAppHash.Calcular(
    empresaId,
    desafioId,
    telefoneE164,
    codigo,
    _options.HashSecret);

            var desafio = new DesafioVerificacaoWhatsApp
            {
                Id = desafioId,
                EmpresaId = empresaId,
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
                empresaId,
                desafio.Id,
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

    private string CalcularHash(
        Guid empresaId,
        Guid desafioId,
        string telefone,
        string codigo)
    {
        if (string.IsNullOrWhiteSpace(_options.HashSecret) ||
            _options.HashSecret.Length < 32)
        {
            throw new InvalidOperationException(
                "A chave de hash do OTP não está configurada corretamente.");
        }

        var chave = Encoding.UTF8.GetBytes(_options.HashSecret);

        var dados = Encoding.UTF8.GetBytes(
            $"{empresaId:N}|{desafioId:N}|{telefone}|{codigo}");

        var hash = HMACSHA256.HashData(chave, dados);

        return Convert.ToHexString(hash);
    }

    private void ValidarEntrada(
        Guid empresaId,
        string telefoneE164)
    {
        if (empresaId == Guid.Empty)
            throw new ArgumentException("Empresa inválida.");

        if (string.IsNullOrWhiteSpace(telefoneE164) ||
            !Regex.IsMatch(
                telefoneE164,
                @"^\+[1-9]\d{7,14}$"))
        {
            throw new ArgumentException(
                "Telefone inválido. Utilize o formato E.164.");
        }

        if (_options.DuracaoCodigoMinutos <= 0 ||
            _options.IntervaloReenvioSegundos <= 0)
        {
            throw new InvalidOperationException(
                "As configurações de validade e reenvio do OTP são inválidas.");
        }
    }
}