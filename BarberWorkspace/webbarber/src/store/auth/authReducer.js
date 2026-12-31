import {
    AUTH_SESSIONS_RESTORED,
    AUTH_LOGIN_SUCCESS,
    AUTH_LOGOUT
} from "./authTypes";

function criarSessao(perfil = null, expiraEm = null) {
    return {
        isAuthenticated: Boolean(perfil),
        expiraEm,

        usuarioId: perfil?.usuarioId || null,
        email: perfil?.email || null,
        tipoUsuario: perfil?.tipoUsuario || null,

        empresaId: perfil?.empresaId || null,
        profissionalId: perfil?.profissionalId || null,

        roles: perfil?.roles || [],
        permissoes: perfil?.permissoes || []
    };
}

const initialState = {
    initialized: false,

    admin: criarSessao(),
    cliente: criarSessao()
};

function authReducer(state = initialState, action) {
    switch (action.type) {

        case AUTH_SESSIONS_RESTORED: {
            const { admin, cliente } = action.payload;

            return {
                initialized: true,

                admin: criarSessao(
                    admin?.perfil,
                    admin?.expiraEm
                ),

                cliente: criarSessao(
                    cliente?.perfil,
                    cliente?.expiraEm
                )
            };
        }

        case AUTH_LOGIN_SUCCESS: {
            const {
                tipo,
                expiraEm,
                perfil
            } = action.payload;

            if (!["admin", "cliente"].includes(tipo)) {
                return state;
            }

            return {
                ...state,

                [tipo]: criarSessao(
                    perfil,
                    expiraEm
                )
            };
        }

        case AUTH_LOGOUT: {
            const { tipo } = action.payload;

            if (!["admin", "cliente"].includes(tipo)) {
                return state;
            }

            return {
                ...state,
                [tipo]: criarSessao()
            };
        }

        default:
            return state;
    }
}

export default authReducer;