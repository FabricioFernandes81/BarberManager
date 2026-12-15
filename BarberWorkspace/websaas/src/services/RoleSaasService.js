
import { apiRequest } from "./ApiClient";
import { API_CONFIG } from "./apiConfig";

const BASE_URL = `${API_CONFIG.SAAS_URL}/api/Roles`;

export const RoleSaasService = {
    async listarDisponiveis() {
        const params = new URLSearchParams({
            pageNumber: "1",
            pageSize: "50"
        });

        const response = await apiRequest(
            `${BASE_URL}/saas?${params.toString()}`,
            { method: "GET" }
        );

        const roles = response?.data ?? [];

        return roles.filter(role =>
            role.ativo === true &&
            role.ehSistema === false
        );
    }
};
