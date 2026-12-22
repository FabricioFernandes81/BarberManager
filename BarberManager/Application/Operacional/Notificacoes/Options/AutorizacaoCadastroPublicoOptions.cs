namespace Application.Operacional.Notificacoes.Options;

public sealed class AutorizacaoCadastroPublicoOptions
{
    public const string SectionName =
        "AutorizacaoCadastroPublico";

    public int DuracaoMinutos { get; set; } = 10;
}