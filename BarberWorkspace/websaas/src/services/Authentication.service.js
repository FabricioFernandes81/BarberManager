import {handlerResponse} from "../helpers/HandlerResponse";

export const ApiSaas = "https://localhost:7152";

class AuthenticationService {
    async login(data) {
       
        const requestOptions = {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({email: data.email, senha: data.senha, tipoAcesso: parseInt(data.tipoAcesso), empresaId: data.empresa})
    }
     try{
        const response = await fetch(`${ApiSaas}/api/Auth/login`, requestOptions);
       
        return await handlerResponse (response);

     }catch(error){
        console.error("Error during login:", error);
        throw error;
    }
  }
}

export default new AuthenticationService();
