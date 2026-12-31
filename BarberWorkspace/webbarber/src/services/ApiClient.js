import { TokenService } from "../helpers/TokenService";
import { handlerResponse } from "../helpers/HandlerResponse";

export async function apiRequest(url, options = {}) {
    const token = TokenService.load();

    const headers = new Headers(options.headers || {});

    headers.set("Accept", "application/json");

    if (options.body && !(options.body instanceof FormData)) {
        headers.set("Content-Type", "application/json");
    }

    if (token) {
        headers.set(
            "Authorization",
            `Bearer ${token}`
        );
    }

    const response = await fetch(url, {
        ...options,
        headers
    });

    return handlerResponse(response);
}