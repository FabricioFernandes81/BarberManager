
using Application.Common.Exceptions;
using Application.Interfaces.Agendamentos;
using Application.Interfaces.Clientes;
using Application.Interfaces.Financeiro;
using Application.Operacional.Agendamentos.Commands;
using Application.Operacional.Agendamentos.Events;
using Application.Operacional.Agendamentos.Queries;
using Domain.Entities.Agendamentos;
using Domain.Entities.Common.Enuns;

namespace Application.Operacional.Agendamentos.Services;

public sealed class CriarAgendamentoService : ICriarAgendamentoService
{
    private readonly IRepositorioCriarAgendamento _repositorio;
    private readonly IOutboxOperacionalWriter _outboxWriter;
    private readonly IConsultaUsuarioIdentity _consultaUsuarioIdentity;

    public CriarAgendamentoService(
        IRepositorioCriarAgendamento repositorio,
        IOutboxOperacionalWriter outboxWriter,
        IConsultaUsuarioIdentity consultaUsuarioIdentity)
    {
        _repositorio = repositorio;
        _outboxWriter = outboxWriter;
        _consultaUsuarioIdentity = consultaUsuarioIdentity;
    }

    public async Task<CriarAgendamentoDto> CriarAsync(
        Guid empresaId,
        CriarAgendamentoCommand command,
        CancellationToken cancellationToken)
    {
        // 1. Validar a empresa.

        if (empresaId == Guid.Empty)
            throw Erro("Empresa não identificada.");

        // 2. Validar os identificadores obrigatórios.

        if (command.ClienteId == Guid.Empty ||
            command.ProfissionalId == Guid.Empty)
        {
            throw Erro("Cliente e profissional são obrigatórios.");
        }

        if (command.ServicoIds is null ||
            command.ServicoIds.Count == 0 ||
            command.ServicoIds.Any(id => id == Guid.Empty))
        {
            throw Erro("Informe ao menos um serviço válido.");
        }

        if (command.ServicoIds.Distinct().Count() != command.ServicoIds.Count)
        {
            throw Erro("Não é permitido informar serviços duplicados.");
        }

        // 3. Validar a data e o horário.

        var inicio = command.DataHoraInicio;

        if (inicio <= DateTimeOffset.Now)
        {
            throw Erro("O horário do agendamento deve ser futuro.");
        }

        var data = DateOnly.FromDateTime(inicio.DateTime);
        var diaSemana = data.DayOfWeek;
        var horaInicio = TimeOnly.FromDateTime(inicio.DateTime);

        // 4. Validar o cliente.

        var cliente = await _repositorio.ObterClienteAsync(
            command.ClienteId,
            cancellationToken);

        if (cliente is null || !cliente.Ativo)
        {
            throw Erro("Cliente não encontrado ou inativo.");
        }

        var clienteVinculado =
            await _repositorio.ClienteVinculadoEmpresaAsync(
                empresaId,
                command.ClienteId,
                cancellationToken);

        if (!clienteVinculado)
        {
            throw Erro(
                "Cliente não encontrado ou não vinculado à empresa.");
        }

        // 5. Validar o profissional.

        var profissional = await _repositorio.ObterProfissionalAsync(
            empresaId,
            command.ProfissionalId,
            cancellationToken);

        if (profissional is null ||
            profissional.Status != StatusProfissional.Ativo)
        {
            throw Erro("Profissional não encontrado ou inativo.");
        }

        // 6. Consultar e validar todos os serviços.

        var servicos = await _repositorio.ObterServicosAsync(
            empresaId,
            command.ServicoIds,
            cancellationToken);

        if (servicos.Count != command.ServicoIds.Count ||
            servicos.Any(s => s.Ativo != StatusGeral.Ativo))
        {
            throw Erro(
                "Um ou mais serviços não foram encontrados ou estão inativos.");
        }

        // 7. Validar os vínculos do profissional com todos os serviços.

        var vinculos =
            await _repositorio.ObterVinculosProfissionalServicosAsync(
                empresaId,
                command.ProfissionalId,
                command.ServicoIds,
                cancellationToken);

        if (vinculos.Count != command.ServicoIds.Count)
        {
            throw Erro(
                "O profissional não está habilitado para um ou mais serviços.");
        }

        // 8. Montar a sequência de serviços e calcular seus valores.

        var servicosSelecionados = command.ServicoIds
            .Select(id =>
            {
                var servico = servicos.Single(s => s.Id == id);

                var vinculo = vinculos.Single(v => v.ServicoId == id);

                var duracao = vinculo.DuracaoPersonalizada
                    ?? servico.DuracaoMinutos;

                var valor = vinculo.ValorPersonalizado
                    ?? servico.Valor;

                var intervalo = servico.IntervaloMinutos;

                if (duracao <= 0 || intervalo < 0 || valor < 0)
                {
                    throw Erro(
                        $"O serviço '{servico.Nome}' possui duração, intervalo ou valor inválido.");
                }

                return (
                    Servico: servico,
                    Duracao: duracao,
                    Valor: valor,
                    Intervalo: intervalo
                );
            })
            .ToList();

        // 9. Calcular duração, valor e ocupação total.

        var duracao = servicosSelecionados.Sum(x => x.Duracao);
        var valor = servicosSelecionados.Sum(x => x.Valor);
        var intervalo = servicosSelecionados.Sum(x => x.Intervalo);

        var fim = inicio.AddMinutes(duracao);
        var fimOcupacao = fim.AddMinutes(intervalo);

        var servicoNomes = string.Join(
            ", ",
            servicosSelecionados.Select(x => x.Servico.Nome));

        // 10. Impedir que o agendamento ultrapasse a meia-noite.

        if (DateOnly.FromDateTime(fimOcupacao.DateTime) != data)
        {
            throw Erro(
                "O agendamento não pode ultrapassar o dia de atendimento.");
        }

        var horaFimOcupacao =
            TimeOnly.FromDateTime(fimOcupacao.DateTime);

        // 11. Obter os horários de funcionamento e a jornada.

        var funcionamento = await _repositorio.ObterFuncionamentoAsync(
            empresaId,
            diaSemana,
            cancellationToken);

        var jornada = await _repositorio.ObterJornadaAsync(
            empresaId,
            command.ProfissionalId,
            diaSemana,
            cancellationToken);

        if (funcionamento.Count == 0 || jornada.Count == 0)
        {
            throw Erro(
                "Não há horário de funcionamento ou jornada nesse dia.");
        }

        // 12. Validar feriados.

        if (await _repositorio.ExisteFeriadoAsync(
            empresaId,
            data,
            cancellationToken))
        {
            throw Erro(
                "Não é possível agendar em um feriado cadastrado.");
        }

        // 13. Obter a tolerância de encerramento.

        var configuracaoEmpresa =
            await _repositorio.ObterConfiguracaoAgendaEmpresaAsync(
                empresaId,
                cancellationToken);

        var toleranciaEmpresa =
            configuracaoEmpresa?.ToleranciaEncerramentoMinutos ?? 0;

        var toleranciaProfissional =
            profissional.ToleranciaEncerramentoMinutos;

        var toleranciaMinutos =
            toleranciaProfissional ?? toleranciaEmpresa;

        if (toleranciaEmpresa < 0 ||
            toleranciaProfissional < 0 ||
            toleranciaMinutos < 0)
        {
            throw Erro(
                "A tolerância de encerramento não pode ser negativa.");
        }

        // 14. Validar expediente da empresa e jornada profissional.

        var dentroFuncionamento = funcionamento.Any(h =>
            h.Ativo &&
            EstaDentroDoHorarioComTolerancia(
                horaInicio,
                horaFimOcupacao,
                h.HoraInicio,
                h.HoraFim,
                toleranciaMinutos));

        var dentroJornada = jornada.Any(h =>
            h.Ativo &&
            EstaDentroDoHorarioComTolerancia(
                horaInicio,
                horaFimOcupacao,
                h.HoraInicio,
                h.HoraFim,
                toleranciaMinutos));

        if (!dentroFuncionamento || !dentroJornada)
        {
            throw Erro(
                "O horário solicitado está fora do expediente ou da jornada, " +
                "considerando a tolerância de encerramento configurada.");
        }

        // 15. Validar bloqueios de agenda.

        var bloqueios = await _repositorio.ObterBloqueiosAsync(
            empresaId,
            command.ProfissionalId,
            inicio,
            fimOcupacao,
            cancellationToken);

        var bloqueado = bloqueios.Any(b =>
            b.Ativo &&
            (b.ProfissionalId is null ||
             b.ProfissionalId == command.ProfissionalId) &&
            inicio < b.DataHoraFim &&
            fimOcupacao > b.DataHoraInicio);

        if (bloqueado)
        {
            throw Erro("O horário solicitado está bloqueado.");
        }

        // 16. Validar conflitos com outros agendamentos.

        var agendamentos = await _repositorio.ObterAgendamentosAsync(
            empresaId,
            command.ProfissionalId,
            inicio,
            fimOcupacao,
            cancellationToken);

        var conflito = agendamentos.Any(a =>
            a.Status != StatusAgendamento.Cancelado &&
            a.Status != StatusAgendamento.NaoCompareceu &&
            inicio < a.DataHoraFim &&
            fimOcupacao > a.DataHoraInicio);

        if (conflito)
        {
            throw Erro(
                "O profissional já possui um agendamento nesse intervalo.");
        }

        // 17. Criar o agendamento com todos os serviços.

        var agendamento = new Agendamento
        {
            Id = Guid.NewGuid(),
            EmpresaId = empresaId,
            ClienteId = command.ClienteId,
            ProfissionalId = command.ProfissionalId,
            DataHoraInicio = inicio,
            DataHoraFim = fim,
            Status = StatusAgendamento.Pendente,
            ValorTotal = valor,
            Observacoes = command.Observacoes?.Trim(),

            Servicos = servicosSelecionados
                .Select((item, index) => new AgendamentoServico
                {
                    Id = Guid.NewGuid(),
                    EmpresaId = empresaId,
                    ServicoId = item.Servico.Id,
                    NomeServico = item.Servico.Nome,
                    Valor = item.Valor,
                    DuracaoMinutos = item.Duracao,
                    Ordem = index + 1
                })
                .ToList()
        };

        // 18. Programar lembrete de confirmação no WhatsApp.

        const int antecedenciaMinutos = 12 * 60;

        var agoraUtc = DateTimeOffset.UtcNow;

        var dataProgramadaUtc = inicio
            .AddMinutes(-antecedenciaMinutos)
            .ToUniversalTime();

        if (inicio.ToUniversalTime() > agoraUtc)
        {
            if (dataProgramadaUtc <= agoraUtc)
                dataProgramadaUtc = agoraUtc;

            var contato = await _consultaUsuarioIdentity.ObterContatoAsync(
                cliente.UsuarioId,
                cancellationToken);

            var telefone = string.IsNullOrWhiteSpace(contato?.Telefone)
                ? null
                : contato.Telefone.Trim();

            var clienteNome = string.Join(
                " ",
                new[] { cliente.Nome, cliente.Sobrenome }
                    .Where(x => !string.IsNullOrWhiteSpace(x)));

            var profissionalNome = string.Join(
                " ",
                new[] { profissional.Nome, profissional.Sobrenome }
                    .Where(x => !string.IsNullOrWhiteSpace(x)));

            var motivoNaoEnvio = telefone is null
                ? "Telefone não cadastrado no Identity"
                : null;

            var evento = new LembreteAgendamentoEvent(
                EventId: Guid.NewGuid(),
                EmpresaId: empresaId,
                AgendamentoId: agendamento.Id,
                ClienteId: cliente.Id,
                ClienteNome: clienteNome,
                TelefoneCliente: telefone,
                ProfissionalNome: profissionalNome,
                ServicoNome: servicoNomes,
                DataHoraInicio: agendamento.DataHoraInicio,
                DataHoraFim: agendamento.DataHoraFim,
                AntecedenciaMinutos: antecedenciaMinutos,
                Notificavel: telefone is not null,
                MotivoNaoEnvio: motivoNaoEnvio
            );

            await _outboxWriter.AdicionarAsync(
                empresaId,
                agendamento.Id,
                "LembreteAgendamento",
                "NotificacaoWhatsApp",
                evento,
                cancellationToken,
                scheduledAtUtc: dataProgramadaUtc > agoraUtc
                    ? dataProgramadaUtc
                    : null);
        }

        // 19. Persistir o agendamento.
        // O TransactionMiddleware fará o commit,
        // incluindo a mensagem da Outbox.

        await _repositorio.CriarAsync(
            agendamento,
            cancellationToken);

        // 20. Retornar o resultado.

        return new CriarAgendamentoDto(
            agendamento.Id,
            agendamento.ClienteId,
            agendamento.ProfissionalId,
            agendamento.Servicos
                .OrderBy(s => s.Ordem)
                .Select(s => s.ServicoId)
                .ToList(),
            agendamento.DataHoraInicio,
            agendamento.DataHoraFim,
            agendamento.Observacoes,
            agendamento.ValorTotal,
            agendamento.Status.ToString());
    }

    private static bool EstaDentroDoHorarioComTolerancia(
        TimeOnly horaInicio,
        TimeOnly horaFimOcupacao,
        TimeOnly inicioExpediente,
        TimeOnly fimExpediente,
        int toleranciaMinutos)
    {
        var inicioMinutos =
            horaInicio.Hour * 60 + horaInicio.Minute;

        var fimOcupacaoMinutos =
            horaFimOcupacao.Hour * 60 + horaFimOcupacao.Minute;

        var inicioExpedienteMinutos =
            inicioExpediente.Hour * 60 + inicioExpediente.Minute;

        var fimExpedienteMinutos =
            fimExpediente.Hour * 60 + fimExpediente.Minute;

        var limiteEncerramentoMinutos = Math.Min(
            fimExpedienteMinutos + toleranciaMinutos,
            24 * 60);

        return inicioMinutos >= inicioExpedienteMinutos &&
               fimOcupacaoMinutos <= limiteEncerramentoMinutos;
    }

    private static CustomValidationException Erro(string mensagem)
        => new(new[] { mensagem });
}
