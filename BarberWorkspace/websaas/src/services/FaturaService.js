
import { apiRequest } from "./ApiClient";
import { API_CONFIG } from "../config/apiConfig";

const BASE_URL = `${API_CONFIG.SAAS_URL}/api`;

const FaturaService = {
    async listarPorAssinatura(
        assinaturaId,
        {
            pageNumber = 1,
            pageSize = 10
        } = {}
    ) {
        if (!assinaturaId) {
            throw new Error("O identificador da assinatura é obrigatório.");
        }

        const params = new URLSearchParams({
            PageNumber: pageNumber,
            PageSize: pageSize
        });

        return apiRequest(
            `${BASE_URL}/Assinatura/${assinaturaId}/faturas?${params}`,
            {
                method: "GET"
            }
        );
    },

    async obterDetalhes(faturaId) {
        if (!faturaId) {
            throw new Error("O identificador da fatura é obrigatório.");
        }

        return apiRequest(
            `${BASE_URL}/Pagamento/faturas/${faturaId}/detalhes`,
            {
                method: "GET"
            }
        );
    }
};

export default FaturaService;
