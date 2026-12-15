using Application.Interfaces;
using Application.Saas.Usuarios.DTOs;
using Domain.Enums.AuthUsers;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class RepositorioUsuarioSaas : IRepositorioUsuarioSaas
    {
        private readonly AuthDbContext _dbContext;

        public RepositorioUsuarioSaas(AuthDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<(
            List<UsuarioSaasListaDto> Usuarios,
            int TotalRecords)> ListarAsync(
                int pageNumber,
                int pageSize,
                string? searchTerm,
                CancellationToken cancellationToken = default)
        {
            var query =
                from usuario in _dbContext.Users.AsNoTracking()

                join usuarioRole in _dbContext.UserRoles.AsNoTracking()
                    on usuario.Id equals usuarioRole.UserId

                join role in _dbContext.Roles.AsNoTracking()
                    on usuarioRole.RoleId equals role.Id

                where role.Contexto == ContextoRole.Saas

                    && _dbContext.UserRoles.Count(ur =>
                        ur.UserId == usuario.Id &&
                        _dbContext.Roles.Any(r =>
                            r.Id == ur.RoleId &&
                            r.Contexto == ContextoRole.Saas)) == 1

                select new UsuarioSaasListaDto
                {
                    Id = usuario.Id,
                    Nome = usuario.Nome ?? usuario.UserName,
                    Email = usuario.Email,
                    Role = role.Name,
                    RoleAtiva = role.Ativo,
                    EmailConfirmado = usuario.EmailConfirmed
                };

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var termo = searchTerm.Trim();

                query = query.Where(usuario =>
                    (usuario.Nome != null &&
                     usuario.Nome.Contains(termo)) ||
                    (usuario.Email != null &&
                     usuario.Email.Contains(termo)));
            }

            var totalRecords = await query.CountAsync(
                cancellationToken);

            var usuarios = await query
                .OrderBy(usuario => usuario.Nome)
                .ThenBy(usuario => usuario.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (usuarios, totalRecords);
        }
    }
}