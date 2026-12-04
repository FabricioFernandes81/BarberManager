
import { TypeLogin } from "../action/Type/typeLogin";

const initialState = {

    dataFormLogin: {

        email: "",

        senha: "",

        tipoAcesso: "1",

        empresa: null,

        rememberMe: false
    },

    loading: false,

    error: null,

    isAuthenticated: false,

    accessToken: null,

    expires: null,

    user: null,

    email: null,

    roles: [],

    permissions: [],

    claims: null
};


export const AuthenticationReducer = (
    state = initialState,
    action
) => {

    switch (action.type) {

        case TypeLogin.GET_LOGIN_REQUEST:

            return {
                ...state,
                loading: true,
                error: null
            };


        case TypeLogin.UPDATE_LOGIN_FIELD:

            return {

                ...state,

                dataFormLogin: {

                    ...state.dataFormLogin,

                    [action.payload.field]:
                        action.payload.value
                }
            };


        case TypeLogin.RESET_FORM:

            return {

                ...state,

                dataFormLogin: {
                    ...initialState.dataFormLogin
                },

                loading: false,

                error: null
            };


        case TypeLogin.LOGIN_SUCCESS:

            return {

                ...state,

                loading: false,

                isAuthenticated: true,

                error: null,

                accessToken:
                    action.payload.accessToken,

                expires:
                    action.payload.expires,

                user:
                    action.payload.user,

                email:
                    action.payload.email,

                roles:
                    action.payload.roles ?? [],

                permissions:
                    action.payload.permissions ?? [],

                claims:
                    action.payload.claims,

                dataFormLogin: {

                    ...state.dataFormLogin,

                    senha: ""
                }
            };


        case TypeLogin.LOGIN_ERROR:

            return {

                ...state,

                loading: false,

                error: action.payload
            };


        case TypeLogin.LOGIN_LOGOUT:

            return {

                ...initialState,

                dataFormLogin: {
                    ...initialState.dataFormLogin
                }
            };


        default:

            return state;
    }
};
