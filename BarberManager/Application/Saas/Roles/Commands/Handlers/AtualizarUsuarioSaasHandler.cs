using System.ComponentModel.DataAnnotations;
using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Saas.Usuarios.DTOs;
using Domain.Entities.AuthUsers;
using Domain.Enums.AuthUsers;
using Microsoft.AspNetCore.Identity;
using RoleEntity = Domain.Entities.AuthUsers.Roles;

namespace Application.Saas.Usuarios.Commands.Handlers
{
    public sealed class AtualizarUsuarioSaasHandler
        : ICommandHandler<
            AtualizarUsuarioSaasCommand,
            UsuarioSaasAtualizadoDto>
    {
        private readonly UserManager<Usuario> _userManager;
        private readonly RoleManager<RoleEntity> _roleManager;


        public AtualizarUsuarioSaasHandler(
            UserManager<Usuario> userManager,
            RoleManager<RoleEntity> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<UsuarioSaasAtualizadoDto> Handle(
            AtualizarUsuarioSaasCommand command,
            CancellationToken cancellationToken)
        {
            ValidarDados(command);

            var usuario = await _userManager.FindByIdAsync(
                command.UsuarioId.ToString());

            if (usuario is null)
                throw Erro("Usuário não encontrado.");

            // Identifica as Roles SaaS atualmente vinculadas.
            var nomesRoles = await _userManager.GetRolesAsync(usuario);

            var rolesSaas = new List<RoleEntity>();

            foreach (var nomeRole in nomesRoles)
            {
                var roleExistente =
                    await _roleManager.FindByNameAsync(nomeRole);

                if (roleExistente?.Contexto == ContextoRole.Saas)
                    rolesSaas.Add(roleExistente);
            }

            // O usuário precisa pertencer ao contexto SaaS
            // por meio de exatamente uma Role.
            if (rolesSaas.Count != 1)
            {
                throw Erro(
                    "O usuário não pertence exclusivamente a uma Role SaaS válida.");
            }

            // Valida a Role de destino.
            var novaRole = await _roleManager.FindByIdAsync(
                command.RoleId.ToString());

            if (novaRole is null ||
                novaRole.Contexto != ContextoRole.Saas ||
                !novaRole.Ativo)
            {
                throw Erro(
                    "A Role informada não existe, está inativa ou não pertence ao contexto SaaS.");
            }

            if (novaRole.EhSistema)
            {
                throw Erro(
                    "Não é permitido atribuir uma Role de sistema.");
            }

            if (string.IsNullOrWhiteSpace(novaRole.Name))
                throw Erro("A Role informada possui nome inválido.");

            var email = command.Email.Trim();

            // Verifica se outro usuário já utiliza o e-mail.
            var usuarioComEmail =
                await _userManager.FindByEmailAsync(email);

            if (usuarioComEmail is not null &&
                usuarioComEmail.Id != usuario.Id)
            {
                throw Erro(
                    "Já existe outro usuário cadastrado com este e-mail.");
            }

            // UserName segue a convenção atual: UserName = Email.
            var usuarioComLogin =
                await _userManager.FindByNameAsync(email);

            if (usuarioComLogin is not null &&
                usuarioComLogin.Id != usuario.Id)
            {
                throw Erro(
                    "Já existe outro usuário utilizando este login.");
            }

            var emailAlterado = !string.Equals(
                usuario.Email,
                email,
                StringComparison.OrdinalIgnoreCase);

            usuario.Nome = command.Nome.Trim();
            usuario.Email = email;
            usuario.UserName = email;
            usuario.PhoneNumber =
                string.IsNullOrWhiteSpace(command.Telefone)
                    ? null
                    : command.Telefone.Trim();

            // Um novo e-mail precisa passar novamente
            // pelo processo de confirmação.
            if (emailAlterado)
                usuario.EmailConfirmed = false;

            var resultadoAtualizacao =
                await _userManager.UpdateAsync(usuario);

            if (!resultadoAtualizacao.Succeeded)
            {
                throw new CustomValidationException(
                    resultadoAtualizacao.Errors
                        .Select(x => x.Description)
                        .ToList());
            }

            var roleAtual = rolesSaas.Single();

            // Altera somente a Role SaaS.
            // Vínculos operacionais e de cliente são preservados.
            if (roleAtual.Id != novaRole.Id)
            {
                var resultadoRemocao =
                    await _userManager.RemoveFromRoleAsync(
                        usuario,
                        roleAtual.Name!);

                if (!resultadoRemocao.Succeeded)
                {
                    throw new CustomValidationException(
                        resultadoRemocao.Errors
                            .Select(x => x.Description)
                            .ToList());
                }

                var resultadoAdicao =
                    await _userManager.AddToRoleAsync(
                        usuario,
                        novaRole.Name);

                if (!resultadoAdicao.Succeeded)
                {
                    throw new CustomValidationException(
                        resultadoAdicao.Errors
                            .Select(x => x.Description)
                            .ToList());
                }
            }

            return new UsuarioSaasAtualizadoDto
            {
                Id = usuario.Id,
                Nome = usuario.Nome!,
                Email = usuario.Email!,
                Telefone = usuario.PhoneNumber,
                Role = novaRole.Name,
                EmailConfirmado = usuario.EmailConfirmed
            };
        }

        private static void ValidarDados(
            AtualizarUsuarioSaasCommand command)
        {
            var erros = new List<string>();

            if (command.UsuarioId == Guid.Empty)
                erros.Add("O identificador do usuário é obrigatório.");

            if (string.IsNullOrWhiteSpace(command.Nome))
                erros.Add("O nome do usuário é obrigatório.");

            if (!string.IsNullOrWhiteSpace(command.Nome) &&
                command.Nome.Trim().Length > 150)
                erros.Add(
                    "O nome deve possuir no máximo 150 caracteres.");

            if (string.IsNullOrWhiteSpace(command.Email))
                erros.Add("O e-mail é obrigatório.");
            else if (!new EmailAddressAttribute()
                         .IsValid(command.Email.Trim()))
                erros.Add("O e-mail informado é inválido.");

            if (command.Telefone?.Length > 30)
                erros.Add(
                    "O telefone deve possuir no máximo 30 caracteres.");

            if (command.RoleId == Guid.Empty)
                erros.Add("A Role é obrigatória.");

            if (erros.Count > 0)
                throw new CustomValidationException(erros);
        }

        private static CustomValidationException Erro(
            string mensagem)
        {
            return new CustomValidationException(
                new[] { mensagem });
        }
    }
}