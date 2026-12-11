
namespace Application.Saas.Assinaturas.Queries
{
    public class GetFaturasGlobalQuery
    {
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public string? SearchTerm { get; set; }

        public string? Status { get; set; }

        public string? Route { get; set; }
    }
}
