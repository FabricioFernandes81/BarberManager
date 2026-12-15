
import { apiRequest } from "./ApiClient";
import { API_CONFIG } from "./apiConfig";

const BASE_URL = `${API_CONFIG.SAAS_URL}/api/Roles`;

export const RoleSaasService = {
    async listar({
        pageNumber = 1,
        pageSize = 10,
        searchTerm = ""
    } = {}) {
        const params = new URLSearchParams({
            pageNumber: String(pageNumber),
            pageSize: String(pageSize),
            searchTerm: searchTerm.trim()
        });

        return apiRequest(
            `${BASE_URL}/saas?${params.toString()}`,
            { method: "GET" }
        );
    },

    async listarDisponiveis() {
        const response = await this.listar({
            pageNumber: 1,
            pageSize: 50
        });

        const roles = response?.data ?? [];

        return roles.filter(role =>
            role.ativo === true &&
            role.ehSistema === false
        );
    },

    async obterPorId(roleId) {
        return apiRequest(
            `${BASE_URL}/saas/${roleId}`,
            { method: "GET" }
        );
    },

    async alterarStatus(roleId, ativo) {
        return apiRequest(
            `${BASE_URL}/saas/${roleId}/status`,
            {
                method: "PATCH",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({ ativo })
            }
        );
    },
    async listarPermissoes() {
    return apiRequest(
        `${BASE_URL}/saas/permissoes-disponiveis`,
        { method: "GET" }
    );
},

async criar(dados) {
    return apiRequest(
        `${BASE_URL}/saas`,
        {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                nome: dados.nome,
                descricao: dados.descricao || null,
                permissaoIds: dados.permissaoIds
            })
        }
    );
},
async obterPorId(roleId) {
    return apiRequest(
        `${BASE_URL}/saas/${roleId}`,
        { method: "GET" }
    );
},

async atualizar(roleId, dados) {
    return apiRequest(
        `${BASE_URL}/saas/${roleId}`,
        {
            method: "PUT",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                nome: dados.nome,
                descricao: dados.descricao || null,
                permissaoIds: dados.permissaoIds
            })
        }
    );
}

};
