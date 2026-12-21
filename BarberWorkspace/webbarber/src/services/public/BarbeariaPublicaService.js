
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
},
async listarDisponibilidade(
    slug,
    servicoId,
    profissionalId,
    data,
    signal
) {
    if (!slug?.trim()) {
        throw new Error("Slug da barbearia não informado.");
    }

    if (!servicoId || !profissionalId) {
        throw new Error("Serviço e profissional devem ser informados.");
    }

    if (!data) {
        throw new Error("Data para consulta não informada.");
    }

    const url =
        `${BASE_URL}/${encodeURIComponent(slug.trim())}` +
        `/servicos/${servicoId}` +
        `/profissionais/${profissionalId}` +
        `/disponibilidade?data=${encodeURIComponent(data)}`;

    return apiClienteRequest(url, {
        method: "GET",
        signal,
        skipAuth: true
    });
}

};

export default BarbeariaPublicaService;
