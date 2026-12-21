import { apiClienteRequest } from "../api/ApiCliente";

const BASE_URL = "/api/publico/barbearias";

const BarbeariaPublicaService = {
    async obterPorSlug(slug) {
        if (!slug?.trim()) {
            throw new Error("Slug da barbearia não informado.");
        }

        return apiClienteRequest(
            `${BASE_URL}/${encodeURIComponent(slug)}`,
            {
                method: "GET"
            }
        );
    }
};

export default BarbeariaPublicaService;