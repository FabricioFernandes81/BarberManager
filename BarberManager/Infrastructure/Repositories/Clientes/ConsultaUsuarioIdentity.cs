using Application.Interfaces.Clientes;
using Domain.Entities.AuthUsers;
using Domain.Entities.Clientes;
using Infrastructure.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public sealed class ConsultaUsuarioIdentity
        : IConsultaUsuarioIdentity
    {
        private readonly UserManager<Usuario> _userManager;
        private readonly BarbeariaOperacionalDbContext _context;
        public ConsultaUsuarioIdentity(
            UserManager<Usuario> userManager,
            BarbeariaOperacionalDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<DadosContatoUsuarioDto?> ObterContatoAsync(
            Guid usuarioId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var usuario = await _userManager.FindByIdAsync(
                usuarioId.ToString());

            if (usuario is null)
                return null;

            return new DadosContatoUsuarioDto(
                usuario.Email,
                usuario.PhoneNumber);
        }


        public async Task<Guid?> ObterUsuarioIdPorTelefoneAsync(
            string telefone,
            Guid empresaId,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(telefone))
                return null;

            cancellationToken.ThrowIfCancellationRequested();

            var telefoneNormalizado = new string(
                telefone.Where(char.IsDigit).ToArray());

            if (string.IsNullOrWhiteSpace(telefoneNormalizado))
                return null;

            // Primeiro localiza os usuários pelo telefone,
            // removendo os caracteres de formatação no SQL.
            var usuariosIds = await _userManager.Users
                .AsNoTracking()
                .Where(x => x.PhoneNumber != null)
                .Where(x =>
                    x.PhoneNumber!
                        .Replace("+", "")
                        .Replace("(", "")
                        .Replace(")", "")
                        .Replace("-", "")
                        .Replace(" ", "")
                        .Replace(".", "")
                        .Replace("/", "")
                    == telefoneNormalizado)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            if (usuariosIds.Count == 0)
                return null;

            // Agora considera somente clientes ativos
            // vinculados à empresa da instância WhatsApp.
            var clientesEncontrados = await _context.Clientes
                .AsNoTracking()
                .Where(c =>
                    usuariosIds.Contains(c.UsuarioId) &&
                    c.Ativo &&
                    c.Empresas.Any(e =>
                        e.EmpresaId == empresaId &&
                        e.Ativo))
                .Select(c => c.UsuarioId)
                .Distinct()
                .Take(2)
                .ToListAsync(cancellationToken);

            if (clientesEncontrados.Count > 1)
            {
                throw new Application.Common.Exceptions.CustomValidationException(
                    new[]
                    {
                "Existe mais de um cliente ativo com este telefone " +
                "vinculado à barbearia. É necessário revisar os cadastros."
                    });
            }

            return clientesEncontrados.SingleOrDefault();
        }


        public async Task<IReadOnlyList<Usuario>> ObterUsuariosPorTelefoneAsync(
            string telefone,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(telefone))
                return Array.Empty<Usuario>();

            cancellationToken.ThrowIfCancellationRequested();

            var telefoneNormalizado = new string(
                telefone.Where(char.IsDigit).ToArray());

            if (string.IsNullOrWhiteSpace(telefoneNormalizado))
                return Array.Empty<Usuario>();

            // Aceita telefone com ou sem código internacional 55.
            var telefoneLocal =
                telefoneNormalizado.StartsWith("55") &&
                telefoneNormalizado.Length == 13
                    ? telefoneNormalizado[2..]
                    : telefoneNormalizado;

            var telefoneE164 = $"55{telefoneLocal}";

            var usuarios = await _userManager.Users
                .Where(x => x.PhoneNumber != null)
                .Where(x =>
                    x.PhoneNumber!
                        .Replace("+", "")
                        .Replace("(", "")
                        .Replace(")", "")
                        .Replace("-", "")
                        .Replace(" ", "")
                        .Replace(".", "")
                        .Replace("/", "") == telefoneE164
                    ||
                    x.PhoneNumber!
                        .Replace("+", "")
                        .Replace("(", "")
                        .Replace(")", "")
                        .Replace("-", "")
                        .Replace(" ", "")
                        .Replace(".", "")
                        .Replace("/", "") == telefoneLocal)
                .Take(2)
                .ToListAsync(cancellationToken);

            return usuarios;
        }


        public async Task<IReadOnlyList<Usuario>> ObterUsuariosPorEmailAsync(
    string email,
    CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(email))
                return Array.Empty<Usuario>();

            cancellationToken.ThrowIfCancellationRequested();

            var emailNormalizado = _userManager.NormalizeEmail(
                email.Trim());

            if (string.IsNullOrWhiteSpace(emailNormalizado))
                return Array.Empty<Usuario>();

            return await _userManager.Users
                .AsNoTracking()
                .Where(x => x.NormalizedEmail == emailNormalizado)
                .Take(2)
                .ToListAsync(cancellationToken);
        }

    }
}