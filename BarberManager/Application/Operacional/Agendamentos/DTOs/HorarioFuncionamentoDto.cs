namespace Application.Operacional.Agendamentos.DTOs;

public sealed record HorarioFuncionamentoDto(
    IReadOnlyCollection<DiaFuncionamentoDto> Horarios);

public sealed record DiaFuncionamentoDto(
    string DiaSemana,
    bool Aberto,
    IReadOnlyCollection<IntervaloFuncionamentoDto> Intervalos);

public sealed record IntervaloFuncionamentoDto(
    string HoraInicio,
    string HoraFim);