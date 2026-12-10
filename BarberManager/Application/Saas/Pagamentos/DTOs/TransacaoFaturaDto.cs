
namespace Application.Saas.Pagamentos.DTOs
{
    public class TransacaoFaturaDto
    {
        public Guid Id { get; set; }

        public string Provedor { get; set; } = string.Empty;

        public string? ReferenciaGateway { get; set; }

        public string? ReferenciaClienteAsaas { get; set; }

        public decimal Valor { get; set; }

        public string MetodoPagamento { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime DataCadastro { get; set; }

        public DateTime? DataProcessamento { get; set; }

        public string? CodigoErro { get; set; }

        public string? MensagemErro { get; set; }
    }
}
