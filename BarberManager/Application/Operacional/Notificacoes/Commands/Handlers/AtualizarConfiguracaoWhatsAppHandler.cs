using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Common.Tenancy;
using Application.Interfaces.Notificacoes;
using Application.Operacional.Notificacoes.DTOs;
using Domain.Entities.Common.Enuns;

namespace Application.Operacional.Notificacoes.Commands.Handlers;

public sealed class AtualizarConfiguracaoWhatsAppHandler
    : ICommandHandler<AtualizarConfiguracaoWhatsAppCommand, ConfiguracaoWhatsAppDto>
{
    private readonly ITenantContext _tenantContext;
    private readonly IRepositorioConfiguracaoWhatsApp _repositorio;
    private readonly IRepositorioDesafioVerificacaoWhatsApp _repositorioVerificacao;

    public AtualizarConfiguracaoWhatsAppHandler(
        ITenantContext tenantContext,
        IRepositorioConfiguracaoWhatsApp repositorio,
        IRepositorioDesafioVerificacaoWhatsApp repositorioVerificacao)
    {
        _tenantContext = tenantContext;
        _repositorio = repositorio;
        _repositorioVerificacao = repositorioVerificacao;
    }

    public async Task<ConfiguracaoWhatsAppDto> Handle(
        AtualizarConfiguracaoWhatsAppCommand command,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsAvailable ||
            _tenantContext.EmpresaId == Guid.Empty)
        {
            throw new UnauthorizedAccessException(
                "Não foi possível identificar a empresa do usuário.");
        }

        var empresaId = _tenantContext.EmpresaId;

        var configuracao = await _repositorio.ObterPorEmpresaAsync(
            empresaId,
            cancellationToken);

        if (configuracao is null)
        {
            throw new CustomValidationException(
                new[] { "Configuração WhatsApp não encontrada." });
        }

        string? numeroWhatsApp = null;
        var numeroVerificado = false;

        if (!string.IsNullOrWhiteSpace(command.NumeroWhatsApp))
        {
            numeroWhatsApp = new string(
                command.NumeroWhatsApp
                    .Where(char.IsDigit)
                    .ToArray());

            if (numeroWhatsApp.Length is < 10 or > 15)
            {
                throw new CustomValidationException(
                    new[]
                    {
                        "O número WhatsApp deve possuir entre 10 e 15 dígitos, incluindo o código do país."
                    });
            }

            var telefoneE164 = $"+{numeroWhatsApp}";

            numeroVerificado =
     await _repositorioVerificacao.ExisteConfirmacaoConfirmadaAsync(
         empresaId,
         telefoneE164,
         FinalidadeDesafioVerificacaoWhatsApp.ConfiguracaoWhatsApp,
         cancellationToken);

            if (!numeroVerificado)
            {
                throw new CustomValidationException(
                    new[]
                    {
                        "O número WhatsApp ainda não foi verificado. Solicite e confirme o código de verificação antes de salvar."
                    });
            }
        }

        configuracao.NumeroWhatsApp = numeroWhatsApp;

        // Sem número cadastrado, a integração não pode permanecer ativa.
        configuracao.Ativo =
            numeroWhatsApp is not null && command.Ativo;

        await _repositorio.AtualizarAsync(
            configuracao,
            cancellationToken);

        return new ConfiguracaoWhatsAppDto(
            configuracao.Id,
            configuracao.InstanceName,
            configuracao.NumeroWhatsApp,
            configuracao.StatusConexao,
            configuracao.Ativo,
            configuracao.DataConexao,
            numeroVerificado
        );
    }
}