
import { handlerResponse } from "./HandlerResponse";
import {
    obterAccessToken,
    limparSessao
} from "../auth/SessionStorage";

import Store from "../../store/Store";
import { authLogout } from "../../store/auth/authActions";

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

    // Encerra somente a sessão relacionada à requisição.
    if (
        response.status === 401 &&
        !skipAuth &&
        (tipoSessao === "admin" || tipoSessao === "cliente")
    ) {
        limparSessao(tipoSessao);
        Store.dispatch(authLogout(tipoSessao));
    }

    return handlerResponse(response);
}
