
using Domain.Entities.Common;
using Domain.Entities.Common.Enuns;

namespace Domain.Entities.Notificacoes;

public sealed class DesafioVerificacaoCliente : EntityBase
{
    public string TelefoneE164 { get; set; } = string.Empty;

    public string CodigoHash { get; set; } = string.Empty;

    public string CodigoProtegido { get; set; } = string.Empty;

    public StatusDesafioVerificacaoWhatsApp Status { get; set; }
        = StatusDesafioVerificacaoWhatsApp.Pendente;

    public int Tentativas { get; set; }

    public DateTime ExpiraEmUtc { get; set; }

    public DateTime? DataConfirmacaoUtc { get; set; }

    public DateTime? UltimoEnvioEmUtc { get; set; }

    public DateTime? BloqueadoAteUtc { get; set; }

    public FinalidadeDesafioVerificacaoWhatsApp Finalidade { get; set; }
        = FinalidadeDesafioVerificacaoWhatsApp.CadastroClientePublico;
}
