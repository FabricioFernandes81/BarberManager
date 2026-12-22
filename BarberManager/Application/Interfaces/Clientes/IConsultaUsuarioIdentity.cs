using Domain.Entities.AuthUsers;
using Domain.Entities.Clientes;

namespace Application.Interfaces.Clientes
{
    public interface IConsultaUsuarioIdentity
    {
        Task<DadosContatoUsuarioDto?> ObterContatoAsync(
            Guid usuarioId,
            CancellationToken cancellationToken = default);

        Task<Guid?> ObterUsuarioIdPorTelefoneAsync(
       string telefone,
       Guid empresaId,
       CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Usuario>> ObterUsuariosPorTelefoneAsync(
    string telefone,
    CancellationToken cancellationToken = default);


        Task<IReadOnlyList<Usuario>> ObterUsuariosPorEmailAsync(
    string email,
    CancellationToken cancellationToken = default);
    }


    public sealed record DadosContatoUsuarioDto(
        string? Email,
        string? Telefone);


}