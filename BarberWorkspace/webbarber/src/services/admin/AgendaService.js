
import { apiAdminRequest } from "../api/ApiAdmin";

export async function obterAgendaPeriodo({
    inicio,
    fim,
    profissionalId = null,
    pageNumber = 1,
    pageSize = 100,
    status = null,
    sortBy = "DataHoraInicio"
}) {
    if (!inicio || !fim) {
        throw new Error("Informe o período da agenda.");
    }

    const params = new URLSearchParams({
        inicio: `${inicio}T00:00:00`,
        fim: `${fim}T23:59:59.999`,
        pageNumber: String(pageNumber),
        pageSize: String(pageSize),
        sortBy
    });

    if (profissionalId) {
        params.set("profissionalId", profissionalId);
    }

    if (status !== null && status !== "") {
        params.set("status", String(status));
    }

    return apiAdminRequest(
        `/api/Agenda?${params.toString()}`,
        { method: "GET" }
    );
}

export async function obterDetalhesAgendamento(agendamentoId) {
    if (!agendamentoId) {
        throw new Error("Informe o identificador do agendamento.");
    }

    return apiAdminRequest(
        `/api/Agenda/${encodeURIComponent(agendamentoId)}`,
        { method: "GET" }
    );
}

export async function confirmarAgendamento(agendamentoId) {
    if (!agendamentoId) {
        throw new Error("Informe o identificador do agendamento.");
    }

    return apiAdminRequest("/api/Agenda/confirmar", {
        method: "POST",
        body: JSON.stringify({
            agendamentoId
        })
    });
}

export async function iniciarAtendimento(agendamentoId) {
    if (!agendamentoId) {
        throw new Error("Informe o identificador do agendamento.");
    }

    return apiAdminRequest("/api/Agenda/iniciar-atendimento", {
        method: "POST",
        body: JSON.stringify({
            agendamentoId
        })
    });
}

export async function concluirAtendimento(agendamentoId) {
    if (!agendamentoId) {
        throw new Error("Informe o identificador do agendamento.");
    }

    return apiAdminRequest("/api/Agenda/concluir-atendimento", {
        method: "POST",
        body: JSON.stringify({
            agendamentoId
        })
    });
}

export async function cancelarAgendamento(agendamentoId, motivo = null) {
    if (!agendamentoId) {
        throw new Error("Informe o identificador do agendamento.");
    }

    return apiAdminRequest("/api/Agenda/cancelar", {
        method: "POST",
        body: JSON.stringify({
            agendamentoId,
            motivo
        })
    });
}

export async function obterDisponibilidade({
    profissionalId,
    servicoIds,
    data,
    signal
}) {
    if (!profissionalId) {
        throw new Error("Informe o profissional.");
    }

    if (!Array.isArray(servicoIds) || servicoIds.length === 0) {
        throw new Error("Selecione ao menos um serviço.");
    }

    if (!data) {
        throw new Error("Informe a data do agendamento.");
    }

    const params = new URLSearchParams();

    params.set("profissionalId", profissionalId);

    servicoIds.forEach(id => {
        params.append("servicoIds", id);
    });

    params.set("data", data);

    return apiAdminRequest(
        `/api/Agenda/disponibilidade?${params.toString()}`,
        {
            method: "GET",
            signal
        }
    );
}

export async function criarAgendamento({
    clienteId,
    profissionalId,
    servicoIds,
    dataHoraInicio,
    observacoes = null
}) {
    if (!clienteId || !profissionalId) {
        throw new Error("Cliente e profissional são obrigatórios.");
    }

    if (!Array.isArray(servicoIds) || servicoIds.length === 0) {
        throw new Error("Selecione ao menos um serviço.");
    }

    if (!dataHoraInicio) {
        throw new Error("Informe o horário do agendamento.");
    }

    return apiAdminRequest("/api/Agenda", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            clienteId,
            profissionalId,
            servicoIds,
            dataHoraInicio,
            observacoes
        })
    });
}


const AgendaService = {
    obterAgendaPeriodo,
    obterDetalhesAgendamento,
    confirmarAgendamento,
    iniciarAtendimento,
    concluirAtendimento,
    cancelarAgendamento,
    obterDisponibilidade,
    criarAgendamento
};

export default AgendaService;
