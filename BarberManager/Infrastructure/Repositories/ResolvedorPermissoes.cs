
using Application.Interfaces;
using Domain.Enums.AuthUsers;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ResolvedorPermissoes : IResolvedorPermissoes
    {
        private readonly AuthDbContext _context;

        public ResolvedorPermissoes(AuthDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<string>> ObterCodigosAsync(
            Guid usuarioId,
            ContextoRole contexto,
            CancellationToken cancellationToken = default)
        {
            if (usuarioId == Guid.Empty)
                throw new ArgumentException(
                    "O identificador do usuário é obrigatório.",
                    nameof(usuarioId));

            if (!Enum.IsDefined(typeof(ContextoRole), contexto))
                throw new ArgumentOutOfRangeException(nameof(contexto));

            if (contexto == ContextoRole.Saas)
                return await ObterPermissoesSaasAsync(
                    usuarioId,
                    cancellationToken);

            return await ObterPermissoesOperacionaisAsync(
                usuarioId,
                cancellationToken);
        }


        private async Task<IReadOnlyList<string>> ObterPermissoesSaasAsync(
            Guid usuarioId,
            CancellationToken cancellationToken)
        {
            // Recupera todos os perfis SaaS vinculados ao usuário,
            // inclusive os inativos.
            var rolesSaas = await (
                from usuarioRole in _context.UserRoles.AsNoTracking()
                join role in _context.Roles.AsNoTracking()
                    on usuarioRole.RoleId equals role.Id
                where usuarioRole.UserId == usuarioId
                      && role.Contexto == ContextoRole.Saas
                select new
                {
                    role.Id,
                    role.Ativo,
                    role.EhSistema
                }
            ).ToListAsync(cancellationToken);

            // O usuário deve possuir exatamente um perfil SaaS.
            // Mais de um perfil ou nenhum perfil significa acesso negado.
            if (rolesSaas.Count != 1)
                return Array.Empty<string>();

            var roleSaas = rolesSaas[0];

            // Perfil inativo não concede permissões.
            if (!roleSaas.Ativo)
                return Array.Empty<string>();

            // Administrador de sistema recebe todo o catálogo SaaS.
            if (roleSaas.EhSistema)
            {
                return await _context.Permissoes
                    .AsNoTracking()
                    .Where(permissao =>
                        permissao.Contexto == ContextoPermissao.Saas)
                    .Select(permissao => permissao.Codigo)
                    .Distinct()
                    .ToListAsync(cancellationToken);
            }

            // Perfil comum recebe somente suas permissões diretas.
            return await (
                from rolePermissao in _context.RolePermissaoDiretas.AsNoTracking()
                join permissao in _context.Permissoes.AsNoTracking()
                    on rolePermissao.PermissaoId equals permissao.Id
                where rolePermissao.RoleId == roleSaas.Id
                      && permissao.Contexto == ContextoPermissao.Saas
                select permissao.Codigo
            )
            .Distinct()
            .ToListAsync(cancellationToken);
        }


        private async Task<IReadOnlyList<string>>
            ObterPermissoesOperacionaisAsync(
                Guid usuarioId,
                CancellationToken cancellationToken)
        {
            // Preserva a resolução operacional por grupos.
            var codigos = await (
                from usuarioRole in _context.UserRoles.AsNoTracking()
                join role in _context.Roles.AsNoTracking()
                    on usuarioRole.RoleId equals role.Id
                join roleGrupo in _context.RolePermissaos.AsNoTracking()
                    on role.Id equals roleGrupo.RoleId
                join grupoPermissao in _context.GrupoPermissaoPermissaos
                    .AsNoTracking()
                    on roleGrupo.PermissaoGupoId
                    equals grupoPermissao.PermissaoGrupoId
                join permissao in _context.Permissoes.AsNoTracking()
                    on grupoPermissao.PermissaoId equals permissao.Id
                where usuarioRole.UserId == usuarioId
                      && role.Ativo
                      && role.Contexto == ContextoRole.Operacional
                      && permissao.Contexto == ContextoPermissao.Operacional
                select permissao.Codigo
            )
            .Distinct()
            .ToListAsync(cancellationToken);

            return codigos;
        }
    }
}
