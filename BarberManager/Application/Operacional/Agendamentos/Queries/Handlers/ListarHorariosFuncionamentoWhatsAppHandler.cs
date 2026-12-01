using Application.Common.Middlewares.Handler;
using Application.Interfaces.Agendamentos;
using Application.Interfaces.Notificacoes;
using Application.Operacional.Agendamentos.DTOs;
using Application.Operacional.Agendamentos.Queries;
using System.Globalization;

namespace Application.Operacional.Agendamentos.Queries.Handlers;

public sealed class ListarHorariosFuncionamentoWhatsAppHandler
    : IQueryHandler<
        ListarHorariosFuncionamentoWhatsAppQuery,
        HorarioFuncionamentoDto>
{
    private readonly IRepositorioConfiguracaoWhatsApp
        _repositorioConfiguracao;

    private readonly IRepositorioDisponibilidadeAgenda
        _repositorioDisponibilidade;

    public ListarHorariosFuncionamentoWhatsAppHandler(
        IRepositorioConfiguracaoWhatsApp repositorioConfiguracao,
        IRepositorioDisponibilidadeAgenda repositorioDisponibilidade)
    {
        _repositorioConfiguracao = repositorioConfiguracao;
        _repositorioDisponibilidade = repositorioDisponibilidade;
    }

    public async Task<HorarioFuncionamentoDto> Handle(
        ListarHorariosFuncionamentoWhatsAppQuery query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.Instance))
        {
            throw new ArgumentException(
                "A instância WhatsApp é obrigatória.");
        }

        var configuracao =
            await _repositorioConfiguracao.ObterPorInstanceNameAsync(
                query.Instance.Trim(),
                cancellationToken);

        if (configuracao is null || !configuracao.Ativo)
        {
            throw new UnauthorizedAccessException(
                "Instância WhatsApp não encontrada ou inativa.");
        }

        var funcionamento =
            await _repositorioDisponibilidade.ObterTodosFuncionamentosAsync(
                configuracao.EmpresaId,
                cancellationToken);

        var funcionamentoPorDia = funcionamento
            .GroupBy(x => x.DiaSemana)
            .ToDictionary(
                grupo => grupo.Key,
                grupo => grupo.OrderBy(x => x.HoraInicio).ToList());

        var cultura = CultureInfo.GetCultureInfo("pt-BR");

        var diasSemana = new[]
        {
            DayOfWeek.Monday,
            DayOfWeek.Tuesday,
            DayOfWeek.Wednesday,
            DayOfWeek.Thursday,
            DayOfWeek.Friday,
            DayOfWeek.Saturday,
            DayOfWeek.Sunday
        };

        var horarios = diasSemana.Select(dia =>
        {
            var intervalos = funcionamentoPorDia.TryGetValue(
                dia,
                out var registros)
                ? registros.Select(x =>
                    new IntervaloFuncionamentoDto(
                        x.HoraInicio.ToString("HH:mm"),
                        x.HoraFim.ToString("HH:mm")))
                    .ToArray()
                : Array.Empty<IntervaloFuncionamentoDto>();

            var dataReferencia = new DateTime(2024, 1, 7)
                .AddDays((int)dia);

            var nomeDia = cultura.DateTimeFormat.GetDayName(
                dataReferencia.DayOfWeek);

            return new DiaFuncionamentoDto(
                nomeDia,
                intervalos.Length > 0,
                intervalos);
        }).ToArray();

        return new HorarioFuncionamentoDto(horarios);
    }
}