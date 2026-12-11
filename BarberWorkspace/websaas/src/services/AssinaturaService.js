
import { apiRequest } from "./ApiClient";
import { API_CONFIG } from "./apiConfig";

const ENDPOINT = `${API_CONFIG.SAAS_URL}/api/Assinatura`;

export const AssinaturaService = {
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

        if (status && status !== "Todos") {
            params.set("Status", status);
        }

        if (sortBy) {
            params.set("SortBy", sortBy);
        }

        return apiRequest(
            `${ENDPOINT}?${params.toString()}`,
            { method: "GET" }
        );
    }
};
