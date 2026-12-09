import { combineReducers } from "redux";
import { AuthenticationReducer } from "./Authentication.reducer";
import { BarbeariasReducer } from "./Barbearias.reducer";
/*import {Clients} from "./Clients";
import { Profissionais } from "./Profissional";
import { Servicoreducer } from "./Service";
import { CategoriaReducer } from "./Categorias";
import { ProdutosReducer} from "./Produtos";
import AgendamentoReducer from "./agendamentoReducer";*/
const rootReducer = combineReducers({
    
    Authentication: AuthenticationReducer,
    Barbearias: BarbeariasReducer
  /*  Clients,
    Profissionais,
    Service: Servicoreducer,
    Categoria: CategoriaReducer,
    ProdutosReducer: ProdutosReducer,
    agendamentos: AgendamentoReducer*/
    
})


export default rootReducer;