using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Common.Security;
using Application.Common.Tenancy;
using Application.Interfaces;
using Application.Interfaces.Agendamentos;
using Application.Operacional.Agendamentos.DTOs;

namespace Application.Operacional.Agendamentos.Queries.Handlers;

public sealed class ObterAgendamentoDetalhesHandler
    : IQueryHandler<
        ObterAgendamentoDetalhesQuery,
        AgendamentoDetalhesDto?>
{
    private const string RoleAdministrador = "AdministradorBarber";
    private const string RoleBarbeiro = "Barbeiro";

    private readonly IRepositorioGerenciarAgendamento _repositorio;
    private readonly IRepositorioProfissionalAutenticacao _repositorioProfissional;
    private readonly ITenantContext _tenantContext;
    private readonly IUsuarioLogado _usuarioLogado;

    public ObterAgendamentoDetalhesHandler(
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

    public async Task<AgendamentoDetalhesDto?> Handle(
        ObterAgendamentoDetalhesQuery query,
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

        if (query.AgendamentoId == Guid.Empty)
        {
            throw Validacao(
                "O identificador do agendamento é obrigatório.");
        }

        var ehAdministrador =
            _usuarioLogado.TemRole(RoleAdministrador);

        var ehBarbeiro =
            _usuarioLogado.TemRole(RoleBarbeiro);

        // Administrador tem prioridade caso possua as duas roles.
        if (!ehAdministrador && !ehBarbeiro)
        {
            throw Validacao(
                "O usuário não possui perfil autorizado para consultar os detalhes do agendamento.");
        }

        if (!ehAdministrador && ehBarbeiro)
        {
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

            // A autorização do barbeiro será aplicada na consulta.
            // Não confiar em identificadores enviados pelo frontend.
            var detalhes = await _repositorio.ObterDetalhesAsync(
                _tenantContext.EmpresaId,
                query.AgendamentoId,
                cancellationToken);

            if (detalhes is null)
                return null;

            if (detalhes.ProfissionalId != profissional.ProfissionalId)
            {
                return null;
            }

            return detalhes;
        }

        // Administrador pode consultar qualquer agendamento
        // pertencente à própria empresa.
        return await _repositorio.ObterDetalhesAsync(
            _tenantContext.EmpresaId,
            query.AgendamentoId,
            cancellationToken);
    }

    private static CustomValidationException Validacao(
        string mensagem) =>
        new(new[] { mensagem });
}