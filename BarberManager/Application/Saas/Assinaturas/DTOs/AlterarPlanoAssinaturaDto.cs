namespace Application.Saas.Assinaturas.DTOs
{
    public class AlterarPlanoAssinaturaDto
    {
        public Guid AlteracaoId { get; set; }

        public Guid AssinaturaId { get; set; }

        public Guid PlanoAtualId { get; set; }

        public string PlanoAtual { get; set; } = string.Empty;

        public Guid PlanoSolicitadoId { get; set; }

        public string PlanoSolicitado { get; set; } = string.Empty;

        public decimal ValorAtual { get; set; }

        public decimal ValorSolicitado { get; set; }

        public DateTime DataEfetivacaoPrevista { get; set; }

        public bool SubstituiuAlteracaoAnterior { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}