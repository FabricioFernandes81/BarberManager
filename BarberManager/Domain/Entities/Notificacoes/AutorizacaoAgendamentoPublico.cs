
using Domain.Entities.Common;

namespace Domain.Entities.Notificacoes;

public sealed class AutorizacaoAgendamentoPublico : EntityBase
{
    public Guid EmpresaId { get; set; }

    public Guid ClienteId { get; set; }

    public Guid ServicoId { get; set; }

    public Guid ProfissionalId { get; set; }

    public DateTimeOffset DataHoraInicio { get; set; }

    // SHA-256 hexadecimal do token temporário.
    // O token original nunca será armazenado.
    public string TokenHash { get; set; } = string.Empty;

    public DateTime ExpiraEmUtc { get; set; }

    public DateTime? ConsumidoEmUtc { get; set; }
}
