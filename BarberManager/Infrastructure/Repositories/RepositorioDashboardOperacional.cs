using Application.Interfaces.Dashboard;
using Application.Operacional.Agendamentos.DTOs;
using Application.Operacional.Dashboard.DTOs;
using Domain.Entities.Common.Enuns;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class RepositorioDashboardOperacional
    : IRepositorioDashboardOperacional
{
    private readonly BarbeariaOperacionalDbContext _dbContext;

    public RepositorioDashboardOperacional(
        BarbeariaOperacionalDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<DashboardOperacionalDto> ObterResumoAsync(
        Guid empresaId,
        Guid? profissionalId,
        DateTimeOffset inicioDia,
        DateTimeOffset fimDia,
        DateTimeOffset agora,
        CancellationToken cancellationToken)
    {
        var consulta = _dbContext.Agendamentos
            .AsNoTracking()
            .Where(a =>
                a.EmpresaId == empresaId &&
                a.DataHoraInicio >= inicioDia &&
                a.DataHoraInicio < fimDia);

        if (profissionalId.HasValue)
        {
            consulta = consulta.Where(a =>
                a.ProfissionalId == profissionalId.Value);
        }

        var total = await consulta.CountAsync(cancellationToken);

        var pendentes = await consulta
            .CountAsync(
                a => a.Status == StatusAgendamento.Pendente,
                cancellationToken);

        var confirmados = await consulta
            .CountAsync(
                a => a.Status == StatusAgendamento.Confirmado,
                cancellationToken);

        var emAtendimento = await consulta
            .CountAsync(
                a => a.Status == StatusAgendamento.EmAtendimento,
                cancellationToken);

        var concluidos = await consulta
            .CountAsync(
                a => a.Status == StatusAgendamento.Concluido,
                cancellationToken);

        var cancelados = await consulta
            .CountAsync(
                a => a.Status == StatusAgendamento.Cancelado,
                cancellationToken);

        var naoCompareceu = await consulta
            .CountAsync(
                a => a.Status == StatusAgendamento.NaoCompareceu,
                cancellationToken);

        var proximosAtendimentos = await consulta
            .Where(a =>
                a.DataHoraInicio > agora &&
                (a.Status == StatusAgendamento.Pendente ||
                 a.Status == StatusAgendamento.Confirmado))
            .OrderBy(a => a.DataHoraInicio)
            .Take(10)
            .Select(a => new AgendamentoListaDto(
                a.Id,
                a.ClienteId,
                a.Cliente.Nome,
                a.ProfissionalId,
                a.Profissional.Nome,
                a.DataHoraInicio,
                a.DataHoraFim,
                a.Status,
                a.ValorTotal,
                a.Observacoes))
            .ToListAsync(cancellationToken);

        var resumo = new ResumoAgendamentosDto(
            total,
            pendentes,
            confirmados,
            emAtendimento,
            concluidos,
            cancelados,
            naoCompareceu);

        return new DashboardOperacionalDto(
            DateOnly.FromDateTime(
                TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
                    agora,
                    "America/Sao_Paulo").DateTime),
            resumo,
            proximosAtendimentos);
    }
}