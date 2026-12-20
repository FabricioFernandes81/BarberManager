
import { apiClienteRequest } from "../api/ApiCliente";
import { salvarSessao, limparSessao } from "./SessionStorage";

const TIPO_ACESSO_CLIENTE = 3;
const TIPO_SESSAO = "cliente";

export async function loginCliente(email, senha) {
    const resultado = await apiClienteRequest("/api/Auth/login", {
        method: "POST",
          skipAuth: true,
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            email,
            senha,
            tipoAcesso: TIPO_ACESSO_CLIENTE
        })
    });

    if (resultado.sucesso && resultado.accessToken) {
        salvarSessao(
            TIPO_SESSAO,
            resultado.accessToken,
            resultado.expiraEm
        );
    }

    return resultado;
}

export function logoutCliente() {
    limparSessao(TIPO_SESSAO);
}

const ClienteAuthService = {
    login: loginCliente,
    logout: logoutCliente
};

export default ClienteAuthService;
