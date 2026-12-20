
import { handlerResponse } from "./HandlerResponse";
import { obterAccessToken } from "../auth/SessionStorage";

export async function apiRequest(
    baseUrl,
    path,
    options = {},
    tipoSessao = null
) {
    const normalizedPath = path.startsWith("/")
        ? path
        : `/${path}`;

    // Opção interna: não enviar token em chamadas públicas, como login.
    const { skipAuth = false, ...fetchOptions } = options;

    const headers = new Headers(fetchOptions.headers || {});

    headers.set("Accept", "application/json");

    if (!skipAuth && tipoSessao) {
        const accessToken = obterAccessToken(tipoSessao);

        if (accessToken) {
            headers.set("Authorization", `Bearer ${accessToken}`);
        }
    }

    const response = await fetch(
        `${baseUrl}${normalizedPath}`,
        {
            ...fetchOptions,
            headers
        }
    );

    return handlerResponse(response);
}
