
import { ApiConfig } from "./ApiConfig";
import { apiRequest } from "./ApiClient";

export function apiAdminRequest(path, options = {}) {
    return apiRequest(
        ApiConfig.admin,
        path,
        options,
        "admin"
    );
}
