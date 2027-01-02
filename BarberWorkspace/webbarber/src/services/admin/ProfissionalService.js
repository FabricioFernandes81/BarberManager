import { apiAdminRequest } from "../api/ApiAdmin";

const BASE_URL = "/api/Profissionais";

export async function listarProfissionais({
    pageNumber = 1,
    pageSize = 100,
    searchTerm = null,
    status = 1,
    signal
} = {}) {
    const params = new URLSearchParams({
        pageNumber: String(pageNumber),
        pageSize: String(pageSize)
    });

    if (searchTerm?.trim()) {
        params.set("searchTerm", searchTerm.trim());
    }

    if (status !== null && status !== undefined) {
        params.set("status", String(status));
    }

    return apiAdminRequest(`${BASE_URL}?${params.toString()}`, {
        method: "GET",
        signal
    });
}

export async function obterProfissionalPorId(
    profissionalId,
    signal
) {
    if (!profissionalId) {
        throw new Error("Informe o profissional.");
    }

    return apiAdminRequest(
        `${BASE_URL}/${encodeURIComponent(profissionalId)}`,
        {
            method: "GET",
            signal
        }
    );
}
export async function criarProfissional(dados) {
    return apiAdminRequest(BASE_URL, {
        method: "POST",
        body: JSON.stringify(dados)
    });
}

export async function atualizarProfissional(
    profissionalId,
    dados
) {
    if (!profissionalId) {
        throw new Error("Informe o profissional.");
    }

    return apiAdminRequest(
        `${BASE_URL}/${encodeURIComponent(profissionalId)}`,
        {
            method: "PUT",
            body: JSON.stringify(dados)
        }
    );
}

export async function gerenciarServicos(
    profissionalId,
    servicos
) {
    if (!profissionalId) {
        throw new Error("Informe o profissional.");
    }

    if (!Array.isArray(servicos)) {
        throw new Error("A lista de serviços é inválida.");
    }

    return apiAdminRequest(
        `${BASE_URL}/${encodeURIComponent(profissionalId)}/servicos`,
        {
            method: "PUT",
            body: JSON.stringify(servicos)
        }
    );
}
const ProfissionalService = {
    listarProfissionais,
    obterProfissionalPorId,
    criarProfissional,
    atualizarProfissional,
    gerenciarServicos
};

export default ProfissionalService;