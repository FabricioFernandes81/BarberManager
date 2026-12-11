
namespace Application.Saas.Dashboard.Queries
{
    public class ObterDashboardHistoricoQuery
    {
        public int Meses { get; set; }

        public ObterDashboardHistoricoQuery(int meses)
        {
            Meses = meses;
        }
    }
}
