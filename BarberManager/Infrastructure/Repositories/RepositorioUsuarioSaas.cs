using Application.Interfaces;
using Application.Saas.Usuarios.DTOs;
using Domain.Entities.AuthUsers;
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

                join status in _dbContext.UsuariosSaasStatus.AsNoTracking()
on usuario.Id equals status.UsuarioId into statusJoin

                from status in statusJoin.DefaultIfEmpty()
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
                    EmailConfirmado = usuario.EmailConfirmed,
                    Ativo = status == null || status.Ativo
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

        public async Task<bool> EstaAtivoAsync(
    Guid usuarioId,
    CancellationToken cancellationToken = default)
        {
            var status = await _dbContext.UsuariosSaasStatus
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.UsuarioId == usuarioId,
                    cancellationToken);

            // Usuários antigos, ainda sem registro de status,
            // permanecem ativos por compatibilidade.
            return status?.Ativo ?? true;
        }

        public async Task AlterarStatusAsync(
            Guid usuarioId,
            bool ativo,
            DateTime dataAtualizacaoUtc,
            CancellationToken cancellationToken = default)
        {
            var status = await _dbContext.UsuariosSaasStatus
                .FirstOrDefaultAsync(
                    x => x.UsuarioId == usuarioId,
                    cancellationToken);

            if (status is null)
            {
                status = new UsuarioSaasStatus
                {
                    UsuarioId = usuarioId,
                    Ativo = ativo,
                    DataAtualizacaoUtc = dataAtualizacaoUtc
                };

                await _dbContext.UsuariosSaasStatus.AddAsync(
                    status,
                    cancellationToken);

                return;
            }

            status.Ativo = ativo;
            status.DataAtualizacaoUtc = dataAtualizacaoUtc;
        }

        public async Task<UsuarioSaasDetalheDto?> ObterPorIdAsync(
    Guid usuarioId,
    CancellationToken cancellationToken = default)
        {
            if (usuarioId == Guid.Empty)
                return null;

            var query =
                from usuario in _dbContext.Users.AsNoTracking()

                join usuarioRole in _dbContext.UserRoles.AsNoTracking()
                    on usuario.Id equals usuarioRole.UserId

                join role in _dbContext.Roles.AsNoTracking()
                    on usuarioRole.RoleId equals role.Id

                join status in _dbContext.UsuariosSaasStatus.AsNoTracking()
                    on usuario.Id equals status.UsuarioId into statusJoin

                from status in statusJoin.DefaultIfEmpty()

                where usuario.Id == usuarioId
                      && role.Contexto == ContextoRole.Saas

                      // Garante exatamente uma Role no contexto SaaS.
                      && _dbContext.UserRoles.Count(ur =>
                          ur.UserId == usuario.Id &&
                          _dbContext.Roles.Any(r =>
                              r.Id == ur.RoleId &&
                              r.Contexto == ContextoRole.Saas)) == 1

                select new UsuarioSaasDetalheDto
                {
                    Id = usuario.Id,
                    Nome = usuario.Nome ?? usuario.UserName,
                    Email = usuario.Email,
                    Telefone = usuario.PhoneNumber,

                    RoleId = role.Id,
                    Role = role.Name,
                    RoleAtiva = role.Ativo,

                    EmailConfirmado = usuario.EmailConfirmed,

                    // Ausência de registro significa ativo,
                    // mantendo compatibilidade com usuários antigos.
                    Ativo = status == null || status.Ativo
                };

            return await query.FirstOrDefaultAsync(cancellationToken);
        }


        public async Task<bool> PodeAutenticarSaasAsync(
    Guid usuarioId,
    CancellationToken cancellationToken = default)
        {
            if (usuarioId == Guid.Empty)
                return false;

            // Confirma que o usuário ainda existe.
            var usuarioExiste = await _dbContext.Users
                .AsNoTracking()
                .AnyAsync(
                    usuario => usuario.Id == usuarioId,
                    cancellationToken);

            if (!usuarioExiste)
                return false;

            // Ausência de registro de status significa ativo,
            // mantendo a compatibilidade existente.
            var status = await _dbContext.UsuariosSaasStatus
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.UsuarioId == usuarioId,
                    cancellationToken);

            if (status is not null && !status.Ativo)
                return false;

            // Recupera as Roles SaaS vinculadas ao usuário.
            var rolesSaas = await (
                from usuarioRole in _dbContext.UserRoles.AsNoTracking()
                join role in _dbContext.Roles.AsNoTracking()
                    on usuarioRole.RoleId equals role.Id
                where usuarioRole.UserId == usuarioId
                      && role.Contexto == ContextoRole.Saas
                select new
                {
                    role.Ativo
                }
            ).ToListAsync(cancellationToken);

            // Exige exatamente uma Role SaaS ativa.
            return rolesSaas.Count == 1 &&
                   rolesSaas[0].Ativo;
        }

    }
}