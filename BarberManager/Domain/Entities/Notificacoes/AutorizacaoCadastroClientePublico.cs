using Domain.Entities.Common;

namespace Domain.Entities.Notificacoes;

public sealed class AutorizacaoCadastroClientePublico : EntityBase
{
    public Guid EmpresaId { get; set; }

    public Guid DesafioId { get; set; }

    public string TelefoneE164 { get; set; } = string.Empty;

    // SHA-256 do token. O token original não será persistido.
    public string TokenHash { get; set; } = string.Empty;

    public DateTime ExpiraEmUtc { get; set; }

    public DateTime? ConsumidoEmUtc { get; set; }
}