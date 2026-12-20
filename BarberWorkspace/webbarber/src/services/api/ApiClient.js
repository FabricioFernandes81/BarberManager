
import { handlerResponse } from "./HandlerResponse";

export async function apiRequest(baseUrl, path, options = {}) {
    const normalizedPath = path.startsWith("/")
        ? path
        : `/${path}`;

    const headers = new Headers(options.headers || {});

    headers.set("Accept", "application/json");

    const response = await fetch(
        `${baseUrl}${normalizedPath}`,
        {
            ...options,
            headers
        }
    );

    return handlerResponse(response);
}
