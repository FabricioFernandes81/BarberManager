namespace Application.Operacional.Profissionais.DTOs
{
    public sealed record GerenciarServicosProfissionalDto(
        Guid ServicoId,
        decimal? ValorPersonalizado,
        int? DuracaoPersonalizada
    );
}