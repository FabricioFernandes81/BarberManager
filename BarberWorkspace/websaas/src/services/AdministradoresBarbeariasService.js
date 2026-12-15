
import { apiRequest } from "./ApiClient";
import { API_CONFIG } from "./apiConfig";

const ENDPOINT =
    `${API_CONFIG.SAAS_URL}/api/Usuarios/administradores-barbearias`;

export const AdministradoresBarbeariasService = {
    async listar({
        pageNumber = 1,
        pageSize = 10,
        searchTerm = ""
    } = {}) {
        const params = new URLSearchParams({
            PageNumber: String(pageNumber),
            PageSize: String(pageSize)
        });

        if (searchTerm.trim()) {
            params.set("SearchTerm", searchTerm.trim());
        }

        return apiRequest(
            `${ENDPOINT}?${params.toString()}`,
            { method: "GET" }
        );
    }
};
