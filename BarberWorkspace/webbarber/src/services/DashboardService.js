import { apiAdminRequest } from "./api/ApiAdmin";

export async function obterDashboardOperacional() {
    return apiAdminRequest("/api/Dashboard/operacional", {
        method: "GET"
    });
}