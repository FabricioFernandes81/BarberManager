namespace Application.Saas.Usuarios.Queries
{
    public class ListarUsuariosSaasQuery
    {
        public int PageNumber { get; init; } = 1;

        public int PageSize { get; init; } = 10;

        public string? SearchTerm { get; init; }

        public string? Route { get; init; }
    }
}