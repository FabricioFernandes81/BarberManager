
import { apiClienteRequest } from "../api/ApiCliente";

const BASE_URL = "/api/publico/barbearias";

const BarbeariaPublicaService = {
    async obterPorSlug(slug) {
        if (!slug?.trim()) {
            throw new Error("Slug da barbearia não informado.");
        }

        return apiClienteRequest(
            `${BASE_URL}/${encodeURIComponent(slug.trim())}`,
            {
                method: "GET"
            }
        );
    },

    async listarServicos(slug) {
        if (!slug?.trim()) {
            throw new Error("Slug da barbearia não informado.");
        }

        return apiClienteRequest(
            `${BASE_URL}/${encodeURIComponent(slug.trim())}/servicos`,
            {
                method: "GET"
            }
        );
    },
async listarProfissionais(slug, servicoId) {
    if (!slug?.trim()) {
        throw new Error("Slug da barbearia não informado.");
    }

    if (!servicoId) {
        throw new Error("Serviço não informado.");
    }

    return apiClienteRequest(
        `${BASE_URL}/${encodeURIComponent(slug.trim())}/servicos/${servicoId}/profissionais`,
        {
            method: "GET"
        }
    );
}

};

export default BarbeariaPublicaService;
