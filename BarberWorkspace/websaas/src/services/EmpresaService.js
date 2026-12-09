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
    }
};