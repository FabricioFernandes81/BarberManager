using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Interfaces;
using Application.Saas.Usuarios.DTOs;
using Domain.Entities.AuthUsers;
using Domain.Enums.AuthUsers;
using Microsoft.AspNetCore.Identity;
using RoleEntity = Domain.Entities.AuthUsers.Roles;

namespace Application.Saas.Usuarios.Commands.Handlers
{
    public sealed class AlterarStatusUsuarioSaasHandler
        : ICommandHandler<
            AlterarStatusUsuarioSaasCommand,
            UsuarioSaasStatusAlteradoDto>
    {
        private readonly UserManager<Usuario> _userManager;
        private readonly RoleManager<RoleEntity> _roleManager;
        private readonly IRepositorioUsuarioSaas _repositorio;

        public AlterarStatusUsuarioSaasHandler(
            UserManager<Usuario> userManager,
            RoleManager<RoleEntity> roleManager,
            IRepositorioUsuarioSaas repositorio)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _repositorio = repositorio;
        }

        public async Task<UsuarioSaasStatusAlteradoDto> Handle(
            AlterarStatusUsuarioSaasCommand command,
            CancellationToken cancellationToken)
        {
            if (command.UsuarioId == Guid.Empty)
            {
                throw Erro(
                    "O identificador do usuário é inválido.");
            }

            var usuario = await _userManager.FindByIdAsync(
                command.UsuarioId.ToString());

            if (usuario is null)
                throw Erro("Usuário não encontrado.");

            var nomesRoles =
                await _userManager.GetRolesAsync(usuario);

            var rolesSaas = new List<RoleEntity>();

            foreach (var nomeRole in nomesRoles)
            {
                var role = await _roleManager.FindByNameAsync(
                    nomeRole);

                if (role?.Contexto == ContextoRole.Saas)
                    rolesSaas.Add(role);
            }

            if (rolesSaas.Count != 1)
            {
                throw Erro(
                    "O usuário não possui exatamente uma Role SaaS válida.");
            }

            var roleSaas = rolesSaas.Single();

            // Protege usuários vinculados a uma Role de sistema.
            if (roleSaas.EhSistema)
            {
                throw Erro(
                    "Não é permitido alterar o status de um usuário com Role de sistema.");
            }

            var dataAtualizacaoUtc = DateTime.UtcNow;

            await _repositorio.AlterarStatusAsync(
                usuario.Id,
                command.Ativo,
                dataAtualizacaoUtc,
                cancellationToken);

            return new UsuarioSaasStatusAlteradoDto
            {
                UsuarioId = usuario.Id,
                Ativo = command.Ativo,
                DataAtualizacaoUtc = dataAtualizacaoUtc
            };
        }

        private static CustomValidationException Erro(
            string mensagem)
        {
            return new CustomValidationException(
                new[] { mensagem });
        }
    }
}