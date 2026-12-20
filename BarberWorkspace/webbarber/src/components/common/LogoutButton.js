import { useDispatch } from "react-redux";
import { useNavigate } from "react-router-dom";

import AdminAuthService from "../../services/auth/AdminAuthService";
import ClienteAuthService from "../../services/auth/ClienteAuthService";

import { authLogout } from "../../store/auth/authActions";

function LogoutButton({ tipo }) {
    const dispatch = useDispatch();
    const navigate = useNavigate();

    function handleLogout() {
        if (tipo === "admin") {
            AdminAuthService.logout();
            dispatch(authLogout("admin"));
            navigate("/admin/login", { replace: true });
            return;
        }

        if (tipo === "cliente") {
            ClienteAuthService.logout();
            dispatch(authLogout("cliente"));
            navigate("/cliente/login", { replace: true });
        }
    }

    return (
        <button type="button" onClick={handleLogout}>
            Sair
        </button>
    );
}

export default LogoutButton;