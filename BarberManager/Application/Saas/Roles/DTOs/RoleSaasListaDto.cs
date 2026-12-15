namespace Application.Saas.Roles.DTOs
{
    public class RoleSaasListaDto
    {
        public Guid Id { get; init; }

        public string? Nome { get; init; }

        public string? Descricao { get; init; }

      

        public bool EhSistema { get; init; }

        public int QuantidadeUsuarios { get; init; }

        public int QuantidadePermissoes { get; init; }
        public bool Ativo { get; init; } = true;
    }
}