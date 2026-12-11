import { combineReducers } from "redux";
import { AuthenticationReducer } from "./Authentication.reducer";
import { BarbeariasReducer } from "./Barbearias.reducer";
import { PlanosReducer } from "./Planos.reducer";
import { AssinaturasReducer } from "./Assinaturas.reducer";

const rootReducer = combineReducers({
    
    Authentication: AuthenticationReducer,
    Barbearias: BarbeariasReducer,
    Planos: PlanosReducer,
   Assinaturas: AssinaturasReducer
    
})


export default rootReducer;