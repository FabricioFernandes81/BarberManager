
import { Link } from "react-router-dom";

function AccessDenied() {
    return (
        <div className="access-denied">
            <h1>403</h1>
            <h3>Acesso não autorizado</h3>

            <p>
                Você não possui permissão para acessar este recurso.
            </p>

            <Link to="/dashboard">
                Voltar ao Dashboard
            </Link>
        </div>
    );
}

export default AccessDenied;
