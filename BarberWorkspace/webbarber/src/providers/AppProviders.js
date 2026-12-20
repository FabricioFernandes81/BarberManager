
import { BrowserRouter } from "react-router-dom";
import { Provider } from "react-redux";

import Store from "../store/Store";
import AuthSessionInitializer from "./AuthSessionInitializer";

function AppProviders({ children }) {
    return (
        <Provider store={Store}>
            <BrowserRouter>
                <AuthSessionInitializer>
                    {children}
                </AuthSessionInitializer>
            </BrowserRouter>
        </Provider>
    );
}

export default AppProviders;
