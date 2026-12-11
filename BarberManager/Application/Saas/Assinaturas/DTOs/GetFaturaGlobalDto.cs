
namespace Application.Saas.Assinaturas.DTOs
{
    public class GetFaturaGlobalDto
    {
        public Guid Id { get; set; }

        public Guid AssinaturaId { get; set; }

        public Guid EmpresaId { get; set; }

        public string Empresa { get; set; } = string.Empty;

        public decimal Valor { get; set; }

        public DateTime Vencimento { get; set; }

        public DateTime? DataPagamento { get; set; }

        public DateTime PeriodoInicio { get; set; }

        public DateTime PeriodoFim { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
