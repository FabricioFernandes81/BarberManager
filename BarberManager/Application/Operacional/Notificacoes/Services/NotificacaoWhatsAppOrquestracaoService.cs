using Application.Common.Exceptions;
using Application.Interfaces.Empresas;
using Application.Interfaces.Notificacoes;
using Application.Operacional.Notificacoes.DTOs;
using Domain.Entities.Common;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Application.Operacional.Notificacoes.Services;

public sealed class NotificacaoWhatsAppOrquestracaoService
    : INotificacaoWhatsAppOrquestracaoService
{

    private const string WorkflowNotificacao = "NotificacaoWhatsApp";

    private const string EventTypeVerificacaoWhatsApp =
        "CodigoVerificacaoWhatsAppSolicitado";

    private const string ModuloNotificacoesWhatsApp =
        "NOTIFICACOES_WHATSAPP";

    private readonly IRepositorioOutboxOperacional _repositorioOutbox;
    private readonly IValidadorElegibilidadeModuloSaas _validadorElegibilidade;

    private static readonly TimeSpan LeaseDuration =
        TimeSpan.FromMinutes(5);

    private readonly IRepositorioNotificacaoWhatsAppEnvio _repositorio;

    public NotificacaoWhatsAppOrquestracaoService(
     IRepositorioNotificacaoWhatsAppEnvio repositorio,
     IRepositorioOutboxOperacional repositorioOutbox,
     IValidadorElegibilidadeModuloSaas validadorElegibilidade)
    {
        _repositorio = repositorio;
        _repositorioOutbox = repositorioOutbox;
        _validadorElegibilidade = validadorElegibilidade;
    }

    public async Task<ReservarEnvioWhatsAppResultadoDto> ReservarAsync(
    ReservarEnvioWhatsAppRequest request,
    CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        ValidarRequisicao(request);

        var evento = await ObterEventoValidoAsync(
            request.OutboxEventId,
            cancellationToken);

        var empresaId = evento.EmpresaId!.Value;

        // OTP institucional/operacional não depende do módulo pago.
        // Todos os demais eventos exigem elegibilidade SaaS.
        if (evento.EventType != EventTypeVerificacaoWhatsApp)
        {
            var possuiAcesso =
                await _validadorElegibilidade.EmpresaPossuiAcessoAsync(
                    empresaId,
                    ModuloNotificacoesWhatsApp,
                    cancellationToken);

            if (!possuiAcesso)
            {
                throw ErroValidacao(
                    "Empresa sem elegibilidade para o módulo " +
                    "NOTIFICACOES_WHATSAPP.");
            }
        }

        var hashConteudo = CalcularHash(
            request.Telefone,
            request.Conteudo);

        var agoraUtc = DateTime.UtcNow;

        var envio = await _repositorio.TentarReservarEnvioAsync(
            empresaId,
            request.OutboxEventId,
            hashConteudo,
            agoraUtc,
            agoraUtc.Add(LeaseDuration),
            cancellationToken);

        return new ReservarEnvioWhatsAppResultadoDto(
            envio is not null,
            envio?.Id,
            envio?.Tentativas);
    }


    private async Task<OutboxOperacionalMessage> ObterEventoValidoAsync(
    Guid outboxEventId,
    CancellationToken cancellationToken)
    {
        if (outboxEventId == Guid.Empty)
        {
            throw ErroValidacao(
                "O identificador do evento é obrigatório.");
        }

        var evento = await _repositorioOutbox.ObterPorIdAsync(
            outboxEventId,
            cancellationToken);

        if (evento is null ||
            evento.TargetWorkflow != WorkflowNotificacao ||
            !evento.EmpresaId.HasValue ||
            evento.EmpresaId.Value == Guid.Empty)
        {
            throw ErroValidacao(
                "Evento não encontrado ou não pertence ao workflow " +
                "de notificações WhatsApp.");
        }

        // Confirma a empresa pelo repositório de envios,
        // preservando a validação de workflow já existente.
        var empresaId = await _repositorio.ObterEmpresaIdDoEventoAsync(
            outboxEventId,
            cancellationToken);

        if (!empresaId.HasValue ||
            empresaId.Value != evento.EmpresaId.Value)
        {
            throw ErroValidacao(
                "Não foi possível validar a empresa vinculada ao evento.");
        }

        return evento;
    }


    public async Task<bool> RegistrarAceiteAsync(
        Guid outboxEventId,
        string? providerMessageId,
        CancellationToken cancellationToken)
    {
        var empresaId = await ObterEmpresaIdAsync(
            outboxEventId,
            cancellationToken);

        return await _repositorio.RegistrarAceiteAsync(
            empresaId,
            outboxEventId,
            providerMessageId,
            DateTime.UtcNow,
            cancellationToken);
    }

    public async Task<bool> RegistrarFalhaAsync(
        Guid outboxEventId,
        string erro,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(erro))
            throw ErroValidacao("O motivo da falha deve ser informado.");

        var empresaId = await ObterEmpresaIdAsync(
            outboxEventId,
            cancellationToken);

        return await _repositorio.RegistrarFalhaAsync(
            empresaId,
            outboxEventId,
            erro,
            DateTime.UtcNow,
            cancellationToken);
    }

    public async Task<bool> RegistrarResultadoIndeterminadoAsync(
        Guid outboxEventId,
        string motivo,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(motivo))
            throw ErroValidacao(
                "O motivo do resultado indeterminado deve ser informado.");

        var empresaId = await ObterEmpresaIdAsync(
            outboxEventId,
            cancellationToken);

        return await _repositorio.RegistrarResultadoIndeterminadoAsync(
            empresaId,
            outboxEventId,
            motivo,
            DateTime.UtcNow,
            cancellationToken);
    }

    private async Task<Guid> ObterEmpresaIdAsync(
    Guid outboxEventId,
    CancellationToken cancellationToken)
    {
        var evento = await ObterEventoValidoAsync(
            outboxEventId,
            cancellationToken);

        return evento.EmpresaId!.Value;
    }

    private static void ValidarRequisicao(
        ReservarEnvioWhatsAppRequest request)
    {
        if (request.OutboxEventId == Guid.Empty)
            throw ErroValidacao("O identificador do evento é obrigatório.");

        if (string.IsNullOrWhiteSpace(request.Telefone))
            throw ErroValidacao("O telefone é obrigatório.");

        var telefone = request.Telefone.Trim();

        // Formato internacional E.164.
        if (!Regex.IsMatch(telefone, @"^\+[1-9]\d{7,14}$"))
        {
            throw ErroValidacao(
                "O telefone deve estar normalizado no formato internacional E.164.");
        }

        if (string.IsNullOrWhiteSpace(request.Conteudo))
            throw ErroValidacao("O conteúdo da mensagem é obrigatório.");

        if (request.Conteudo.Length > 4096)
            throw ErroValidacao(
                "O conteúdo da mensagem excede o limite permitido.");
    }

    private static string CalcularHash(
        string telefone,
        string conteudo)
    {
        var telefoneNormalizado = telefone.Trim();

        var dados = Encoding.UTF8.GetBytes(
            $"{telefoneNormalizado}\n{conteudo}");

        var hash = SHA256.HashData(dados);

        return Convert.ToHexString(hash);
    }

    private static CustomValidationException ErroValidacao(
        string mensagem)
    {
        return new CustomValidationException(
            new[] { mensagem });
    }
}