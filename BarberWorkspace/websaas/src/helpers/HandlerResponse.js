
export async function handlerResponse(response) {

    const contentType =
        response.headers.get("content-type");

    const isJson =
        contentType?.includes("application/json");

    const data = isJson
        ? await response.json()
        : await response.text();

    if (!response.ok) {

        const errorMessage =
            data?.mensagem ||
            data?.message ||
            data?.detail ||
            data?.title ||
            data?.error ||
            (typeof data === "string" ? data : null) ||
            `Erro HTTP ${response.status}`;

        throw new Error(errorMessage);
    }

    return data;
}
