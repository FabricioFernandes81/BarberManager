
using Domain.Entities.Common;

namespace Domain.Entities.Notificacoes;

public sealed class EnvioOtpInstitucional : EntityBase
{
    public Guid OutboxEventId { get; set; }

    public Guid DesafioId { get; set; }

    public StatusEnvioOtpInstitucional Status { get; set; }
        = StatusEnvioOtpInstitucional.Processando;

    public DateTime InicioProcessamentoUtc { get; set; }

    public DateTime LeaseExpiraEmUtc { get; set; }

    public DateTime? FinalizadoEmUtc { get; set; }

    public string? ProviderMessageId { get; set; }

    public string? Erro { get; set; }
}

public enum StatusEnvioOtpInstitucional
{
    Processando = 0,
    Enviado = 1,
    FalhaConfirmada = 2,
    Indeterminado = 3
}
