
using Application.Interfaces;
using Application.Saas.Usuarios.DTOs;
using Domain.Enums.AuthUsers;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class RepositorioAdministradoresBarbearias
        : IRepositorioAdministradoresBarbearias
    {
        private const string RoleAdministradorBarber =
            "AdministradorBarber";

        private readonly AuthDbContext _authContext;
        private readonly BarbeariaSaasDbContext _saasContext;

        public RepositorioAdministradoresBarbearias(
            AuthDbContext authContext,
            BarbeariaSaasDbContext saasContext)
        {
            _authContext = authContext;
            _saasContext = saasContext;
        }

        public async Task<(
            List<UsuarioAdministradorBarberListaDto> Usuarios,
            int TotalRegistros
        )> ListarAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            CancellationToken cancellationToken = default)
        {
            // 1. Buscar usuários que possuem a role
            // AdministradorBarber ativa no contexto operacional.
            var administradores = await (
                from usuario in _authContext.Users.AsNoTracking()
                join usuarioRole in _authContext.UserRoles.AsNoTracking()
                    on usuario.Id equals usuarioRole.UserId
                join role in _authContext.Roles.AsNoTracking()
                    on usuarioRole.RoleId equals role.Id
                where role.Name == RoleAdministradorBarber
                      && role.Ativo
                      && role.Contexto == ContextoRole.Operacional
                select new
                {
                    UsuarioId = usuario.Id,
                    usuario.Email,
                    usuario.EmailConfirmed
                })
                .Distinct()
                .ToListAsync(cancellationToken);

            if (administradores.Count == 0)
            {
                return (new List<UsuarioAdministradorBarberListaDto>(), 0);
            }

            var administradoresPorId = administradores
                .GroupBy(x => x.UsuarioId)
                .ToDictionary(
                    grupo => grupo.Key,
                    grupo => grupo.First());

            var idsAdministradores = administradoresPorId.Keys.ToList();

            // 2. Consultar responsáveis e empresas no contexto SaaS.
            var query = _saasContext.Responsaveis
                .AsNoTracking()
                .Where(responsavel =>
                    idsAdministradores.Contains(responsavel.UsuarioId))
                .SelectMany(
                    responsavel => responsavel.Empresas,
                    (responsavel, empresa) => new
                    {
                        UsuarioId = responsavel.UsuarioId,
                        ResponsavelId = responsavel.Id,
                        EmpresaId = empresa.Id,
                        NomeProprietario = responsavel.Nome,
                        NomeEmpresa = empresa.NomeFantasia,
                        StatusEmpresa = empresa.Ativa.ToString()
                    });

            // 3. Aplicar pesquisa por proprietário,
            // empresa ou e-mail do usuário.
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var termo = searchTerm.Trim();

                var idsPorEmail = administradores
                    .Where(x =>
                        !string.IsNullOrWhiteSpace(x.Email) &&
                        x.Email.Contains(
                            termo,
                            StringComparison.OrdinalIgnoreCase))
                    .Select(x => x.UsuarioId)
                    .Distinct()
                    .ToList();

                query = query.Where(x =>
                    x.NomeProprietario.Contains(termo) ||
                    x.NomeEmpresa.Contains(termo) ||
                    idsPorEmail.Contains(x.UsuarioId));
            }

            // 4. Contar os registros antes da paginação.
            var totalRegistros = await query.CountAsync(
                cancellationToken);

            // 5. Paginar diretamente no banco de dados.
            var registros = await query
                .OrderBy(x => x.NomeEmpresa)
                .ThenBy(x => x.NomeProprietario)
                .ThenBy(x => x.EmpresaId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            // 6. Completar os dados do Identity.
            var resultado = registros
                .Select(registro =>
                {
                    var usuario = administradoresPorId[
                        registro.UsuarioId];

                    return new UsuarioAdministradorBarberListaDto
                    {
                        UsuarioId = registro.UsuarioId,
                        ResponsavelId = registro.ResponsavelId,
                        EmpresaId = registro.EmpresaId,
                        NomeProprietario = registro.NomeProprietario,
                        NomeEmpresa = registro.NomeEmpresa,
                        Email = usuario.Email ?? string.Empty,
                        EmailConfirmado = usuario.EmailConfirmed,
                        StatusEmpresa = registro.StatusEmpresa
                    };
                })
                .ToList();

            return (resultado, totalRegistros);
        }
    }
}
