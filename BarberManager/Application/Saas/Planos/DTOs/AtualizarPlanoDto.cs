namespace Application.Saas.Planos.DTOs
{
    public class AtualizarPlanoDto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal ValorMensal { get; set; }
        public decimal ValorAnual { get; set; }
        public int LimiteProfissionais { get; set; }
        public int LimiteEmpresas { get; set; }
        public bool EhTrial { get; set; }
        public int DuracaoTrialDias { get; set; }
        public List<Guid> ModuloIds { get; set; } = [];
    }
}