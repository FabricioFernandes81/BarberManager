using Domain.Entities.Common;
using Domain.Entities.Common.Enuns;

namespace Domain.Entities.Saas
{
    public class AlteracaoPlanoAssinatura : EntityBase
    {
        public Guid AssinaturaId { get; set; }

        public Assinatura Assinatura { get; set; } = null!;

        public Guid PlanoAnteriorId { get; set; }

        public Plano PlanoAnterior { get; set; } = null!;

        public Guid PlanoSolicitadoId { get; set; }

        public Plano PlanoSolicitado { get; set; } = null!;

        public decimal ValorAnterior { get; set; }

        public decimal ValorSolicitado { get; set; }

        public DateTime DataSolicitacao { get; set; }

        public DateTime DataEfetivacaoPrevista { get; set; }

        public DateTime? DataEfetivacao { get; set; }

        public StatusAlteracaoPlano Status { get; set; }
            = StatusAlteracaoPlano.Pendente;
    }
}