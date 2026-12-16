using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Common.Security;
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
    private readonly IUsuarioLogado _usuarioLogado;
    private readonly IResolvedorPermissoes _resolvedorPermissoes;
    public AtualizarRoleSaasHandler(
    IRepositorioRoleSaas repositorio,
    RoleManager<RoleEntity> roleManager,
    IUsuarioLogado usuarioLogado,
    IResolvedorPermissoes resolvedorPermissoes)
    {
        _repositorio = repositorio;
        _roleManager = roleManager;
        _usuarioLogado = usuarioLogado;
        _resolvedorPermissoes = resolvedorPermissoes;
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

        var possuiUsuarios =
    await _repositorio.ExisteUsuarioVinculadoAsync(
        role.Id,
        cancellationToken);

        if (possuiUsuarios)
        {
            var permissoesAtuais =
                await _repositorio.ObterIdsPermissoesRoleAsync(
                    role.Id,
                    cancellationToken);

            var conjuntoAtual = permissoesAtuais.ToHashSet();
            var conjuntoSolicitado = permissaoIds.ToHashSet();

            if (!conjuntoAtual.SetEquals(conjuntoSolicitado))
            {
                throw new CustomValidationException(
                    new List<string>
                    {
                "Não é permitido alterar as permissões de uma Role vinculada a usuários."
                    });
            }
        }

        if (!_usuarioLogado.IsAuthenticated ||
    _usuarioLogado.UsuarioId == Guid.Empty)
        {
            throw new CustomValidationException(
                new List<string>
                {
            "Não foi possível identificar o usuário autenticado."
                });
        }

        var permissoesUsuario =
            await _resolvedorPermissoes.ObterCodigosAsync(
                _usuarioLogado.UsuarioId,
                ContextoRole.Saas,
                cancellationToken);

        var codigosSolicitados =
            await _repositorio.ObterCodigosPermissoesSaasAsync(
                permissaoIds,
                cancellationToken);

        var permissoesPermitidas = new HashSet<string>(
            permissoesUsuario,
            StringComparer.OrdinalIgnoreCase);

        var possuiPermissaoNaoAutorizada =
            codigosSolicitados.Any(codigo =>
                !permissoesPermitidas.Contains(codigo));

        if (possuiPermissaoNaoAutorizada)
        {
            throw new CustomValidationException(
                new List<string>
                {
            "Você não possui autorização para atribuir uma ou mais permissões informadas."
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

        if (!possuiUsuarios)
        {
            await _repositorio.AtualizarPermissoesAsync(
                role.Id,
                permissaoIds,
                cancellationToken);
        }

        return new RoleSaasAtualizadaDto(
            role.Id,
            role.Name!,
            role.Descricao,
            role.Ativo,
            permissaoIds.Count);
    }
}