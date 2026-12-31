
using Application.Common.Middlewares.Handler;
using Application.Common.Security;
using Application.Interfaces;
using Application.Interfaces.Empresas;
using Application.Autenticacao.DTOs;
using Domain.Entities.AuthUsers;
using Domain.Enums.AuthUsers;
using Infrastructure.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Application.Autenticacao.Commands.Handlers
{
    public class LoginHandler : ICommandHandler<LoginCommand, LoginResult>
    {
        private const string RoleSaas = "Administrador";
        private const string RoleOperacional = "AdministradorBarber";
        private const string RoleBarbeiro = "Barbeiro";

        private readonly UserManager<Usuario> _userManager;
        private readonly SignInManager<Usuario> _signInManager;
        private readonly RoleManager<Roles> _roleManager;
        private readonly IRepositorioUsuarioEmpresa _repositorioUsuarioEmpresa;
        private readonly IRepositorioEmpresa _repositorioEmpresa;
        private readonly IResolvedorPermissoes _resolvedorPermissoes;
        private readonly IValidadorEmpresaAutenticacao _validadorEmpresa;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IRepositorioClienteAutenticacao _repositorioClienteAutenticacao;
        private readonly IRepositorioProfissionalAutenticacao _repositorioProfissionalAutenticacao;
        private readonly IRepositorioUsuarioSaas _repositorioUsuarioSaas;

        public LoginHandler(
            UserManager<Usuario> userManager,
            SignInManager<Usuario> signInManager,
            RoleManager<Roles> roleManager,
            IRepositorioUsuarioEmpresa repositorioUsuarioEmpresa,
            IRepositorioEmpresa repositorioEmpresa,
            IRepositorioProfissionalAutenticacao repositorioProfissionalAutenticacao,
            IValidadorEmpresaAutenticacao validadorEmpresa,
            IJwtTokenService jwtTokenService,
            IRepositorioClienteAutenticacao repositorioClienteAutenticacao,
            IResolvedorPermissoes resolvedorPermissoes,
            IRepositorioUsuarioSaas repositorioUsuarioSaas)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _repositorioUsuarioEmpresa = repositorioUsuarioEmpresa;
            _repositorioEmpresa = repositorioEmpresa;
            _repositorioProfissionalAutenticacao = repositorioProfissionalAutenticacao;
            _validadorEmpresa = validadorEmpresa;
            _jwtTokenService = jwtTokenService;
            _repositorioClienteAutenticacao = repositorioClienteAutenticacao;
            _resolvedorPermissoes = resolvedorPermissoes;
            _repositorioUsuarioSaas = repositorioUsuarioSaas;
        }

        public async Task<LoginResult> Handle(
            LoginCommand command,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(command.Email) ||
                string.IsNullOrWhiteSpace(command.Senha) ||
                !Enum.IsDefined(command.TipoAcesso))
            {
                return FalhaLogin();
            }

            var usuario = await _userManager.FindByEmailAsync(
                command.Email.Trim());

            if (usuario is null)
                return FalhaLogin();

            var resultadoSenha =
                await _signInManager.CheckPasswordSignInAsync(
                    usuario,
                    command.Senha,
                    lockoutOnFailure: true);

            if (!resultadoSenha.Succeeded)
                return FalhaLogin();

            if (command.TipoAcesso == TipoAcesso.Saas)
            {
                var usuarioSaasAtivo =
                    await _repositorioUsuarioSaas.EstaAtivoAsync(
                        usuario.Id,
                        cancellationToken);

                if (!usuarioSaasAtivo)
                    return FalhaLogin();
            }

            var nomesRoles = await _userManager.GetRolesAsync(usuario);

            var rolesAtivas = new List<string>();
            var rolesUsuario = new List<Roles>();

            foreach (var nomeRole in nomesRoles)
            {
                var role = await _roleManager.FindByNameAsync(nomeRole);

                if (role is null)
                    continue;

                rolesUsuario.Add(role);

                if (role.Ativo && role.Name is not null)
                    rolesAtivas.Add(role.Name);
            }

            string tipoUsuario;
            Guid? empresaId = null;
            Guid? profissionalId = null;

            switch (command.TipoAcesso)
            {
                case TipoAcesso.Saas:
                    {
                        var rolesSaas = rolesUsuario
                            .Where(role => role.Contexto == ContextoRole.Saas)
                            .ToList();

                        // Exatamente um perfil SaaS vinculado e ativo.
                        if (rolesSaas.Count != 1 || !rolesSaas[0].Ativo)
                            return FalhaLogin();

                        tipoUsuario = "Saas";
                        break;
                    }

                case TipoAcesso.Operacional:
                    {
                        var ehAdministrador = rolesAtivas.Contains(
                            RoleOperacional,
                            StringComparer.OrdinalIgnoreCase);

                        var ehBarbeiro = rolesAtivas.Contains(
                            RoleBarbeiro,
                            StringComparer.OrdinalIgnoreCase);

                        if (!ehAdministrador && !ehBarbeiro)
                            return FalhaLogin();

                        // O barbeiro utiliza exclusivamente a empresa
                        // vinculada ao seu cadastro profissional.
                        if (ehBarbeiro && !ehAdministrador)
                        {
                            var profissional =
                                await _repositorioProfissionalAutenticacao
                                    .ObterPorUsuarioIdAsync(
                                        usuario.Id,
                                        cancellationToken);

                            if (profissional is null)
                                return FalhaLogin();

                            if (command.EmpresaId.HasValue &&
                                command.EmpresaId.Value != profissional.EmpresaId)
                            {
                                return FalhaLogin();
                            }

                            var possuiVinculo =
                                await _repositorioUsuarioEmpresa
                                    .PossuiVinculoAtivoAsync(
                                        usuario.Id,
                                        profissional.EmpresaId,
                                        cancellationToken);

                            if (!possuiVinculo)
                                return FalhaLogin();

                            empresaId = profissional.EmpresaId;
                            profissionalId = profissional.ProfissionalId;
                        }
                        else
                        {
                            // Obtém os vínculos ativos do usuário.
                            var empresasVinculadas =
                                await _repositorioUsuarioEmpresa
                                    .ObterEmpresasAtivasAsync(
                                        usuario.Id,
                                        cancellationToken);

                            if (empresasVinculadas.Count == 0)
                                return FalhaLogin();

                            // Obtém os dados de apresentação somente
                            // das empresas ativas no SaaS.
                            var empresasDisponiveis =
                                await _repositorioEmpresa
                                    .ObterEmpresasParaSelecaoAsync(
                                        empresasVinculadas,
                                        cancellationToken);

                            if (empresasDisponiveis.Count == 0)
                                return FalhaLogin();

                            if (command.EmpresaId.HasValue)
                            {
                                // Confirma que a empresa selecionada
                                // pertence aos vínculos do usuário.
                                var possuiVinculo =
                                    empresasVinculadas.Contains(
                                        command.EmpresaId.Value);

                                if (!possuiVinculo)
                                    return FalhaLogin();

                                // Confirma também que a empresa está
                                // disponível e ativa no SaaS.
                                var empresaDisponivel =
                                    empresasDisponiveis.Any(
                                        e => e.EmpresaId == command.EmpresaId.Value);

                                if (!empresaDisponivel)
                                    return FalhaLogin();

                                empresaId = command.EmpresaId.Value;
                            }
                            else
                            {
                                // Uma única empresa disponível:
                                // login direto.
                                if (empresasDisponiveis.Count == 1)
                                {
                                    empresaId = empresasDisponiveis[0].EmpresaId;
                                }
                                else
                                {
                                    // Mais de uma empresa disponível:
                                    // solicita seleção no frontend.
                                    return new LoginResult(
                                        Sucesso: false,
                                        AccessToken: null,
                                        ExpiraEm: null,
                                        Mensagem: "Selecione a barbearia para continuar.",
                                        RequerSelecaoEmpresa: true,
                                        EmpresasDisponiveis: empresasDisponiveis);
                                }
                            }
                        }

                        // Validação final da empresa no SaaS.
                        var empresaAtiva =
                            await _validadorEmpresa.EmpresaEstaAtivaAsync(
                                empresaId!.Value,
                                cancellationToken);

                        if (!empresaAtiva)
                            return FalhaLogin();

                        tipoUsuario = "Operacional";
                        break;
                    }

                case TipoAcesso.Cliente:
                    {
                        var possuiClienteAtivo =
                            await _repositorioClienteAutenticacao
                                .PossuiClienteAtivoPorUsuarioIdAsync(
                                    usuario.Id,
                                    cancellationToken);

                        if (!possuiClienteAtivo)
                            return FalhaLogin();

                        // Cliente possui identidade global.
                        // A escolha da barbearia ocorre em outro momento.
                        tipoUsuario = "Cliente";
                        empresaId = null;
                        profissionalId = null;

                        break;
                    }

                default:
                    return FalhaLogin();
            }

            IReadOnlyList<string> permissoes;

            switch (tipoUsuario)
            {
                case "Saas":
                    permissoes =
                        await _resolvedorPermissoes.ObterCodigosAsync(
                            usuario.Id,
                            ContextoRole.Saas,
                            cancellationToken);
                    break;

                case "Operacional":
                    permissoes =
                        await _resolvedorPermissoes.ObterCodigosAsync(
                            usuario.Id,
                            ContextoRole.Operacional,
                            cancellationToken);
                    break;

                case "Cliente":
                    permissoes = Array.Empty<string>();
                    break;

                default:
                    return FalhaLogin();
            }

            var contexto = new ContextoAutenticacao(
                TipoUsuario: tipoUsuario,
                EmpresaId: empresaId,
                Permissoes: permissoes,
                ProfissionalId: profissionalId);

            var (accessToken, expiraEm) =
                await _jwtTokenService.GerarAsync(
                    usuario,
                    contexto,
                    cancellationToken);

            return new LoginResult(
                Sucesso: true,
                AccessToken: accessToken,
                ExpiraEm: expiraEm,
                Mensagem: null);
        }

        private static LoginResult FalhaLogin() =>
            new(
                Sucesso: false,
                AccessToken: null,
                ExpiraEm: null,
                Mensagem: "Email, senha, perfil ou vínculo inválido.");
    }
}
