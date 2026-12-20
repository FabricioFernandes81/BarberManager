
import { BrowserRouter } from "react-router-dom";
import { Provider } from "react-redux";

import Store from "../store/Store";

function AppProviders({ children }) {
    return (
        <Provider store={Store}>
            <BrowserRouter>
                {children}
            </BrowserRouter>
        </Provider>
    );
}

export default AppProviders;
