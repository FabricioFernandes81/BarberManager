using System.Text.Json;
using System.Text.RegularExpressions;
using Application.Common.Exceptions;
using Application.Interfaces.Notificacoes;
using Application.Operacional.Notificacoes.DTOs;
using Domain.Entities.Common.Enuns;

namespace Application.Operacional.Notificacoes.Services;

public sealed class EnviarCodigoVerificacaoWhatsAppService
    : IEnviarCodigoVerificacaoWhatsAppService
{
    private const string EventType =
        "CodigoVerificacaoWhatsAppSolicitado";

    private const string TargetWorkflow =
        "NotificacaoWhatsApp";

    private readonly IRepositorioOutboxOperacional _repositorioOutbox;
    private readonly IRepositorioDesafioVerificacaoWhatsApp _repositorioDesafio;
    private readonly IProtecaoCodigoVerificacaoWhatsApp _protecao;
    private readonly INotificacaoWhatsAppOrquestracaoService _orquestracao;
    private readonly IEnvioWhatsAppService _envio;

    public EnviarCodigoVerificacaoWhatsAppService(
        IRepositorioOutboxOperacional repositorioOutbox,
        IRepositorioDesafioVerificacaoWhatsApp repositorioDesafio,
        IProtecaoCodigoVerificacaoWhatsApp protecao,
        INotificacaoWhatsAppOrquestracaoService orquestracao,
        IEnvioWhatsAppService envio)
    {
        _repositorioOutbox = repositorioOutbox;
        _repositorioDesafio = repositorioDesafio;
        _protecao = protecao;
        _orquestracao = orquestracao;
        _envio = envio;
    }

    public async Task<EnviarCodigoVerificacaoWhatsAppResultadoDto>
        EnviarAsync(
            Guid outboxEventId,
            CancellationToken cancellationToken)
    {
        if (outboxEventId == Guid.Empty)
            throw ErroValidacao(
                "O identificador do evento é obrigatório.");

        // 1. Recupera o evento original da Outbox.
        var evento = await _repositorioOutbox.ObterPorIdAsync(
            outboxEventId,
            cancellationToken);

        if (evento is null)
            throw ErroValidacao("Evento não encontrado.");

        // 2. Valida a origem e o tipo do evento.
        if (evento.EventType != EventType ||
            evento.TargetWorkflow != TargetWorkflow ||
            !evento.EmpresaId.HasValue ||
            evento.EmpresaId.Value == Guid.Empty ||
            !evento.AggregateId.HasValue ||
            evento.AggregateId.Value == Guid.Empty)
        {
            throw ErroValidacao(
                "Evento não autorizado para envio de código OTP.");
        }

        // 3. Valida o payload original.
        Guid desafioId;

        try
        {
            using var documento =
                JsonDocument.Parse(evento.Payload);

            var dados = documento.RootElement;

            if (!dados.TryGetProperty(
                    "desafioId",
                    out var propriedadeDesafio) ||
                propriedadeDesafio.ValueKind != JsonValueKind.String ||
                !Guid.TryParse(
                    propriedadeDesafio.GetString(),
                    out desafioId))
            {
                throw ErroValidacao(
                    "Payload do evento não possui um desafio válido.");
            }
        }
        catch (JsonException)
        {
            throw ErroValidacao(
                "Payload do evento possui JSON inválido.");
        }

        // O agregado e o payload precisam identificar
        // exatamente o mesmo desafio.
        if (evento.AggregateId.Value != desafioId)
            throw ErroValidacao(
                "O desafio informado não corresponde ao agregado do evento.");

        // 4. Recupera o desafio dentro da empresa.
        var desafio = await _repositorioDesafio
      .ObterPorIdEEmpresaAsync(
          desafioId,
          evento.EmpresaId.Value,
          FinalidadeDesafioVerificacaoWhatsApp.ConfiguracaoWhatsApp,
          cancellationToken);

        if (desafio is null)
            throw ErroValidacao("Desafio de verificação não encontrado.");

        // 5. Valida a situação do desafio.
        if (desafio.Status !=
            StatusDesafioVerificacaoWhatsApp.Pendente)
        {
            return Ignorado("O desafio não está pendente.");
        }

        if (desafio.ExpiraEmUtc <= DateTime.UtcNow)
        {
            return Ignorado("O código de verificação expirou.");
        }

        if (string.IsNullOrWhiteSpace(desafio.CodigoProtegido))
            throw ErroValidacao(
                "O código protegido não está disponível.");

        if (!Regex.IsMatch(
                desafio.TelefoneE164,
                @"^\+[1-9]\d{7,14}$"))
        {
            throw ErroValidacao(
                "O telefone do desafio não está no formato E.164.");
        }

        // 6. Recupera o OTP somente em memória.
        // Depende do Data Protection compartilhado entre APIs.
        var codigo = _protecao.Desproteger(
            desafio.CodigoProtegido);

        if (!Regex.IsMatch(codigo, @"^\d{6}$"))
            throw ErroValidacao(
                "O código de verificação armazenado é inválido.");

        var mensagem =
            $"Seu código de verificação BarberManager é: {codigo}. " +
            "Ele expira em poucos minutos. " +
            "Não compartilhe este código.";

        // 7. Reserva o envio usando a idempotência existente.
        var reserva = await _orquestracao.ReservarAsync(
            new ReservarEnvioWhatsAppRequest(
                outboxEventId,
                desafio.TelefoneE164,
                mensagem),
            cancellationToken);

        if (!reserva.Reservado)
        {
            return Ignorado(
                "O envio já foi reservado ou processado.");
        }

        try
        {
            // 8. Reutiliza o serviço existente de envio.
            var resultado = await _envio.EnviarAsync(
                new EnviarMensagemWhatsAppRequest(
                    outboxEventId,
                    desafio.TelefoneE164,
                    mensagem),
                cancellationToken);

            // 9. Registra o aceite do provedor.
            var registrado = await _orquestracao.RegistrarAceiteAsync(
                outboxEventId,
                resultado.ProviderMessageId,
                cancellationToken);

            if (!registrado)
            {
                throw new InvalidOperationException(
                    "Não foi possível registrar o aceite do provedor.");
            }

            return new(
                true,
                false,
                null,
                resultado.ProviderMessageId,
                resultado.Status);
        }
        catch (Exception)
        {
            // Não repetir automaticamente uma chamada cujo
            // resultado externo não pôde ser confirmado.
            await _orquestracao.RegistrarResultadoIndeterminadoAsync(
                outboxEventId,
                "Não foi possível confirmar o resultado da tentativa de envio OTP.",
                CancellationToken.None);

            throw;
        }
    }

    private static EnviarCodigoVerificacaoWhatsAppResultadoDto
        Ignorado(string motivo)
    {
        return new(
            false,
            true,
            motivo,
            null,
            null);
    }

    private static CustomValidationException ErroValidacao(
        string mensagem)
    {
        return new CustomValidationException(
            new[] { mensagem });
    }
}