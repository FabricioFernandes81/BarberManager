using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Interfaces;
using Application.Saas.Roles.Commands;
using Application.Saas.Roles.DTOs;
using Domain.Enums.AuthUsers;
using Microsoft.AspNetCore.Identity;

using RoleEntity = Domain.Entities.AuthUsers.Roles;

namespace Application.Saas.Roles.Commands.Handlers;

public sealed class AtualizarRoleSaasHandler
    : ICommandHandler<AtualizarRoleSaasCommand, RoleSaasAtualizadaDto>
{
    private readonly IRepositorioRoleSaas _repositorio;
    private readonly RoleManager<RoleEntity> _roleManager;

    public AtualizarRoleSaasHandler(
        IRepositorioRoleSaas repositorio,
        RoleManager<RoleEntity> roleManager)
    {
        _repositorio = repositorio;
        _roleManager = roleManager;
    }

    public async Task<RoleSaasAtualizadaDto> Handle(
        AtualizarRoleSaasCommand command,
        CancellationToken cancellationToken)
    {
        var erros = new List<string>();

        if (command.RoleId == Guid.Empty)
            erros.Add("Identificador da Role inválido.");

        var nome = command.Nome?.Trim();

        if (string.IsNullOrWhiteSpace(nome))
            erros.Add("O nome da Role é obrigatório.");

        if (nome?.Length > 100)
            erros.Add("O nome da Role deve possuir no máximo 100 caracteres.");

        if (erros.Any())
            throw new CustomValidationException(erros);

        var role = await _roleManager.FindByIdAsync(
            command.RoleId.ToString());

        if (role is null || role.Contexto != ContextoRole.Saas)
            throw new CustomValidationException(
                new List<string> { "Role SaaS não encontrada." });

        if (role.EhSistema)
            throw new CustomValidationException(
                new List<string>
                {
                    "Não é permitido alterar uma Role de sistema."
                });

        if (await _repositorio.ExisteNomeAsync(
                nome!,
                role.Id,
                cancellationToken))
        {
            throw new CustomValidationException(
                new List<string>
                {
                    "Já existe uma Role com esse nome."
                });
        }

        var permissaoIds = command.PermissaoIds?
            .Distinct()
            .ToList() ?? new List<Guid>();

        var permissoesValidas =
            await _repositorio.ObterIdsPermissoesSaasAsync(
                permissaoIds,
                cancellationToken);

        if (permissoesValidas.Count != permissaoIds.Count)
        {
            throw new CustomValidationException(
                new List<string>
                {
                    "Uma ou mais permissões informadas são inválidas ou não pertencem ao contexto SaaS."
                });
        }

        role.Name = nome;
        role.Descricao = command.Descricao?.Trim();

        var resultado = await _roleManager.UpdateAsync(role);

        if (!resultado.Succeeded)
        {
            throw new CustomValidationException(
                resultado.Errors
                    .Select(e => e.Description)
                    .ToList());
        }

        await _repositorio.AtualizarPermissoesAsync(
            role.Id,
            permissaoIds,
            cancellationToken);

        return new RoleSaasAtualizadaDto(
            role.Id,
            role.Name!,
            role.Descricao,
            role.Ativo,
            permissaoIds.Count);
    }
}