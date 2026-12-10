namespace Application.Saas.Assinaturas.DTOs
{
    public class GetFaturaAssinaturaDto
    {
        public Guid Id { get; set; }

        public Guid AssinaturaId { get; set; }

        public decimal Valor { get; set; }

        public DateTime Vencimento { get; set; }

        public DateTime? DataPagamento { get; set; }

        public DateTime PeriodoInicio { get; set; }

        public DateTime PeriodoFim { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}