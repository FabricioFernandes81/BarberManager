import { combineReducers } from "redux";
import { AuthenticationReducer } from "./Authentication.reducer";

const rootReducer = combineReducers({
    Authentication: AuthenticationReducer
});

export default rootReducer;