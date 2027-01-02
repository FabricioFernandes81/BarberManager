import { apiAdminRequest } from "../api/ApiAdmin";

const BASE_URL = "/api/Clientes";

export async function listarClientes({
    pageNumber = 1,
    pageSize = 20,
    searchTerm = null,
    signal
} = {}) {
    const params = new URLSearchParams({
        pageNumber: String(pageNumber),
        pageSize: String(pageSize)
    });

    if (searchTerm?.trim()) {
        params.set("searchTerm", searchTerm.trim());
    }

    return apiAdminRequest(`${BASE_URL}?${params.toString()}`, {
        method: "GET",
        signal
    });
}

const ClienteService = {
    listarClientes
};

export default ClienteService;