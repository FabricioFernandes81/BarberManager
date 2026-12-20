
import { Navigate, Outlet, useLocation } from "react-router-dom";
import { useSelector } from "react-redux";

function ProtectedRoute({ tipo, redirectTo }) {
    const location = useLocation();

    const initialized = useSelector(
        state => state.auth.initialized
    );

    const sessao = useSelector(
        state => state.auth[tipo]
    );

    if (!initialized) {
        return (
            <div className="auth-loading">
                Verificando sessão...
            </div>
        );
    }

    if (!sessao?.isAuthenticated) {
        return (
            <Navigate
                to={redirectTo}
                replace
                state={{ from: location }}
            />
        );
    }

    return <Outlet />;
}

export default ProtectedRoute;
