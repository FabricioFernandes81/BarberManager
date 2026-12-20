
import {
    AUTH_SESSIONS_RESTORED,
    AUTH_LOGIN_SUCCESS,
    AUTH_LOGOUT
} from "./authTypes";

export function restaurarSessoes(adminSessao, clienteSessao) {
    return {
        type: AUTH_SESSIONS_RESTORED,
        payload: {
            admin: adminSessao
                ? { expiraEm: adminSessao.expiraEm }
                : null,
            cliente: clienteSessao
                ? { expiraEm: clienteSessao.expiraEm }
                : null
        }
    };
}

export function authLoginSuccess(tipo, expiraEm) {
    return {
        type: AUTH_LOGIN_SUCCESS,
        payload: {
            tipo,
            expiraEm
        }
    };
}

export function authLogout(tipo) {
    return {
        type: AUTH_LOGOUT,
        payload: { tipo }
    };
}
