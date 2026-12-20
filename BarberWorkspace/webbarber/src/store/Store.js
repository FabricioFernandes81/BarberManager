
import {
    legacy_createStore as createStore,
    applyMiddleware,
    compose
} from "redux";

import { thunk } from "redux-thunk";
import rootReducer from "./rootReducer";

const composeEnhancers =
    typeof window !== "undefined" &&
    window.__REDUX_DEVTOOLS_EXTENSION_COMPOSE__
        ? window.__REDUX_DEVTOOLS_EXTENSION_COMPOSE__
        : compose;

const Store = createStore(
    rootReducer,
    composeEnhancers(applyMiddleware(thunk))
);

export default Store;
