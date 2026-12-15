using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Interfaces;
using Application.Saas.Roles.DTOs;
using Domain.Enums.AuthUsers;
using Microsoft.AspNetCore.Identity;
using RoleEntity = Domain.Entities.AuthUsers.Roles;

namespace Application.Saas.Roles.Commands.Handlers
{
    public class CriarRoleSaasHandler :
        ICommandHandler<CriarRoleSaasCommand, RoleSaasCriadaDto>
    {
        private readonly IRepositorioRoleSaas _repositorio;
        private readonly RoleManager<RoleEntity> _roleManager;

        public CriarRoleSaasHandler(
            IRepositorioRoleSaas repositorio,
              RoleManager<RoleEntity> roleManager)
        {
            _repositorio = repositorio;
            _roleManager = roleManager;
        }

        public async Task<RoleSaasCriadaDto> Handle(
            CriarRoleSaasCommand command,
            CancellationToken cancellationToken)
        {
            var erros = new List<string>();

            if (string.IsNullOrWhiteSpace(command.Nome))
                erros.Add("O nome da Role é obrigatório.");

            if (command.Nome?.Trim().Length > 100)
                erros.Add("O nome da Role não pode ultrapassar 100 caracteres.");

            if (command.PermissaoIds is null)
                erros.Add("A lista de permissões deve ser informada.");

            if (erros.Count > 0)
                throw new CustomValidationException(erros);

            var nome = command.Nome.Trim();

            if (await _repositorio.ExisteNomeAsync(
                nome, cancellationToken))
            {
                throw ErroValidacao(
                    "Já existe uma Role com esse nome.");
            }

            var permissaoIds = command.PermissaoIds
                .Distinct()
                .ToList();

            var permissoesValidas =
                await _repositorio.ObterIdsPermissoesSaasAsync(
                    permissaoIds,
                    cancellationToken);

            if (permissoesValidas.Count != permissaoIds.Count)
            {
                throw ErroValidacao(
                    "Uma ou mais permissões informadas não existem " +
                    "ou não pertencem ao contexto SaaS.");
            }

            var role = new RoleEntity
            {
                Id = Guid.NewGuid(),
                Name = nome,
                Descricao = command.Descricao?.Trim(),
                Ativo = true,
                EhSistema = false,
                Contexto = ContextoRole.Saas
            };

            var resultadoIdentity =
                await _roleManager.CreateAsync(role);

            if (!resultadoIdentity.Succeeded)
            {
                var mensagens = resultadoIdentity.Errors
                    .Select(e => e.Description)
                    .ToList();

                throw new CustomValidationException(mensagens);
            }

            await _repositorio.AssociarPermissoesAsync(
                role.Id,
                permissaoIds,
                cancellationToken);

            return new RoleSaasCriadaDto
            {
                Id = role.Id,
                Nome = role.Name!,
                Descricao = role.Descricao,
                Ativo = role.Ativo,
                QuantidadePermissoes = permissaoIds.Count
            };
        }

        private static CustomValidationException ErroValidacao(
            string mensagem)
        {
            return new CustomValidationException(
                new[] { mensagem });
        }
    }
}