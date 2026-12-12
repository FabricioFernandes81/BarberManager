
using Domain.Entities.Common.Enuns;

namespace Application.Saas.Planos.DTOs
{
    public class ReativarPlanoDto
    {
        public Guid Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public StatusGeral Ativo { get; set; }

        public DateTime? DataAtualizacao { get; set; }
    }
}
