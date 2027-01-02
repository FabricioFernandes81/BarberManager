
using Application.Interfaces.Agendamentos;
using Application.Operacional.Agendamentos.DTOs;
using Domain.Entities.Common.Enuns;

namespace Application.Operacional.Agendamentos.Services;

public sealed class DisponibilidadeAgendaService
    : IDisponibilidadeAgendaService
{
    private readonly IRepositorioDisponibilidadeAgenda _repositorio;

    public DisponibilidadeAgendaService(
        IRepositorioDisponibilidadeAgenda repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<DisponibilidadeAgendaDto> ObterAsync(
        Guid empresaId,
        Guid profissionalId,
        IReadOnlyCollection<Guid> servicoIds,
        DateOnly data,
        CancellationToken cancellationToken)
    {
        // 1. Validar os identificadores.

        if (empresaId == Guid.Empty ||
            profissionalId == Guid.Empty)
        {
            throw new ArgumentException(
                "Empresa e profissional devem ser informados.");
        }

        if (servicoIds is null ||
            servicoIds.Count == 0 ||
            servicoIds.Any(id => id == Guid.Empty))
        {
            throw new ArgumentException(
                "Informe ao menos um serviço válido.");
        }

        if (servicoIds.Distinct().Count() != servicoIds.Count)
        {
            throw new ArgumentException(
                "Não é permitido informar serviços duplicados.");
        }

        // 2. Validar a data.

        if (data < DateOnly.FromDateTime(DateTime.Today))
        {
            throw new ArgumentException(
                "Não é possível consultar disponibilidade em uma data passada.");
        }

        // 3. Validar o profissional.

        var profissional = await _repositorio.ObterProfissionalAsync(
            empresaId,
            profissionalId,
            cancellationToken);

        if (profissional is null ||
            profissional.Status != StatusProfissional.Ativo ||
            !profissional.AgendaOnline ||
            !profissional.ExibirAgendamentoOnline)
        {
            throw new InvalidOperationException(
                "Profissional inexistente ou indisponível para agendamento online.");
        }

        // 4. Consultar e validar todos os serviços.

        var servicos = await _repositorio.ObterServicosAsync(
            empresaId,
            servicoIds,
            cancellationToken);

        if (servicos.Count != servicoIds.Count ||
            servicos.Any(s =>
                s.Ativo != StatusGeral.Ativo ||
                !s.PermiteAgendamentoOnline))
        {
            throw new InvalidOperationException(
                "Um ou mais serviços são inexistentes, inativos ou indisponíveis para agendamento online.");
        }

        // 5. Validar os vínculos do profissional.

        var vinculos =
            await _repositorio.ObterVinculosProfissionalServicosAsync(
                empresaId,
                profissionalId,
                servicoIds,
                cancellationToken);

        if (vinculos.Count != servicoIds.Count)
        {
            throw new InvalidOperationException(
                "O profissional não está habilitado para executar um ou mais serviços.");
        }

        // 6. Montar a sequência dos serviços.

        var servicosSelecionados = servicoIds
            .Select(id =>
            {
                var servico = servicos.Single(s => s.Id == id);

                var vinculo = vinculos.Single(v => v.ServicoId == id);

                var duracao = vinculo.DuracaoPersonalizada
                    ?? servico.DuracaoMinutos;

                var intervalo = servico.IntervaloMinutos;

                if (duracao <= 0 || intervalo < 0)
                {
                    throw new InvalidOperationException(
                        $"O serviço '{servico.Nome}' possui duração ou intervalo inválido.");
                }

                return (
                    Servico: servico,
                    Duracao: duracao,
                    Intervalo: intervalo
                );
            })
            .ToList();

        // 7. Calcular a duração e ocupação total.

        var duracaoTotal =
            servicosSelecionados.Sum(x => x.Duracao);

        var intervaloTotal =
            servicosSelecionados.Sum(x => x.Intervalo);

        var ocupacaoTotal =
            duracaoTotal + intervaloTotal;

        // 8. Montar os limites do dia.

        var inicioDiaLocal = data.ToDateTime(TimeOnly.MinValue);
        var fimDiaLocal = data.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var inicioDia = CriarDataHoraLocal(inicioDiaLocal);
        var fimDia = CriarDataHoraLocal(fimDiaLocal);

        var diaSemana = data.DayOfWeek;

        // 9. Consultar funcionamento e jornada.

        var funcionamento = await _repositorio.ObterFuncionamentoAsync(
            empresaId,
            diaSemana,
            cancellationToken);

        var jornada = await _repositorio.ObterJornadaAsync(
            empresaId,
            profissionalId,
            diaSemana,
            cancellationToken);

        if (funcionamento.Count == 0 ||
            jornada.Count == 0 ||
            await _repositorio.ExisteFeriadoAsync(
                empresaId,
                data,
                cancellationToken))
        {
            return ResultadoVazio(
                profissionalId,
                servicoIds,
                data);
        }

        // 10. Consultar bloqueios e agendamentos existentes.

        var bloqueios = await _repositorio.ObterBloqueiosAsync(
            empresaId,
            profissionalId,
            inicioDia,
            fimDia,
            cancellationToken);

        var agendamentos = await _repositorio.ObterAgendamentosAsync(
            empresaId,
            profissionalId,
            inicioDia,
            fimDia,
            cancellationToken);

        // 11. Obter tolerância de encerramento.

        var configuracaoEmpresa =
            await _repositorio.ObterConfiguracaoAgendaEmpresaAsync(
                empresaId,
                cancellationToken);

        var toleranciaEmpresa =
            configuracaoEmpresa?.ToleranciaEncerramentoMinutos ?? 0;

        var toleranciaMinutos =
            profissional.ToleranciaEncerramentoMinutos
            ?? toleranciaEmpresa;

        if (toleranciaEmpresa < 0 || toleranciaMinutos < 0)
        {
            throw new InvalidOperationException(
                "A tolerância de encerramento não pode ser negativa.");
        }

        // 12. Gerar horários possíveis.

        const int passoMinutos = 30;

        var horarios = new List<HorarioDisponivelDto>();

        foreach (var horarioEmpresa in funcionamento.Where(x => x.Ativo))
        {
            foreach (var horarioProfissional in jornada.Where(x => x.Ativo))
            {
                var inicio = horarioEmpresa.HoraInicio >
                             horarioProfissional.HoraInicio
                    ? horarioEmpresa.HoraInicio
                    : horarioProfissional.HoraInicio;

                var fim = horarioEmpresa.HoraFim <
                          horarioProfissional.HoraFim
                    ? horarioEmpresa.HoraFim
                    : horarioProfissional.HoraFim;

                if (fim <= inicio)
                    continue;

                var inicioMinutos =
                    inicio.Hour * 60 + inicio.Minute;

                var fimMinutos =
                    fim.Hour * 60 + fim.Minute;

                var limiteEncerramentoMinutos = Math.Min(
                    fimMinutos + toleranciaMinutos,
                    24 * 60);

                for (var minuto = inicioMinutos;
                     minuto + ocupacaoTotal <= limiteEncerramentoMinutos;
                     minuto += passoMinutos)
                {
                    var hora = TimeOnly.MinValue.AddMinutes(minuto);

                    var inicioSlotLocal = data.ToDateTime(hora);

                    var fimSlotLocal =
                        inicioSlotLocal.AddMinutes(duracaoTotal);

                    var fimOcupacaoLocal =
                        inicioSlotLocal.AddMinutes(ocupacaoTotal);

                    if (DateOnly.FromDateTime(fimOcupacaoLocal) != data)
                        continue;

                    var inicioSlot =
                        CriarDataHoraLocal(inicioSlotLocal);

                    var fimSlot =
                        CriarDataHoraLocal(fimSlotLocal);

                    var fimOcupacao =
                        CriarDataHoraLocal(fimOcupacaoLocal);

                    // 13. Impedir horários no passado.

                    if (inicioSlot <= DateTimeOffset.Now)
                        continue;

                    // 14. Validar bloqueios.

                    var bloqueado = bloqueios.Any(b =>
                        b.Ativo &&
                        (b.ProfissionalId is null ||
                         b.ProfissionalId == profissionalId) &&
                        inicioSlot < b.DataHoraFim &&
                        fimOcupacao > b.DataHoraInicio);

                    // 15. Validar conflitos com agendamentos.

                    var ocupado = agendamentos.Any(a =>
                    {
                        if (a.Status == StatusAgendamento.Cancelado ||
                            a.Status == StatusAgendamento.NaoCompareceu)
                        {
                            return false;
                        }

                        var intervaloExistente =
                            a.Servicos?.Sum(s =>
                                s.Servico?.IntervaloMinutos ?? 0) ?? 0;

                        var fimOcupacaoExistente =
                            a.DataHoraFim.AddMinutes(intervaloExistente);

                        return inicioSlot < fimOcupacaoExistente &&
                               fimOcupacao > a.DataHoraInicio;
                    });

                    if (!bloqueado && !ocupado)
                    {
                        horarios.Add(new HorarioDisponivelDto
                        {
                            DataHoraInicio = inicioSlot,
                            DataHoraFim = fimSlot
                        });
                    }
                }
            }
        }

        // 16. Retornar disponibilidade.

        return new DisponibilidadeAgendaDto(
            profissionalId,
            servicoIds.ToArray(),
            data,
            horarios
                .DistinctBy(x => x.DataHoraInicio)
                .OrderBy(x => x.DataHoraInicio)
                .ToArray());
    }

    private static DateTimeOffset CriarDataHoraLocal(
        DateTime dataHora)
    {
        var local = DateTime.SpecifyKind(
            dataHora,
            DateTimeKind.Unspecified);

        var fuso = TimeZoneInfo.Local;

        return new DateTimeOffset(
            local,
            fuso.GetUtcOffset(local));
    }

    private static DisponibilidadeAgendaDto ResultadoVazio(
        Guid profissionalId,
        IReadOnlyCollection<Guid> servicoIds,
        DateOnly data)
    {
        return new DisponibilidadeAgendaDto(
            profissionalId,
            servicoIds.ToArray(),
            data,
            Array.Empty<HorarioDisponivelDto>());
    }
}
