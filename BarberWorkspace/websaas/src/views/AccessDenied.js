import { Link } from "react-router-dom";
import ProtectedPermission from "./components/ProtectedPermission";
import AccessDenied from "./views/AccessDenied";
function AccessDenied() {
    return (
        <div className="container mt-5 text-center">
            <h1>403</h1>

            <h3>Acesso não autorizado</h3>

            <p>
                Você não possui permissão para acessar
                este recurso.
            </p>

            <Link to="/dashboard" className="btn btn-primary">
                Voltar ao Dashboard
            </Link>
        </div>
    );
}

export default AccessDenied;