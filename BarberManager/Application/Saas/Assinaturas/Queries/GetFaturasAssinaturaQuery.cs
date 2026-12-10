namespace Application.Saas.Assinaturas.Queries
{
    public class GetFaturasAssinaturaQuery
    {
        public Guid AssinaturaId { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public string? Route { get; set; }
    }
}