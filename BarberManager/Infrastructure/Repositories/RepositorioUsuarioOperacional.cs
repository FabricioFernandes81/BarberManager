
using Application.Interfaces;
using Application.Operacional.Usuarios.DTOs;
using Domain.Enums.AuthUsers;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class RepositorioUsuarioOperacional : IRepositorioUsuarioOperacional
    {
        private readonly AuthDbContext _authContext;
        private readonly BarbeariaSaasDbContext _saasContext;

        public RepositorioUsuarioOperacional(
            AuthDbContext authContext,
            BarbeariaSaasDbContext saasContext)
        {
            _authContext = authContext;
            _saasContext = saasContext;
        }

        public async Task<(
            List<UsuarioOperacionalListaDto> Usuarios,
            int TotalRecords)> ListarAsync(
                int pageNumber,
                int pageSize,
                string? searchTerm,
                CancellationToken cancellationToken = default)
        {
            // 1. Consulta usuários que possuem roles operacionais.
            var usuariosQuery =
                from usuarioRole in _authContext.UserRoles.AsNoTracking()
                join role in _authContext.Roles.AsNoTracking()
                    on usuarioRole.RoleId equals role.Id
                join usuario in _authContext.Users.AsNoTracking()
                    on usuarioRole.UserId equals usuario.Id
                where role.Contexto == ContextoRole.Operacional
                select new
                {
                    UsuarioId = usuario.Id,
                    usuario.UserName,
                    usuario.Email
                };

            // 2. Aplicação do filtro de pesquisa.
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var termo = searchTerm.Trim();

                usuariosQuery = usuariosQuery.Where(x =>
                    (x.UserName != null &&
                     x.UserName.Contains(termo)) ||
                    (x.Email != null &&
                     x.Email.Contains(termo)));
            }

            // 3. Agrupa para evitar usuários duplicados.
            var usuariosUnicos = usuariosQuery
                .GroupBy(x => x.UsuarioId)
                .Select(g => new
                {
                    UsuarioId = g.Key,
                    UserName = g.Select(x => x.UserName)
                        .FirstOrDefault(),
                    Email = g.Select(x => x.Email)
                        .FirstOrDefault()
                });

            // 4. Total de registros para paginação.
            var totalRecords = await usuariosUnicos
                .CountAsync(cancellationToken);

            // 5. Recupera somente os usuários da página.
            var usuariosPagina = await usuariosUnicos
                .OrderBy(x => x.UserName)
                .ThenBy(x => x.UsuarioId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            if (usuariosPagina.Count == 0)
            {
                return (
                    new List<UsuarioOperacionalListaDto>(),
                    totalRecords);
            }

            var usuarioIds = usuariosPagina
                .Select(x => x.UsuarioId)
                .ToList();

            // 6. Recupera a confirmação de e-mail.
            var confirmacoesEmail = await _authContext.Users
                .AsNoTracking()
                .Where(x => usuarioIds.Contains(x.Id))
                .Select(x => new
                {
                    x.Id,
                    x.EmailConfirmed
                })
                .ToDictionaryAsync(
                    x => x.Id,
                    x => x.EmailConfirmed,
                    cancellationToken);

            // 7. Recupera as roles operacionais.
            var roles = await (
                from usuarioRole in _authContext.UserRoles.AsNoTracking()
                join role in _authContext.Roles.AsNoTracking()
                    on usuarioRole.RoleId equals role.Id
                where usuarioIds.Contains(usuarioRole.UserId)
                    && role.Contexto == ContextoRole.Operacional
                select new
                {
                    UsuarioId = usuarioRole.UserId,
                    Role = role.Name
                })
                .ToListAsync(cancellationToken);

            // 8. Recupera os vínculos dos usuários com empresas.
            var vinculos = await _authContext.UsuarioEmpresa
                .AsNoTracking()
                .Where(x => usuarioIds.Contains(x.UsuarioId))
                .Select(x => new
                {
                    x.UsuarioId,
                    x.EmpresaId,
                    x.Ativo,
                    x.DataVinculo,
                    x.DataDesvinculo
                })
                .ToListAsync(cancellationToken);

            // 9. Recupera os dados das empresas.
            var empresaIds = vinculos
                .Select(x => x.EmpresaId)
                .Distinct()
                .ToList();

            var empresas = await _saasContext.Empresas
                .AsNoTracking()
                .Where(x => empresaIds.Contains(x.Id))
                .Select(x => new
                {
                    x.Id,
                    x.NomeFantasia,
                    x.Ativa
                })
                .ToListAsync(cancellationToken);

            var empresasPorId = empresas.ToDictionary(x => x.Id);

            // 10. Monta os DTOs.
            var resultado = usuariosPagina.Select(usuario =>
            {
                var rolesUsuario = roles
                    .Where(x => x.UsuarioId == usuario.UsuarioId)
                    .Select(x => x.Role ?? string.Empty)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct()
                    .ToList();

                var empresasUsuario = vinculos
                    .Where(x => x.UsuarioId == usuario.UsuarioId)
                    .Select(vinculo =>
                    {
                        empresasPorId.TryGetValue(
                            vinculo.EmpresaId,
                            out var empresa);

                        return new UsuarioOperacionalEmpresaDto
                        {
                            EmpresaId = vinculo.EmpresaId,

                            NomeFantasia = empresa?.NomeFantasia
                                ?? "Empresa não encontrada",

                            VinculoAtivo = vinculo.Ativo &&
                                vinculo.DataDesvinculo == null,

                            DataVinculo = vinculo.DataVinculo,

                            DataDesvinculo = vinculo.DataDesvinculo,

                            StatusEmpresa = empresa?.Ativa.ToString()
                                ?? "Não encontrada"
                        };
                    })
                    .ToList();

                return new UsuarioOperacionalListaDto
                {
                    Id = usuario.UsuarioId,
                    UserName = usuario.UserName,
                    Email = usuario.Email,

                    EmailConfirmado = confirmacoesEmail
                        .GetValueOrDefault(usuario.UsuarioId),

                    Roles = rolesUsuario,
                    Empresas = empresasUsuario
                };
            }).ToList();

            return (resultado, totalRecords);
        }
    }
}
