
namespace Application.Saas.Dashboard.DTOs
{
    public class DashboardHistoricoMesDto
    {
        public int Ano { get; set; }

        public int Mes { get; set; }

        public int NovasAssinaturas { get; set; }

        public int Cancelamentos { get; set; }

        public decimal ReceitaRecebida { get; set; }

        public int FaturasPagas { get; set; }
    }
}
