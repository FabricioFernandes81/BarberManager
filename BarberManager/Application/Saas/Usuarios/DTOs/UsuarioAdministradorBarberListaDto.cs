namespace Application.Saas.Usuarios.DTOs
{
    public class UsuarioAdministradorBarberListaDto
    {
        public Guid UsuarioId { get; set; }

        public Guid ResponsavelId { get; set; }

        public Guid EmpresaId { get; set; }

        public string NomeProprietario { get; set; }
            = string.Empty;

        public string NomeEmpresa { get; set; }
            = string.Empty;

        public string Email { get; set; }
            = string.Empty;

        public bool EmailConfirmado { get; set; }

        public string StatusEmpresa { get; set; }
            = string.Empty;
    }
}