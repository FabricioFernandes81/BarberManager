using Application.Common.Exceptions;
using Application.Common.Security;
using Application.Common.Tenancy;
using Application.Interfaces;
using Application.Interfaces.Agendamentos;
using Domain.Entities.Agendamentos;

namespace Application.Operacional.Agendamentos.Services;

public sealed class AutorizadorAgendamentoService
    : IAutorizadorAgendamentoService
{
    private const string RoleAdministrador = "AdministradorBarber";
    private const string RoleBarbeiro = "Barbeiro";

    private readonly ITenantContext _tenantContext;
    private readonly IUsuarioLogado _usuarioLogado;
    private readonly IRepositorioProfissionalAutenticacao _repositorioProfissional;

    public AutorizadorAgendamentoService(
        ITenantContext tenantContext,
        IUsuarioLogado usuarioLogado,
        IRepositorioProfissionalAutenticacao repositorioProfissional)
    {
        _tenantContext = tenantContext;
        _usuarioLogado = usuarioLogado;
        _repositorioProfissional = repositorioProfissional;
    }

    public async Task ValidarAcessoAsync(
        Agendamento agendamento,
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

        if (agendamento.EmpresaId != _tenantContext.EmpresaId)
        {
            throw Validacao(
                "O agendamento não pertence à empresa autenticada.");
        }

        var ehAdministrador =
            _usuarioLogado.TemRole(RoleAdministrador);

        var ehBarbeiro =
            _usuarioLogado.TemRole(RoleBarbeiro);

        // Administrador tem prioridade quando possui as duas roles.
        if (ehAdministrador)
            return;

        if (!ehBarbeiro)
        {
            throw Validacao(
                "O usuário não possui perfil autorizado para operar agendamentos.");
        }

        var profissional =
            await _repositorioProfissional.ObterPorUsuarioIdAsync(
                _usuarioLogado.UsuarioId,
                cancellationToken);

        if (profissional is null)
        {
            throw Validacao(
                "Não foi encontrado um profissional vinculado ao usuário.");
        }

        if (profissional.EmpresaId != _tenantContext.EmpresaId)
        {
            throw Validacao(
                "O vínculo do profissional não corresponde à empresa autenticada.");
        }

        if (profissional.ProfissionalId != agendamento.ProfissionalId)
        {
            throw Validacao(
                "Você não possui permissão para operar agendamentos de outro profissional.");
        }
    }

    private static CustomValidationException Validacao(
        string mensagem) =>
        new(new[] { mensagem });
}