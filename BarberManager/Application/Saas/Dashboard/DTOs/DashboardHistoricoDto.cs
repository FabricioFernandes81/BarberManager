
namespace Application.Saas.Dashboard.DTOs
{
    public class DashboardHistoricoDto
    {
        public DateTime DataReferencia { get; set; }

        public int QuantidadeMeses { get; set; }

        public List<DashboardHistoricoMesDto> Meses { get; set; }
            = new List<DashboardHistoricoMesDto>();
    }
}
