namespace Application.Saas.Roles.DTOs
{
    public class RoleSaasDetalheDto
    {
        public Guid Id { get; init; }

        public string? Nome { get; init; }

        public string? Descricao { get; init; }

        public bool Ativo { get; init; }

        public bool EhSistema { get; init; }

        public List<PermissaoSaasDetalheDto> Permissoes { get; init; }
            = new();
    }
}