import { apiRequest } from "./ApiClient";
import { API_CONFIG } from "./apiConfig";

const ENDPOINT = `${API_CONFIG.SAAS_URL}/api/Empressa`;

export const EmpresaService = {
    async listar({
        pageNumber = 1,
        pageSize = 10,
        searchTerm = "",
        status = ""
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

        return apiRequest(`${ENDPOINT}?${params.toString()}`);
    },

    async obterDetalhes(empresaId) {
    if (!empresaId) {
        throw new Error(
            "Identificador da barbearia não informado."
        );
    }

    return apiRequest(
        `${ENDPOINT}/${empresaId}/detalhes`,
        {
            method: "GET"
        }
    );
    },
    async alterarAcesso(empresaId, dados) {
        if (!empresaId) {
            throw new Error("Identificador da barbearia não informado.");
        }

        return apiRequest(
            `${ENDPOINT}/${empresaId}/acesso`,
            {
                method: "PATCH",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    habilitarAcesso: dados.habilitarAcesso,
                    motivo: dados.motivo || null
                })
            }
        );

        
    }

    
};