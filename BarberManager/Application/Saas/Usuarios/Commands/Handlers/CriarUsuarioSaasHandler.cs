
using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Saas.Usuarios.DTOs;
using Domain.Entities.AuthUsers;
using Domain.Enums.AuthUsers;
using Microsoft.AspNetCore.Identity;
using RoleEntity = Domain.Entities.AuthUsers.Roles;
namespace Application.Saas.Usuarios.Commands.Handlers
{
    public sealed class CriarUsuarioSaasHandler
        : ICommandHandler<CriarUsuarioSaasCommand, UsuarioSaasCriadoDto>
    {
        private readonly UserManager<Usuario> _userManager;
        private readonly RoleManager<RoleEntity> _roleManager;

        public CriarUsuarioSaasHandler(
            UserManager<Usuario> userManager,
            RoleManager<RoleEntity> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<UsuarioSaasCriadoDto> Handle(
            CriarUsuarioSaasCommand command,
            CancellationToken cancellationToken)
        {
            ValidarDados(command);

            var email = command.Email.Trim();

            // Verifica se o e-mail já está cadastrado no Identity.
            var usuarioExistente =
                await _userManager.FindByEmailAsync(email);

            if (usuarioExistente is not null)
            {
                throw Erro("Já existe um usuário cadastrado com este e-mail.");
            }

            // A Role precisa existir e pertencer ao contexto SaaS.
            var role = await _roleManager.FindByIdAsync(
                command.RoleId.ToString());

            if (role is null ||
                role.Contexto != ContextoRole.Saas ||
                !role.Ativo)
            {
                throw Erro(
                    "A Role informada não existe, está inativa ou não pertence ao contexto SaaS.");
            }

            // Não permitir criação de novos superadministradores.
            if (role.EhSistema)
            {
                throw Erro(
                    "Não é permitido atribuir uma Role de sistema neste cadastro.");
            }

            if (string.IsNullOrWhiteSpace(role.Name))
            {
                throw Erro("A Role informada possui nome inválido.");
            }

            var usuario = new Usuario
            {
                Id = Guid.NewGuid(),
                Nome = command.Nome.Trim(),
                UserName = email,
                Email = email,
                PhoneNumber = string.IsNullOrWhiteSpace(command.Telefone)
                    ? null
                    : command.Telefone.Trim(),
                EmailConfirmed = false,
                PhoneNumberConfirmed = false
            };

            // O Identity aplica as regras de senha configuradas no projeto.
            var resultadoCriacao = await _userManager.CreateAsync(
                usuario,
                command.Senha);

            if (!resultadoCriacao.Succeeded)
            {
                var erros = resultadoCriacao.Errors
                    .Select(x => x.Description)
                    .ToList();

                throw new CustomValidationException(erros);
            }

            // Atribui exatamente uma Role SaaS.
            var resultadoRole = await _userManager.AddToRoleAsync(
                usuario,
                role.Name);

            if (!resultadoRole.Succeeded)
            {
                var erros = resultadoRole.Errors
                    .Select(x => x.Description)
                    .ToList();

                throw new CustomValidationException(erros);
            }

            return new UsuarioSaasCriadoDto
            {
                Id = usuario.Id,
                Nome = usuario.Nome!,
                Email = usuario.Email!,
                Telefone = usuario.PhoneNumber,
                Role = role.Name,
                EmailConfirmado = usuario.EmailConfirmed
            };
        }

        private static void ValidarDados(
            CriarUsuarioSaasCommand command)
        {
            var erros = new List<string>();

            if (string.IsNullOrWhiteSpace(command.Nome))
                erros.Add("O nome do usuário é obrigatório.");

            if (!string.IsNullOrWhiteSpace(command.Nome) &&
                command.Nome.Trim().Length > 150)
                erros.Add("O nome deve possuir no máximo 150 caracteres.");

            if (string.IsNullOrWhiteSpace(command.Email))
                erros.Add("O e-mail é obrigatório.");

            if (string.IsNullOrWhiteSpace(command.Senha))
                erros.Add("A senha é obrigatória.");

            if (command.RoleId == Guid.Empty)
                erros.Add("A Role é obrigatória.");

            if (command.Telefone?.Length > 30)
                erros.Add("O telefone deve possuir no máximo 30 caracteres.");

            if (erros.Count > 0)
                throw new CustomValidationException(erros);
        }

        private static CustomValidationException Erro(string mensagem)
        {
            return new CustomValidationException(new[] { mensagem });
        }
    }
}
