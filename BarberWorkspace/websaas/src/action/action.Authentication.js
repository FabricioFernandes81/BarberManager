
import { TypeLogin } from "./Type/typeLogin";

import AuthenticationService from "../services/Authentication.service";

import { TokenService } from "../helpers/TokenService";


export const SubmitLogin = (data) => {

    return async (dispatch) => {

        dispatch({
            type: TypeLogin.GET_LOGIN_REQUEST
        });

        if (
            !data.email?.trim() ||
            !data.senha
        ) {

            const message =
                "Informe o e-mail e a senha.";

            dispatch({
                type: TypeLogin.LOGIN_ERROR,
                payload: message
            });

            throw new Error(message);
        }

        try {

            const response =
                await AuthenticationService.login(data);


            console.log("LOGIN API:", {
    sucesso: response?.sucesso,
    possuiToken: Boolean(response?.accessToken),
    mensagem: response?.mensagem
});


            const sucesso =
                response?.sucesso ??
                response?.Sucesso;

            const accessToken =
                response?.accessToken ??
                response?.AccessToken;

            const mensagem =
                response?.mensagem ??
                response?.Mensagem;

            const requerSelecaoEmpresa =
                response?.requerSelecaoEmpresa ??
                response?.RequerSelecaoEmpresa;

            if (!sucesso || !accessToken) {

                const message = requerSelecaoEmpresa
                    ? "Este acesso exige seleção de empresa. Verifique o perfil utilizado."
                    : mensagem || "Não foi possível autenticar.";

                throw new Error(message);
            }

            // Salva o JWT conforme a opção do usuário.
            TokenService.save(
                accessToken,
                Boolean(data.rememberMe)
            );

            // Extrai as informações do JWT.
            const user =
                TokenService.getUser(accessToken);

            const payload = {

                accessToken,

                expires:
                    TokenService.getExpiration(accessToken),

                user,

                email:
                    TokenService.getEmail(accessToken),

                roles:
                    TokenService.getRoles(accessToken),

                permissions:
                    TokenService.getPermissions(accessToken),

                claims:
                    TokenService.getClaims(accessToken)
            };

            dispatch({

                type: TypeLogin.LOGIN_SUCCESS,

                payload
            });
            console.log(
    "TOKEN ARMAZENADO:",
    Boolean(TokenService.load())
);
            return response;

        } catch (error) {

            TokenService.remove();

            dispatch({

                type: TypeLogin.LOGIN_ERROR,

                payload:
                    error?.message ||
                    "Erro ao realizar login."
            });

            throw error;
        }
    };
};


export const UpdateLoginField = (field, value) => {

    return (dispatch) => {

        dispatch({

            type: TypeLogin.UPDATE_LOGIN_FIELD,

            payload: {
                field,
                value
            }
        });
    };
};


export const ResetForm = () => {

    return (dispatch) => {

        dispatch({
            type: TypeLogin.RESET_FORM
        });
    };
};


export const Logout = () => {

    return (dispatch) => {

        TokenService.remove();

        dispatch({
            type: TypeLogin.LOGIN_LOGOUT
        });
    };
};


export const RestoreSession = () => {

    return (dispatch) => {

        try {

            const accessToken = TokenService.load();

            if (!accessToken) {
                return;
            }

            if (TokenService.isExpired(accessToken)) {

                TokenService.remove();

                return;
            }

            dispatch({

                type: TypeLogin.LOGIN_SUCCESS,

                payload: {

                    accessToken,

                    expires:
                        TokenService.getExpiration(accessToken),

                    user:
                        TokenService.getUser(accessToken),

                    email:
                        TokenService.getEmail(accessToken),

                    roles:
                        TokenService.getRoles(accessToken),

                    permissions:
                        TokenService.getPermissions(accessToken),

                    claims:
                        TokenService.getClaims(accessToken)
                }
            });

        } finally {

            // A verificação da sessão terminou,
            // independentemente de existir token.
            dispatch({
                type: TypeLogin.SESSION_RESTORED
            });
        }
    };
};
