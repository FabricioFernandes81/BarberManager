
namespace Application.Saas.Empresas.DTOs
{
    public class GetEmpresaDetalhesDto
    {
        // Dados cadastrais
        public Guid Id { get; set; }
        public string? RazaoSocial { get; set; }
        public string NomeFantasia { get; set; } = string.Empty;
        public string? CNPJ { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }

        // Situação de acesso
        public string Status { get; set; } = string.Empty;
        public DateTime? DataBloqueio { get; set; }
        public string? MotivoBloqueio { get; set; }

        // Responsável cadastrado
        public ResponsavelEmpresaDto? Responsavel { get; set; }

        // Assinatura mais recente
        public AssinaturaEmpresaDto? Assinatura { get; set; }
    }

    public class ResponsavelEmpresaDto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string? CPF { get; set; }
    }

    public class AssinaturaEmpresaDto
    {
        public Guid Id { get; set; }
        public string Plano { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public string PeriodicidadeCobranca { get; set; } = string.Empty;

        public DateTime DataInicio { get; set; }
        public DateTime DataVencimento { get; set; }
        public DateTime? DataUltimoPagamento { get; set; }
        public DateTime? DataCancelamento { get; set; }

        public bool RenovacaoAutomatica { get; set; }
        public bool Trial { get; set; }
        public DateTime? DataFimTrial { get; set; }
    }
}
