
import { apiRequest } from "./ApiClient";
import { API_CONFIG } from "./apiConfig";

const BASE_URL = `${API_CONFIG.SAAS_URL}/api/Usuarios`;

const jsonHeaders = {
    "Content-Type": "application/json"
};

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
    },

    async criar(usuario) {
        return apiRequest(`${BASE_URL}/saas`, {
            method: "POST",
            headers: jsonHeaders,
            body: JSON.stringify(usuario)
        });
    },

    async atualizar(usuarioId, usuario) {
        return apiRequest(`${BASE_URL}/saas/${usuarioId}`, {
            method: "PUT",
            headers: jsonHeaders,
            body: JSON.stringify({
                usuarioId,
                nome: usuario.nome,
                email: usuario.email,
                telefone: usuario.telefone || null,
                roleId: usuario.roleId
            })
        });
    },

    async alterarStatus(usuarioId, ativo) {
        return apiRequest(
            `${BASE_URL}/saas/${usuarioId}/status`,
            {
                method: "PATCH",
                headers: jsonHeaders,
                body: JSON.stringify({
                    usuarioId,
                    ativo
                })
            }
        );
    },
    async obterPorId(usuarioId) {
    return apiRequest(
        `${BASE_URL}/saas/${usuarioId}`,
        { method: "GET" }
    );
},
};
