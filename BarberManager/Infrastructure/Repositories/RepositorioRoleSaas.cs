using Application.Interfaces;
using Application.Saas.Roles.DTOs;
using Domain.Entities.AuthUsers;
using Domain.Enums.AuthUsers;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class RepositorioRoleSaas : IRepositorioRoleSaas
    {
        private readonly AuthDbContext _dbContext;

        public RepositorioRoleSaas(AuthDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<(
            List<RoleSaasListaDto> Roles,
            int TotalRecords)> ListarAsync(
                int pageNumber,
                int pageSize,
                string? searchTerm,
                CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Roles
                .AsNoTracking()
                .Where(role =>
                    role.Contexto == ContextoRole.Saas)
                .Select(role => new RoleSaasListaDto
                {
                    Id = role.Id,
                    Nome = role.Name,
                    Descricao = role.Descricao,
                    Ativo = role.Ativo,
                    EhSistema = role.EhSistema,

                    QuantidadeUsuarios = _dbContext.UserRoles
                        .Count(usuarioRole =>
                            usuarioRole.RoleId == role.Id),

                    QuantidadePermissoes =
                        _dbContext.RolePermissaoDiretas
                            .Count(permissao =>
                                permissao.RoleId == role.Id)
                });

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var termo = searchTerm.Trim();

                query = query.Where(role =>
                    (role.Nome != null &&
                     role.Nome.Contains(termo)) ||
                    (role.Descricao != null &&
                     role.Descricao.Contains(termo)));
            }

            var totalRecords = await query.CountAsync(
                cancellationToken);

            var roles = await query
                .OrderBy(role => role.Nome)
                .ThenBy(role => role.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (roles, totalRecords);
        }

        public async Task<List<PermissaoSaasDto>> ListarPermissoesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.Permissoes
                .AsNoTracking()
                .Where(permissao =>
                    permissao.Contexto == ContextoPermissao.Saas)
                .OrderBy(permissao => permissao.Nome)
                .Select(permissao => new PermissaoSaasDto
                {
                    Id = permissao.Id,
                    Codigo = permissao.Codigo,
                    Nome = permissao.Nome,
                    Descricao = permissao.Descricao
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<RoleSaasDetalheDto?> ObterPorIdAsync(
    Guid roleId,
    CancellationToken cancellationToken = default)
        {
            if (roleId == Guid.Empty)
                return null;

            var role = await _dbContext.Roles
                .AsNoTracking()
                .Where(r =>
                    r.Id == roleId &&
                    r.Contexto == ContextoRole.Saas)
                .Select(r => new
                {
                    r.Id,
                    r.Name,
                    r.Descricao,
                    r.Ativo,
                    r.EhSistema
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (role is null)
                return null;

            var permissoesSelecionadas = await _dbContext.RolePermissaoDiretas
                .AsNoTracking()
                .Where(rp => rp.RoleId == roleId)
                .Select(rp => rp.PermissaoId)
                .ToListAsync(cancellationToken);

            var idsSelecionados = permissoesSelecionadas.ToHashSet();

            var permissoes = await _dbContext.Permissoes
                .AsNoTracking()
                .Where(p => p.Contexto == ContextoPermissao.Saas)
                .OrderBy(p => p.Nome)
                .Select(p => new PermissaoSaasDetalheDto
                {
                    Id = p.Id,
                    Codigo = p.Codigo,
                    Nome = p.Nome,
                    Descricao = p.Descricao,
                    Selecionada = role.EhSistema ||
                        idsSelecionados.Contains(p.Id)
                })
                .ToListAsync(cancellationToken);

            return new RoleSaasDetalheDto
            {
                Id = role.Id,
                Nome = role.Name,
                Descricao = role.Descricao,
                Ativo = role.Ativo,
                EhSistema = role.EhSistema,
                Permissoes = permissoes
            };
        }

        public async Task<bool> ExisteNomeAsync(
     string nome,
     Guid roleIdIgnorada,
     CancellationToken cancellationToken = default)
        {
            var nomeNormalizado = nome.Trim().ToUpperInvariant();

            return await _dbContext.Roles
                .AsNoTracking()
                .AnyAsync(
                    r => r.Id != roleIdIgnorada &&
                         r.NormalizedName == nomeNormalizado,
                    cancellationToken);
        }

        public async Task<bool> ExisteNomeAsync(
    string nome,
    CancellationToken cancellationToken = default)
        {
            var nomeNormalizado = nome.Trim().ToUpperInvariant();

            return await _dbContext.Roles
                .AsNoTracking()
                .AnyAsync(r =>
                    r.NormalizedName == nomeNormalizado,
                    cancellationToken);
        }

        public async Task<List<Guid>> ObterIdsPermissoesSaasAsync(
    IReadOnlyCollection<Guid> permissaoIds,
    CancellationToken cancellationToken = default)
        {
            if (permissaoIds.Count == 0)
                return new List<Guid>();

            return await _dbContext.Permissoes
                .AsNoTracking()
                .Where(p =>
                    permissaoIds.Contains(p.Id) &&
                    p.Contexto == ContextoPermissao.Saas)
                .Select(p => p.Id)
                .ToListAsync(cancellationToken);
        }


        public async Task AssociarPermissoesAsync(
    Guid roleId,
    IReadOnlyCollection<Guid> permissaoIds,
    CancellationToken cancellationToken = default)
        {
            if (permissaoIds.Count == 0)
                return;

            var vinculos = permissaoIds
                .Distinct()
                .Select(permissaoId => new RolePermissaoDireta
                {
                    RoleId = roleId,
                    PermissaoId = permissaoId
                })
                .ToList();

            await _dbContext.RolePermissaoDiretas.AddRangeAsync(
                vinculos,
                cancellationToken);
        }


        public async Task AtualizarPermissoesAsync(
    Guid roleId,
    IReadOnlyCollection<Guid> permissaoIds,
    CancellationToken cancellationToken = default)
        {
            var permissoesAtuais = await _dbContext.RolePermissaoDiretas
                .Where(rp => rp.RoleId == roleId)
                .ToListAsync(cancellationToken);

            _dbContext.RolePermissaoDiretas.RemoveRange(permissoesAtuais);

            var novasPermissoes = permissaoIds
                .Distinct()
                .Select(permissaoId => new RolePermissaoDireta
                {
                    RoleId = roleId,
                    PermissaoId = permissaoId
                });

            await _dbContext.RolePermissaoDiretas.AddRangeAsync(
                novasPermissoes,
                cancellationToken);
        }

        public async Task<bool> ExisteUsuarioVinculadoAsync(
    Guid roleId,
    CancellationToken cancellationToken = default)
        {
            return await _dbContext.UserRoles
                .AsNoTracking()
                .AnyAsync(
                    ur => ur.RoleId == roleId,
                    cancellationToken);
        }


        public Task<int> ContarPermissoesAsync(
    Guid roleId,
    CancellationToken cancellationToken = default)
        {
            return _dbContext.RolePermissaoDiretas
                .AsNoTracking()
                .CountAsync(
                    rp => rp.RoleId == roleId,
                    cancellationToken);
        }


        public async Task<List<string>> ObterCodigosPermissoesSaasAsync(
    IReadOnlyCollection<Guid> permissaoIds,
    CancellationToken cancellationToken = default)
        {
            if (permissaoIds is null || permissaoIds.Count == 0)
                return new List<string>();

            return await _dbContext.Permissoes
                .AsNoTracking()
                .Where(p =>
                    permissaoIds.Contains(p.Id) &&
                    p.Contexto == ContextoPermissao.Saas)
                .Select(p => p.Codigo)
                .Distinct()
                .ToListAsync(cancellationToken);
        }


        public async Task<List<Guid>> ObterIdsPermissoesRoleAsync(
    Guid roleId,
    CancellationToken cancellationToken = default)
        {
            return await _dbContext.RolePermissaoDiretas
                .AsNoTracking()
                .Where(rp => rp.RoleId == roleId)
                .Select(rp => rp.PermissaoId)
                .ToListAsync(cancellationToken);
        }
    }
}