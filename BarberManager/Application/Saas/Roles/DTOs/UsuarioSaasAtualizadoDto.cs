namespace Application.Saas.Usuarios.DTOs
{
    public sealed class UsuarioSaasAtualizadoDto
    {
        public Guid Id { get; init; }
        public string Nome { get; init; } = null!;
        public string Email { get; init; } = null!;
        public string? Telefone { get; init; }
        public string Role { get; init; } = null!;
        public bool EmailConfirmado { get; init; }
    }
}