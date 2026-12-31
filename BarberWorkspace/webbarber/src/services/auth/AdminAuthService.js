import { apiAdminRequest } from "../api/ApiAdmin";
import { salvarSessao, limparSessao } from "./SessionStorage";

const TIPO_ACESSO_OPERACIONAL = 2;
const TIPO_SESSAO = "admin";

export async function loginAdmin(email, senha, empresaId = null) {
    const resultado = await apiAdminRequest("/api/Auth/login", {
        method: "POST",
        skipAuth: true,
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            email,
            senha,
            tipoAcesso: TIPO_ACESSO_OPERACIONAL,
            empresaId
        })
    });

    // A seleção pendente não representa uma autenticação concluída.
    if (resultado.requerSelecaoEmpresa) {
        return resultado;
    }

    if (resultado.sucesso && resultado.accessToken) {
        salvarSessao(
            TIPO_SESSAO,
            resultado.accessToken,
            resultado.expiraEm
        );
    }

    return resultado;
}

export function logoutAdmin() {
    limparSessao(TIPO_SESSAO);
}

const AdminAuthService = {
    login: loginAdmin,
    logout: logoutAdmin
};

export default AdminAuthService;