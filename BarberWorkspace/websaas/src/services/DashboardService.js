
import { apiRequest } from "./ApiClient";
import { API_CONFIG } from "./apiConfig";

const ENDPOINT = `${API_CONFIG.SAAS_URL}/api/Dashboard`;

export const DashboardService = {
    async obterResumo() {
        return apiRequest(
            `${ENDPOINT}/resumo`,
            { method: "GET" }
        );
    },

    async obterHistorico(meses = 12) {
        const params = new URLSearchParams({
            meses: String(meses)
        });

        return apiRequest(
            `${ENDPOINT}/historico?${params.toString()}`,
            { method: "GET" }
        );
    }
};
