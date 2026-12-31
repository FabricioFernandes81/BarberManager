import {
    AUTH_SESSIONS_RESTORED,
    AUTH_LOGIN_SUCCESS,
    AUTH_LOGOUT
} from "./authTypes";

import {
    decodificarAccessToken
} from "../../helpers/AuthClaimsService";

function criarPerfilSessao(sessao) {
    if (!sessao?.accessToken) {
        return null;
    }

    return decodificarAccessToken(
        sessao.accessToken
    );
}

export function restaurarSessoes(
    adminSessao,
    clienteSessao
) {
    return {
        type: AUTH_SESSIONS_RESTORED,

        payload: {
            admin: adminSessao
                ? {
                    perfil: criarPerfilSessao(adminSessao),
                    expiraEm: adminSessao.expiraEm
                }
                : null,

            cliente: clienteSessao
                ? {
                    perfil: criarPerfilSessao(clienteSessao),
                    expiraEm: clienteSessao.expiraEm
                }
                : null
        }
    };
}

export function authLoginSuccess(
    tipo,
    expiraEm,
    accessToken
) {
    return {
        type: AUTH_LOGIN_SUCCESS,

        payload: {
            tipo,
            expiraEm,
            perfil: decodificarAccessToken(accessToken)
        }
    };
}

export function authLogout(tipo) {
    return {
        type: AUTH_LOGOUT,
        payload: { tipo }
    };
}