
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

const AgendaService = {
    obterAgendaPeriodo,
    obterDetalhesAgendamento
};
export default AgendaService;
