namespace Application.Operacional.Usuarios.DTOs
{
    public class UsuarioOperacionalListaDto
    {
        public Guid Id { get; init; }

        public string? UserName { get; init; }

        public string? Email { get; init; }

        public bool? EmailConfirmado { get; init; }

        public List<string> Roles { get; init; } = [];

        public List<UsuarioOperacionalEmpresaDto> Empresas { get; init; }
            = [];
    }

    public class UsuarioOperacionalEmpresaDto
    {
        public Guid EmpresaId { get; init; }

        public string NomeFantasia { get; init; } = string.Empty;

        public bool VinculoAtivo { get; init; }

        public DateTime DataVinculo { get; init; }

        public DateTime? DataDesvinculo { get; init; }

        public string StatusEmpresa { get; init; } = string.Empty;
    }
}