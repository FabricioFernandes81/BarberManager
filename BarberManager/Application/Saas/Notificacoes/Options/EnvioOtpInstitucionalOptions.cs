namespace Application.Saas.Notificacoes.Options;

public sealed class EnvioOtpInstitucionalOptions
{
    public const string SectionName = "Evolution";

    public string BaseUrl { get; set; } = string.Empty;

    public string GlobalApiKey { get; set; } = string.Empty;

    public string InstitutionalInstanceName { get; set; }
        = string.Empty;
}