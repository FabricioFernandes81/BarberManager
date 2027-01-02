using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Interfaces.Agendamentos;
using Application.Interfaces.Empresas;
using Application.Operacional.Agendamentos.DTOs;

namespace Application.Publico.Agendamentos.Queries.Handlers;

public sealed class ObterDisponibilidadePublicaHandler
    : IQueryHandler<
        ObterDisponibilidadePublicaQuery,
        DisponibilidadeAgendaDto?>
{
    private readonly IRepositorioBarbeariaPublica _repositorioBarbearia;
    private readonly IDisponibilidadeAgendaService _disponibilidadeService;

    public ObterDisponibilidadePublicaHandler(
        IRepositorioBarbeariaPublica repositorioBarbearia,
        IDisponibilidadeAgendaService disponibilidadeService)
    {
        _repositorioBarbearia = repositorioBarbearia;
        _disponibilidadeService = disponibilidadeService;
    }

    public async Task<DisponibilidadeAgendaDto?> Handle(
        ObterDisponibilidadePublicaQuery query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.Slug))
        {
            throw new CustomValidationException(
                new[] { "O slug da barbearia é obrigatório." });
        }

        if (query.ProfissionalId == Guid.Empty ||
            query.ServicoId == Guid.Empty)
        {
            throw new CustomValidationException(
                new[] { "Profissional e serviço devem ser informados." });
        }

        if (query.Data == default)
        {
            throw new CustomValidationException(
                new[] { "A data da consulta é obrigatória." });
        }

        var empresaId =
            await _repositorioBarbearia.ObterEmpresaIdAtivaPorSlugAsync(
                query.Slug.Trim(),
                cancellationToken);

        if (!empresaId.HasValue)
            return null;

        try
        {
            return await _disponibilidadeService.ObterAsync(
                empresaId.Value,
                query.ProfissionalId,
                    new[] { query.ServicoId },
                query.Data,
                cancellationToken);
        }
        catch (ArgumentException ex)
        {
            throw new CustomValidationException(
                new[] { ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            throw new CustomValidationException(
                new[] { ex.Message });
        }
    }
}