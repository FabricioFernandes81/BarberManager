
namespace Application.Saas.Planos.DTOs
{
    public class PlanoDetalhesDto
    {
        public Guid Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public decimal ValorMensal { get; set; }

        public decimal ValorAnual { get; set; }

        public int LimiteProfissionais { get; set; }

        public int LimiteEmpresas { get; set; }

        public string Ativo { get; set; } = string.Empty;

        public bool EhTrial { get; set; }

        public int DuracaoTrialDias { get; set; }

        public List<ModuloPlanoDto> Modulos { get; set; } = [];
    }
}
