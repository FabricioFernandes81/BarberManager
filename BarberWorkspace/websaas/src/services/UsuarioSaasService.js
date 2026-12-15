import { apiRequest } from "./ApiClient";
import { API_CONFIG } from "./apiConfig";

const BASE_URL = `${API_CONFIG.SAAS_URL}/api/Usuarios`;

export const UsuarioSaasService = {
    async listar({
        pageNumber = 1,
        pageSize = 10,
        searchTerm = ""
    } = {}) {
        const params = new URLSearchParams({
            pageNumber: String(pageNumber),
            pageSize: String(pageSize)
        });

        if (searchTerm.trim()) {
            params.set("searchTerm", searchTerm.trim());
        }

        return apiRequest(
            `${BASE_URL}/saas?${params.toString()}`,
            { method: "GET" }
        );
    }
};