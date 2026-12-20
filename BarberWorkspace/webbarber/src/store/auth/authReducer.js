
import {
    AUTH_SESSIONS_RESTORED,
    AUTH_LOGIN_SUCCESS,
    AUTH_LOGOUT
} from "./authTypes";

const initialState = {
    initialized: false,

    admin: {
        isAuthenticated: false,
        expiraEm: null
    },

    cliente: {
        isAuthenticated: false,
        expiraEm: null
    }
};

function authReducer(state = initialState, action) {
    switch (action.type) {
        case AUTH_SESSIONS_RESTORED:
            return {
                initialized: true,

                admin: {
                    isAuthenticated: Boolean(action.payload.admin),
                    expiraEm: action.payload.admin?.expiraEm || null
                },

                cliente: {
                    isAuthenticated: Boolean(action.payload.cliente),
                    expiraEm: action.payload.cliente?.expiraEm || null
                }
            };

        case AUTH_LOGIN_SUCCESS: {
            const { tipo, expiraEm } = action.payload;

            if (!["admin", "cliente"].includes(tipo)) {
                return state;
            }

            return {
                ...state,
                [tipo]: {
                    isAuthenticated: true,
                    expiraEm
                }
            };
        }

        case AUTH_LOGOUT: {
            const { tipo } = action.payload;

            if (!["admin", "cliente"].includes(tipo)) {
                return state;
            }

            return {
                ...state,
                [tipo]: {
                    isAuthenticated: false,
                    expiraEm: null
                }
            };
        }

        default:
            return state;
    }
}

export default authReducer;
