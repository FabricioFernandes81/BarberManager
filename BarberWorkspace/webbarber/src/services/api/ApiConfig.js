
const normalizeBaseUrl = (url) => {
    if (!url) {
        throw new Error("URL da API não configurada.");
    }

    return url.replace(/\/+$/, "");
};

export const ApiConfig = {
    admin: normalizeBaseUrl(
        process.env.REACT_APP_API_ADMIN_URL
    ),

    cliente: normalizeBaseUrl(
        process.env.REACT_APP_API_CLIENTE_URL
    )
};
