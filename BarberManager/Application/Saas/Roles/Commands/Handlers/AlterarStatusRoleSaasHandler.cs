using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Interfaces;
using Application.Saas.Roles.Commands;
using Application.Saas.Roles.DTOs;
using Domain.Enums.AuthUsers;
using Microsoft.AspNetCore.Identity;
using RoleEntity = Domain.Entities.AuthUsers.Roles;

namespace Application.Saas.Roles.Commands.Handlers;

public sealed class AlterarStatusRoleSaasHandler
    : ICommandHandler<AlterarStatusRoleSaasCommand, RoleSaasAtualizadaDto>
{
    private readonly IRepositorioRoleSaas _repositorio;
    private readonly RoleManager<RoleEntity> _roleManager;

    public AlterarStatusRoleSaasHandler(
        IRepositorioRoleSaas repositorio,
        RoleManager<RoleEntity> roleManager)
    {
        _repositorio = repositorio;
        _roleManager = roleManager;
    }

    public async Task<RoleSaasAtualizadaDto> Handle(
        AlterarStatusRoleSaasCommand command,
        CancellationToken cancellationToken)
    {
        if (command.RoleId == Guid.Empty)
        {
            throw new CustomValidationException(
                new List<string> { "Identificador da Role inválido." });
        }

        var role = await _roleManager.FindByIdAsync(
            command.RoleId.ToString());

        if (role is null || role.Contexto != ContextoRole.Saas)
        {
            throw new CustomValidationException(
                new List<string> { "Role SaaS não encontrada." });
        }

        if (role.EhSistema)
        {
            throw new CustomValidationException(
                new List<string>
                {
                    "Não é permitido alterar o status de uma Role de sistema."
                });
        }

        if (!command.Ativo)
        {
            var possuiUsuarios =
                await _repositorio.ExisteUsuarioVinculadoAsync(
                    role.Id,
                    cancellationToken);

            if (possuiUsuarios)
            {
                throw new CustomValidationException(
                    new List<string>
                    {
                        "Não é possível desativar uma Role vinculada a usuários."
                    });
            }
        }

        role.Ativo = command.Ativo;

        var resultado = await _roleManager.UpdateAsync(role);

        if (!resultado.Succeeded)
        {
            throw new CustomValidationException(
                resultado.Errors
                    .Select(e => e.Description)
                    .ToList());
        }

        return new RoleSaasAtualizadaDto(
            role.Id,
            role.Name!,
            role.Descricao,
            role.Ativo,
            0);
    }
}