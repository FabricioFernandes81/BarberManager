namespace Application.Saas.Modulos.DTOs
{
    public class ModuloDisponivelDto
    {
        public Guid Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Codigo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;
    }
}