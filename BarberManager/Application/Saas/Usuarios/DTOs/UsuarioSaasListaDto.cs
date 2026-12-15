namespace Application.Saas.Usuarios.DTOs
{
    public class UsuarioSaasListaDto
    {
        public Guid Id { get; init; }

        public string? Nome { get; init; }

        public string? Email { get; init; }

        public string? Role { get; init; }

        public bool RoleAtiva { get; init; }

        public bool EmailConfirmado { get; init; }

        public bool Ativo { get; init; } = true;
    }
}