import { combineReducers } from "redux";
import { AuthenticationReducer } from "./Authentication.reducer";
import { BarbeariasReducer } from "./Barbearias.reducer";
import { PlanosReducer } from "./Planos.reducer";
import { AssinaturasReducer } from "./Assinaturas.reducer";
import { FaturasReducer } from "./Faturas.reducer";
import { DashboardReducer } from "./Dashboard.reducer";
import { UsuariosSaasReducer } from "./UsuariosSaas.reducer";
import { AdministradoresBarbeariasReducer } from "./AdministradoresBarbearias.reducer";

const rootReducer = combineReducers({
    
    Authentication: AuthenticationReducer,
    Barbearias: BarbeariasReducer,
    Planos: PlanosReducer,
    Assinaturas: AssinaturasReducer,
    Faturas: FaturasReducer,
    Dashboard: DashboardReducer,
    UsuariosSaas: UsuariosSaasReducer,
    AdministradoresBarbearias: AdministradoresBarbeariasReducer
})


export default rootReducer;