
import { apiRequest } from "./ApiClient";
import { API_CONFIG } from "./apiConfig";

const ENDPOINT = `${API_CONFIG.SAAS_URL}/api/Modulo`;

export const ModuloService = {
    async listarAtivos() {
        return apiRequest(`${ENDPOINT}/ativos`, {
            method: "GET"
        });
    }
};