
using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Common.Security;
using Application.Common.Tenancy;
using Application.Interfaces;
using Application.Interfaces.Agendamentos;
using Application.Operacional.Agendamentos.DTOs;

namespace Application.Operacional.Agendamentos.Queries.Handlers;

public sealed class ObterAgendaPeriodoHandler
    : IQueryHandler<
        ObterAgendaPeriodoQuery,
        ObterAgendaPeriodoDto>
{
    private const string RoleAdministrador = "AdministradorBarber";
    private const string RoleBarbeiro = "Barbeiro";

    private readonly IRepositorioGerenciarAgendamento _repositorio;
    private readonly IRepositorioProfissionalAutenticacao _repositorioProfissional;
    private readonly ITenantContext _tenantContext;
    private readonly IUsuarioLogado _usuarioLogado;

    public ObterAgendaPeriodoHandler(
        IRepositorioGerenciarAgendamento repositorio,
        IRepositorioProfissionalAutenticacao repositorioProfissional,
        ITenantContext tenantContext,
        IUsuarioLogado usuarioLogado)
    {
        _repositorio = repositorio;
        _repositorioProfissional = repositorioProfissional;
        _tenantContext = tenantContext;
        _usuarioLogado = usuarioLogado;
    }

    public async Task<ObterAgendaPeriodoDto> Handle(
        ObterAgendaPeriodoQuery query,
        CancellationToken cancellationToken)
    {
        if (!_usuarioLogado.IsAuthenticated ||
            _usuarioLogado.UsuarioId == Guid.Empty)
        {
            throw Validacao(
                "O usuário precisa estar autenticado.");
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

        // Administrador tem prioridade caso possua as duas roles.
        if (!ehAdministrador && !ehBarbeiro)
        {
            throw Validacao(
                "O usuário não possui perfil autorizado para consultar a agenda.");
        }

        if (query.Inicio == default ||
            query.Fim == default)
        {
            throw Validacao(
                "As datas inicial e final são obrigatórias.");
        }

        if (query.Inicio > query.Fim)
        {
            throw Validacao(
                "A data inicial não pode ser posterior à data final.");
        }

        if (query.PageNumber < 1)
        {
            throw Validacao(
                "O número da página deve ser maior que zero.");
        }

        if (query.PageSize < 1 || query.PageSize > 100)
        {
            throw Validacao(
                "O tamanho da página deve estar entre 1 e 100.");
        }

        var queryAutorizada = query;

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

            // Nunca confiar no ProfissionalId enviado pelo frontend.
            queryAutorizada = query with
            {
                ProfissionalId = profissional.ProfissionalId
            };
        }

        return await _repositorio.ObterAgendaPeriodoAsync(
            _tenantContext.EmpresaId,
            queryAutorizada,
            cancellationToken);
    }

    private static CustomValidationException Validacao(
        string mensagem) =>
        new(new[] { mensagem });
}
