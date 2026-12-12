
import { apiRequest } from "./ApiClient";
import { API_CONFIG } from "./apiConfig";

const ENDPOINT = `${API_CONFIG.SAAS_URL}/api/Plano`;

async function enviarJson(url, method, dados) {
    return apiRequest(url, {
        method,
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(dados)
    });
}

export const PlanoService = {
    async listar({
        pageNumber = 1,
        pageSize = 10,
        searchTerm = "",
        status = "",
        sortBy = ""
    } = {}) {
        const params = new URLSearchParams({
            PageNumber: String(pageNumber),
            PageSize: String(pageSize)
        });

        if (searchTerm.trim()) {
            params.set("SearchTerm", searchTerm.trim());
        }

        if (status) {
            params.set("Status", status);
        }

        if (sortBy) {
            params.set("SortBy", sortBy);
        }

        return apiRequest(
            `${ENDPOINT}?${params.toString()}`,
            { method: "GET" }
        );
    },

    async criar(dados) {
        return enviarJson(ENDPOINT, "POST", {
            nome: dados.nome,
            valorMensal: dados.valorMensal,
            valorAnual: dados.valorAnual,
            limiteProfissionais: dados.limiteProfissionais,
            limiteEmpresas: dados.limiteEmpresas,
            ehTrial: dados.ehTrial,
            duracaoTrialDias: dados.duracaoTrialDias,
            modulosIds: dados.modulosIds
        });
    },

    async obterDetalhes(planoId) {
        if (!planoId) {
            throw new Error("Identificador do plano não informado.");
        }

        return apiRequest(`${ENDPOINT}/${planoId}`, {
            method: "GET"
        });
    },

    async atualizar(planoId, dados) {
        if (!planoId) {
            throw new Error("Identificador do plano não informado.");
        }

        return enviarJson(`${ENDPOINT}/${planoId}`, "PUT", {
            nome: dados.nome,
            valorMensal: dados.valorMensal,
            valorAnual: dados.valorAnual,
            limiteProfissionais: dados.limiteProfissionais,
            limiteEmpresas: dados.limiteEmpresas,
            ehTrial: dados.ehTrial,
            duracaoTrialDias: dados.duracaoTrialDias,
            moduloIds: dados.moduloIds
        });
    },

    async desativar(planoId) {
        if (!planoId) {
            throw new Error("Identificador do plano não informado.");
        }

        return apiRequest(
            `${ENDPOINT}/${planoId}/desativar`,
            { method: "PATCH" }
        );
    },

    async reativar(planoId) {
        if (!planoId) {
            throw new Error("Identificador do plano não informado.");
        }

        return apiRequest(
            `${ENDPOINT}/${planoId}/reativar`,
            { method: "PATCH" }
        );
    }
};
