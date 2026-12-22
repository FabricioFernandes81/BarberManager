using Domain.Entities.Common;
using Domain.Entities.Common.Enuns;

namespace Domain.Entities.Notificacoes;

public sealed class DesafioVerificacaoWhatsApp : EntityBase
{
    public Guid EmpresaId { get; set; }

    // Telefone armazenado no formato internacional E.164.
    // Exemplo: +5511999999999
    public string TelefoneE164 { get; set; } = string.Empty;

    // SHA-256 do código, utilizado na validação.
    public string CodigoHash { get; set; } = string.Empty;

    // Código protegido por ASP.NET Core Data Protection.
    // Utilizado exclusivamente para permitir o envio pelo WhatsApp.
    public string CodigoProtegido { get; set; } = string.Empty;

    public StatusDesafioVerificacaoWhatsApp Status { get; set; }
        = StatusDesafioVerificacaoWhatsApp.Pendente;

    public int Tentativas { get; set; }

    public DateTime ExpiraEmUtc { get; set; }

    public DateTime? DataConfirmacaoUtc { get; set; }

    public DateTime? UltimoEnvioEmUtc { get; set; }

    public DateTime? BloqueadoAteUtc { get; set; }

    public FinalidadeDesafioVerificacaoWhatsApp Finalidade { get; set; }
    = FinalidadeDesafioVerificacaoWhatsApp.ConfiguracaoWhatsApp;
}