
namespace Application.Saas.Dashboard.DTOs
{
    public class DashboardResumoDto
    {
        // Empresas
        public int TotalEmpresas { get; set; }
        public int EmpresasAtivas { get; set; }
        public int EmpresasSuspensas { get; set; }
        public int EmpresasInativas { get; set; }

        // Assinaturas
        public int TotalAssinaturas { get; set; }
        public int AssinaturasAtivas { get; set; }
        public int AssinaturasPendentes { get; set; }
        public int AssinaturasSuspensas { get; set; }
        public int AssinaturasInadimplentes { get; set; }
        public int AssinaturasCanceladas { get; set; }
        public int AssinaturasExpiradas { get; set; }

        // Faturas
        public int FaturasPendentes { get; set; }
        public int FaturasVencidas { get; set; }
        public int FaturasEmProcessamento { get; set; }
        public int FaturasComFalha { get; set; }

        // Financeiro
        public decimal ReceitaRecebidaMes { get; set; }
        public int FaturasPagasMes { get; set; }


        // Comparativo financeiro
        public decimal ReceitaRecebidaMesAnterior { get; set; }

        public decimal? VariacaoReceitaPercentual { get; set; }

        // Indicadores de inadimplência
        public int AssinaturasBaseInadimplencia { get; set; }

        public decimal TaxaInadimplenciaPercentual { get; set; }


        public DateTime DataReferencia { get; set; }
    }
}
