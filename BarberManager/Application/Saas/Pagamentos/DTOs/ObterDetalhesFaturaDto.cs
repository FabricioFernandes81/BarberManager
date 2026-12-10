
namespace Application.Saas.Pagamentos.DTOs
{
    public class ObterDetalhesFaturaDto
    {
        public Guid FaturaId { get; set; }

        public Guid AssinaturaId { get; set; }

        public decimal Valor { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime Vencimento { get; set; }

        public DateTime? DataPagamento { get; set; }

        public DateTime PeriodoInicio { get; set; }

        public DateTime PeriodoFim { get; set; }

        public string? ReferenciaGateway { get; set; }

        public List<TransacaoFaturaDto> Transacoes { get; set; }
            = new();
    }
}
