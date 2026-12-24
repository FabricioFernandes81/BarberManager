
using System.Net;
using System.Text.Json;
using Application.Common;
using Application.Common.Transactions;
using Application.Interfaces.Notificacoes;
using Application.Saas.Notificacoes.Options;
using Domain.Entities.Common;
using Domain.Entities.Notificacoes;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Application.Saas.Notificacoes.Services;

public sealed class EnviarOtpInstitucionalService
    : IEnviarOtpInstitucionalService
{
    private const string EventType =
        "CodigoVerificacaoWhatsAppSolicitado";

    private const string TargetWorkflow =
        "plataforma-whatsapp";

    private readonly IRepositorioEnvioOtpInstitucional _repositorio;
    private readonly IProtecaoCodigoVerificacaoWhatsApp _protecao;
    private readonly IEvolutionApiClient _evolution;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;
    private readonly EnvioOtpInstitucionalOptions _options;
    private readonly ILogger<EnviarOtpInstitucionalService> _logger;

    public EnviarOtpInstitucionalService(
        IRepositorioEnvioOtpInstitucional repositorio,
        IProtecaoCodigoVerificacaoWhatsApp protecao,
        IEvolutionApiClient evolution,
        IUnitOfWorkFactory unitOfWorkFactory,
        IOptions<EnvioOtpInstitucionalOptions> options,
        ILogger<EnviarOtpInstitucionalService> logger)
    {
        _repositorio = repositorio;
        _protecao = protecao;
        _evolution = evolution;
        _unitOfWorkFactory = unitOfWorkFactory;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<EnviarOtpInstitucionalResultadoDto> EnviarAsync(
        Guid outboxEventId,
        CancellationToken cancellationToken)
    {
        if (outboxEventId == Guid.Empty)
            throw new ArgumentException(
                "Identificador da Outbox inválido.");

        ValidarConfiguracao();

        // Primeira transação: validação e reserva.
        var reserva = await ReservarEnvioAsync(
            outboxEventId,
            cancellationToken);

        if (reserva.Resultado is not null)
            return reserva.Resultado;

        var codigo = string.Empty;

        try
        {
            codigo = _protecao.Desproteger(
                reserva.CodigoProtegido!);

            if (codigo.Length != 6 ||
                !codigo.All(char.IsDigit))
            {
                throw new InvalidOperationException(
                    "Código OTP protegido possui formato inválido.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Falha ao recuperar o OTP institucional. Evento: {EventId}",
                outboxEventId);

            await RegistrarResultadoAsync(
                outboxEventId,
                StatusEnvioOtpInstitucional.FalhaConfirmada,
                null,
                "Falha interna ao recuperar o código protegido.",
                cancellationToken);

            return new(
                false,
                false,
                false,
                null,
                "Não foi possível recuperar o código de verificação.");
        }

        var mensagem =
            $"Seu código de verificação BarberManager é: {codigo}. " +
            "Ele expira em poucos minutos. Não compartilhe este código.";

        try
        {
            var resultado = await _evolution.EnviarTextoAsync(
                _options.BaseUrl,
                _options.InstitutionalInstanceName,
                _options.GlobalApiKey,
                reserva.Telefone!,
                mensagem,
                cancellationToken);

            await RegistrarResultadoAsync(
                outboxEventId,
                StatusEnvioOtpInstitucional.Enviado,
                resultado.MessageId,
                null,
                cancellationToken);

            return new(
                true,
                false,
                false,
                resultado.MessageId,
                "Mensagem aceita pela Evolution API.");
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode is >= HttpStatusCode.BadRequest
                and < HttpStatusCode.InternalServerError)
        {
            // Resposta HTTP 4xx: rejeição explícita do provedor.
            _logger.LogWarning(
                "Evolution rejeitou o OTP institucional. " +
                "Evento: {EventId}; HTTP: {StatusCode}",
                outboxEventId,
                (int)ex.StatusCode.Value);

            await RegistrarResultadoAsync(
                outboxEventId,
                StatusEnvioOtpInstitucional.FalhaConfirmada,
                null,
                $"Evolution rejeitou a solicitação: HTTP {(int)ex.StatusCode.Value}.",
                cancellationToken);

            return new(
                false,
                false,
                false,
                null,
                "O provedor rejeitou o envio.");
        }
        catch (Exception ex)
        {
            // Timeout, erro de rede ou HTTP 5xx:
            // não sabemos se a mensagem foi aceita.
            _logger.LogWarning(
                ex,
                "Resultado indeterminado no envio OTP. Evento: {EventId}",
                outboxEventId);

            await RegistrarResultadoAsync(
                outboxEventId,
                StatusEnvioOtpInstitucional.Indeterminado,
                null,
                "Não foi possível confirmar o resultado do envio.",
                CancellationToken.None);

            return new(
                false,
                false,
                true,
                null,
                "Resultado do envio indeterminado. Não será realizado reenvio automático.");
        }
    }

    private async Task<(string? Telefone,
        string? CodigoProtegido,
        EnviarOtpInstitucionalResultadoDto? Resultado)>
        ReservarEnvioAsync(
            Guid outboxEventId,
            CancellationToken cancellationToken)
    {
        await using var unitOfWork =
            _unitOfWorkFactory.Create(TransactionContext.SaaS);

        await unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var evento =
                await _repositorio.ObterEventoParaProcessamentoAsync(
                    outboxEventId,
                    cancellationToken);

            if (evento is null ||
                evento.EventType != EventType ||
                evento.TargetWorkflow != TargetWorkflow)
            {
                throw new InvalidOperationException(
                    "Evento não autorizado para envio OTP institucional.");
            }

            var payload = JsonSerializer.Deserialize<PayloadOtp>(
                evento.Payload,
                new JsonSerializerOptions(
                    JsonSerializerDefaults.Web));

            if (payload is null ||
                payload.DesafioId == Guid.Empty)
            {
                throw new InvalidOperationException(
                    "Payload OTP inválido.");
            }

            var existente =
                await _repositorio.ObterPorEventoAsync(
                    outboxEventId,
                    cancellationToken);

            if (existente is not null)
            {
                if (existente.Status ==
                        StatusEnvioOtpInstitucional.Processando &&
                    existente.LeaseExpiraEmUtc <= DateTime.UtcNow)
                {
                    await _repositorio.AtualizarResultadoAsync(
                        outboxEventId,
                        StatusEnvioOtpInstitucional.Indeterminado,
                        null,
                        "Lease expirado. O resultado da chamada anterior é desconhecido.",
                        DateTime.UtcNow,
                        cancellationToken);

                    await unitOfWork.CommitTransactionAsync(
                        cancellationToken);

                    return (null, null, new(
                        false,
                        true,
                        true,
                        null,
                        "Processamento anterior expirou. Reenvio automático bloqueado."));
                }

                await unitOfWork.RollbackTransactionAsync(
                    cancellationToken);

                return (null, null, new(
                    existente.Status == StatusEnvioOtpInstitucional.Enviado,
                    true,
                    existente.Status ==
                        StatusEnvioOtpInstitucional.Indeterminado,
                    existente.ProviderMessageId,
                    "Este evento já possui processamento registrado."));
            }

            var desafio =
                await _repositorio.ObterDesafioParaEnvioAsync(
                    payload.DesafioId,
                    cancellationToken);

            if (desafio is null ||
                desafio.Finalidade !=
                    Domain.Entities.Common.Enuns.FinalidadeDesafioVerificacaoWhatsApp.CadastroClientePublico ||
                desafio.Status !=
                    Domain.Entities.Common.Enuns.StatusDesafioVerificacaoWhatsApp.Pendente ||
                desafio.ExpiraEmUtc <= DateTime.UtcNow ||
                string.IsNullOrWhiteSpace(desafio.CodigoProtegido))
            {
                throw new InvalidOperationException(
                    "Desafio OTP inválido, expirado ou não pendente.");
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                    desafio.TelefoneE164,
                    @"^\+[1-9]\d{7,14}$"))
            {
                throw new InvalidOperationException(
                    "Telefone do desafio está inválido.");
            }

            var agora = DateTime.UtcNow;

            var envio = new EnvioOtpInstitucional
            {
                OutboxEventId = outboxEventId,
                DesafioId = desafio.Id,
                Status = StatusEnvioOtpInstitucional.Processando,
                InicioProcessamentoUtc = agora,
                LeaseExpiraEmUtc = agora.AddMinutes(2)
            };

            await _repositorio.AdicionarReservaAsync(
                envio,
                cancellationToken);

            await unitOfWork.CommitTransactionAsync(
                cancellationToken);

            return (
                desafio.TelefoneE164,
                desafio.CodigoProtegido,
                null);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(
                CancellationToken.None);

            throw;
        }
    }

    private async Task RegistrarResultadoAsync(
        Guid outboxEventId,
        StatusEnvioOtpInstitucional status,
        string? providerMessageId,
        string? erro,
        CancellationToken cancellationToken)
    {
        await using var unitOfWork =
            _unitOfWorkFactory.Create(TransactionContext.SaaS);

        await unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            await _repositorio.AtualizarResultadoAsync(
                outboxEventId,
                status,
                providerMessageId,
                erro,
                DateTime.UtcNow,
                cancellationToken);

            await unitOfWork.CommitTransactionAsync(
                cancellationToken);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(
                CancellationToken.None);

            throw;
        }
    }

    private void ValidarConfiguracao()
    {
        if (string.IsNullOrWhiteSpace(_options.BaseUrl) ||
            string.IsNullOrWhiteSpace(_options.GlobalApiKey) ||
            string.IsNullOrWhiteSpace(
                _options.InstitutionalInstanceName))
        {
            throw new InvalidOperationException(
                "Configuração institucional da Evolution API incompleta.");
        }
    }

    private sealed record PayloadOtp(Guid DesafioId);
}
