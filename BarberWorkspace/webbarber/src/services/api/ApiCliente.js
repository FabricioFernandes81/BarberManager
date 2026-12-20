
import { ApiConfig } from "./ApiConfig";
import { apiRequest } from "./ApiClient";

export function apiClienteRequest(path, options = {}) {
    return apiRequest(
        ApiConfig.cliente,
        path,
        options,
        "cliente"
    );
}
