namespace Domain.Entities.AuthUsers
{
    public sealed class UsuarioSaasStatus
    {
        public Guid UsuarioId { get; set; }

        public bool Ativo { get; set; } = true;

        public DateTime DataAtualizacaoUtc { get; set; }

        public Usuario Usuario { get; set; } = null!;
    }
}