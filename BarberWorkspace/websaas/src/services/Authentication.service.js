import { handlerResponse } from "../helpers/HandlerResponse";

const ApiSaas = "https://localhost:7152";

class AuthenticationService {

    async login(data) {

        const payload = {
            email: data.email.trim(),
            senha: data.senha,
            tipoAcesso: Number(data.tipoAcesso ?? 1)
        };

        const requestOptions = {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "Accept": "application/json"
            },
            body: JSON.stringify(payload)
        };

        try {

            const response = await fetch(
                `${ApiSaas}/api/Auth/login`,
                requestOptions
            );

           return await handlerResponse(response, {
    handleUnauthorized: false
});

        } catch (error) {

            console.error(
                "Erro ao autenticar na API SaaS:",
                error
            );

            throw error;
        }
    }
}

export default new AuthenticationService();
