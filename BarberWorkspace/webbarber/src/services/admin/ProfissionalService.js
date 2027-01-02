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

const ProfissionalService = {
    listarProfissionais,
    obterProfissionalPorId
};

export default ProfissionalService;