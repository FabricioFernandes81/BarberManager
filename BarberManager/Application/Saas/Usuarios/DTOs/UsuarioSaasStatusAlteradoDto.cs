namespace Application.Saas.Usuarios.DTOs
{
    public sealed class UsuarioSaasStatusAlteradoDto
    {
        public Guid UsuarioId { get; init; }

        public bool Ativo { get; init; }

        public DateTime DataAtualizacaoUtc { get; init; }
    }
}