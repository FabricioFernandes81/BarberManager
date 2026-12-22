namespace Application.Operacional.Notificacoes.Options;

public sealed class VerificacaoWhatsAppOptions
{
    public const string SectionName = "VerificacaoWhatsApp";

    public string HashSecret { get; set; } = string.Empty;

    public int DuracaoCodigoMinutos { get; set; } = 5;
    public int MaximoTentativas { get; set; } = 5;

    public int DuracaoBloqueioMinutos { get; set; } = 15;
    public int IntervaloReenvioSegundos { get; set; } = 60;
}