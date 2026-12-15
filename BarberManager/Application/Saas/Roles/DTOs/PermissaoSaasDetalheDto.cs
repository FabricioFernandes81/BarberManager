namespace Application.Saas.Roles.DTOs
{
    public class PermissaoSaasDetalheDto
    {
        public Guid Id { get; init; }

        public string Codigo { get; init; } = null!;

        public string Nome { get; init; } = null!;

        public string Descricao { get; init; } = null!;

        public bool Selecionada { get; init; }
    }
}