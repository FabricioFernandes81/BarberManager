
import {TypeLogin} from './Type/typeLogin';
import AuthenticationService from '../services/Authentication.service';
import {TokenService} from '../helpers/TokenService';


export const  SubmitLogin = (data) => {  
    return async (dispatch) => {
        dispatch({
            type: TypeLogin.GET_LOGIN_REQUEST
        })
        if (!data.email || !data.senha){
              const errorMessage =
                "Email and password are required";

            dispatch({
                type: TypeLogin.LOGIN_ERROR,
                payload: errorMessage
            })
            throw new Error(errorMessage);
        }

        try{
            const response = await AuthenticationService.login(data)
          //  console.log("Login response:", response);

            if (!response || !response.token) {
                
                const accessToken = response?.accessToken;

                TokenService.save(accessToken);
               // TokenService.saveRefreshToken(response.refreshToken);
                console.log("Access Token saved:", accessToken);
                dispatch({
                    type: TypeLogin.LOGIN_SUCCESS,
                    payload: {
                    accessToken: accessToken,
                    expires:
                        TokenService.getExpiration(
                            accessToken
                        ),
                    user:
                        TokenService.getUser(accessToken),

                    email:
                        TokenService.getEmail(accessToken),

                    roles:
                        TokenService.getRoles(accessToken ),

                    permissions:
                        TokenService.getPermissions(accessToken),

                    claims:
                        TokenService.getClaims(accessToken)
                }
                })

            }

        }catch(error){
               const errorMessage =
                error?.message
                ?? "An error occurred during login";

            dispatch({

                type: TypeLogin.LOGIN_ERROR,

                payload: errorMessage
            });
            throw error;
        }
    }

}

export const UpdateLoginField = (field, value) => {
    return (dispatch) => {
       dispatch({
        type: TypeLogin.UPDATE_LOGIN_FIELD,
        payload: {field, value}
    })
    }
}

export const ResetForm = () => {
    return (dispatch) => {
        dispatch({
            type: TypeLogin.RESET_FORM
        })
    }
}

export const Logout = () => {
        return (dispatch) => {
            TokenService.remove();
            dispatch({
                type: TypeLogin.LOGOUT
            })
        }

}

export const CheckTokenExpiration = () => {
    return (dispatch) => {
        const token = TokenService.get();
        if (token) {
            const expiration = TokenService.getExpiration(token);
            const currentTime = Math.floor(Date.now() / 1000);
            if (currentTime >= expiration) {
                TokenService.remove();
                dispatch({
                    type: TypeLogin.LOGOUT
                })
            }
        }
    }
}

export const RestoreSession = () => {

   
     return async (dispatch) => {

        const accessToken =
            TokenService.load();

        const refreshToken =
            TokenService.loadRefreshToken();

 console.log("RestoreSession action called: ",accessToken);
        // ==========================================
        // NÃO EXISTE SESSÃO
        // ==========================================

        if (!accessToken /*&& !refreshToken*/) {

            return;
        }


        // ==========================================
        // ACCESS TOKEN AINDA VÁLIDO
        // ==========================================

        if (
            accessToken &&
            !TokenService.isExpired(accessToken)
        ) {

            dispatch({

                type: TypeLogin.LOGIN_SUCCESS,

                payload: {

                    accessToken,

                    expires:
                        TokenService.getExpiration(
                            accessToken
                        ),

                    user:
                        TokenService.getUser(
                            accessToken
                        ),

                    email:
                        TokenService.getEmail(
                            accessToken
                        ),

                    roles:
                        TokenService.getRoles(
                            accessToken
                        ),

                    permissions:
                        TokenService.getPermissions(
                            accessToken
                        ),

                    claims:
                        TokenService.getClaims(
                            accessToken
                        )
                }
            });

            return;
        }


        // ==========================================
        // ACCESS TOKEN EXPIRADO
        // ==========================================
/*
        if (!refreshToken) {

            TokenService.remove();

            dispatch({

                type: TypeLogin.LOGIN_LOGOUT

            });

            return;
        }


        // ==========================================
        // REFRESH TOKEN
        // ==========================================

  /*      try {

            const response =
                await authenticationService.refreshToken(
                    refreshToken
                );

            console.log(
                "Refresh response:",
                response
            );


            // ======================================
            // NOVOS TOKENS
            // ======================================

            const newAccessToken =
                response.accessToken;

            const newRefreshToken =
                response.refreshToken;


            if (!newAccessToken) {

                throw new Error(
                    "API não retornou Access Token."
                );
            }


            // ======================================
            // SALVA NOVOS TOKENS
            // ======================================

            TokenService.save(
                newAccessToken
            );


            if (newRefreshToken) {

                TokenService.saveRefreshToken(
                    newRefreshToken
                );
            }
*/

            // ======================================
            // ATUALIZA REDUX
            // ======================================

      /*      dispatch({

                type: TypeLogin.REFRESH_TOKEN,

                payload: {

                    accessToken:
                        newAccessToken,

                    expires:
                        TokenService.getExpiration(
                            newAccessToken
                        ),

                    user:
                        TokenService.getUser(
                            newAccessToken
                        ),

                    email:
                        TokenService.getEmail(
                            newAccessToken
                        ),

                    roles:
                        TokenService.getRoles(
                            newAccessToken
                        ),

                    permissions:
                        TokenService.getPermissions(
                            newAccessToken
                        ),

                    claims:
                        TokenService.getClaims(
                            newAccessToken
                        )
                }
            });

        /*} catch (error) {

            console.error(
                "Erro ao renovar sessão:",
                error
            );


            TokenService.remove();


            dispatch({

                type: TypeLogin.LOGOUT

            });
        }*/
    }
}