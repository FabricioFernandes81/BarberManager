namespace Application.Saas.Roles.DTOs
{
    public class RoleSaasCriadaDto
    {
        public Guid Id { get; init; }

        public string Nome { get; init; } = null!;

        public string? Descricao { get; init; }

        public bool Ativo { get; init; }

        public int QuantidadePermissoes { get; init; }
    }
}