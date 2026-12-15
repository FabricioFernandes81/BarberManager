namespace Application.Saas.Usuarios.Queries
{
    public class ListarAdministradoresBarbeariasQuery
    {
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public string? SearchTerm { get; set; }

        public string? Route { get; set; }
    }
}