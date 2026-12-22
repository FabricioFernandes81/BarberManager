using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Common.Tenancy;
using Application.Interfaces.Notificacoes;
using Application.Operacional.Notificacoes.DTOs;
using Domain.Entities.Common.Enuns;

namespace Application.Operacional.Notificacoes.Queries.Handlers;

public sealed class ObterConfiguracaoWhatsAppHandler
    : IQueryHandler<
        ObterConfiguracaoWhatsAppQuery,
        ConfiguracaoWhatsAppDto>
{
    private readonly ITenantContext _tenantContext;
    private readonly IRepositorioConfiguracaoWhatsApp _repositorio;
    private readonly IRepositorioDesafioVerificacaoWhatsApp _repositorioVerificacao;

    public ObterConfiguracaoWhatsAppHandler(
        ITenantContext tenantContext,
        IRepositorioConfiguracaoWhatsApp repositorio,
        IRepositorioDesafioVerificacaoWhatsApp repositorioVerificacao)
    {
        _tenantContext = tenantContext;
        _repositorio = repositorio;
        _repositorioVerificacao = repositorioVerificacao;
    }

    public async Task<ConfiguracaoWhatsAppDto> Handle(
        ObterConfiguracaoWhatsAppQuery query,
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

        var numeroVerificado = false;

        if (!string.IsNullOrWhiteSpace(configuracao.NumeroWhatsApp))
        {
            var telefoneE164 = $"+{configuracao.NumeroWhatsApp}";

            numeroVerificado =
       await _repositorioVerificacao.ExisteConfirmacaoConfirmadaAsync(
           empresaId,
           telefoneE164,
           FinalidadeDesafioVerificacaoWhatsApp.ConfiguracaoWhatsApp,
           cancellationToken);
        }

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