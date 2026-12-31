using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Common.Security;
using Application.Common.Tenancy;
using Application.Interfaces;
using Application.Interfaces.Dashboard;
using Application.Operacional.Dashboard.DTOs;
using Application.Operacional.Dashboard.Queries;

namespace Application.Operacional.Dashboard.Queries.Handlers;

public sealed class ObterDashboardOperacionalHandler
    : IQueryHandler<ObterDashboardOperacionalQuery, DashboardOperacionalDto>
{
    private const string RoleAdministrador = "AdministradorBarber";
    private const string RoleBarbeiro = "Barbeiro";
    private const string TimeZoneId = "America/Sao_Paulo";

    private readonly IRepositorioDashboardOperacional _repositorio;
    private readonly IRepositorioProfissionalAutenticacao _repositorioProfissional;
    private readonly ITenantContext _tenantContext;
    private readonly IUsuarioLogado _usuarioLogado;

    public ObterDashboardOperacionalHandler(
        IRepositorioDashboardOperacional repositorio,
        IRepositorioProfissionalAutenticacao repositorioProfissional,
        ITenantContext tenantContext,
        IUsuarioLogado usuarioLogado)
    {
        _repositorio = repositorio;
        _repositorioProfissional = repositorioProfissional;
        _tenantContext = tenantContext;
        _usuarioLogado = usuarioLogado;
    }

    public async Task<DashboardOperacionalDto> Handle(
        ObterDashboardOperacionalQuery query,
        CancellationToken cancellationToken)
    {
        if (!_usuarioLogado.IsAuthenticated ||
            _usuarioLogado.UsuarioId == Guid.Empty)
        {
            throw Validacao("O usuário precisa estar autenticado.");
        }

        if (!_tenantContext.IsAvailable ||
            _tenantContext.EmpresaId == Guid.Empty)
        {
            throw Validacao(
                "Não foi possível identificar a empresa do usuário.");
        }

        var ehAdministrador =
            _usuarioLogado.TemRole(RoleAdministrador);

        var ehBarbeiro =
            _usuarioLogado.TemRole(RoleBarbeiro);

        // Administrador tem prioridade caso possua as duas roles,
        // seguindo o comportamento do LoginHandler.
        if (!ehAdministrador && !ehBarbeiro)
        {
            throw Validacao(
                "O usuário não possui perfil autorizado para acessar o dashboard.");
        }

        Guid? profissionalId = null;

        if (!ehAdministrador && ehBarbeiro)
        {
            var profissional =
                await _repositorioProfissional.ObterPorUsuarioIdAsync(
                    _usuarioLogado.UsuarioId,
                    cancellationToken);

            if (profissional is null)
            {
                throw Validacao(
                    "Não foi encontrado um profissional ativo vinculado ao usuário.");
            }

            if (profissional.EmpresaId != _tenantContext.EmpresaId)
            {
                throw Validacao(
                    "O vínculo do profissional não corresponde à empresa autenticada.");
            }

            profissionalId = profissional.ProfissionalId;
        }

        var agora = DateTimeOffset.UtcNow;

        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(TimeZoneId);

        var agoraLocal = TimeZoneInfo.ConvertTime(agora, timeZone);

        var dataReferencia = DateOnly.FromDateTime(
            agoraLocal.DateTime);

        var inicioLocal = DateTime.SpecifyKind(
            dataReferencia.ToDateTime(TimeOnly.MinValue),
            DateTimeKind.Unspecified);

        var fimLocal = DateTime.SpecifyKind(
            dataReferencia.AddDays(1).ToDateTime(TimeOnly.MinValue),
            DateTimeKind.Unspecified);

        var inicioDia = new DateTimeOffset(
            TimeZoneInfo.ConvertTimeToUtc(inicioLocal, timeZone),
            TimeSpan.Zero);

        var fimDia = new DateTimeOffset(
            TimeZoneInfo.ConvertTimeToUtc(fimLocal, timeZone),
            TimeSpan.Zero);

        return await _repositorio.ObterResumoAsync(
            _tenantContext.EmpresaId,
            profissionalId,
            inicioDia,
            fimDia,
            agora,
            cancellationToken);
    }

    private static CustomValidationException Validacao(
        string mensagem) =>
        new(new[] { mensagem });
}