
import { useAdminPermissions } from "../../../hooks/useAdminPermissions";
import LogoutButton from "../../common/LogoutButton";

function Navbar({ onToggleSidebar }) {
    const { email, roles } = useAdminPermissions();

    const perfil = roles.includes("AdministradorBarber")
        ? "Administrador"
        : roles.includes("Barbeiro")
            ? "Barbeiro"
            : "Usuário";

    return (
        <header className="wb-navbar">
            <div className="wb-navbar-left">
                <button
                    type="button"
                    className="wb-sidebar-toggle"
                    onClick={onToggleSidebar}
                    aria-label="Abrir ou fechar menu"
                >
                    <span className="material-symbols-rounded">
                        menu
                    </span>
                </button>

                <div className="wb-brand">
                    <span>Barber</span>
                    <strong>Manager</strong>
                </div>
            </div>

            <div className="wb-navbar-right">
                <div className="wb-user-info">
                    <strong>{perfil}</strong>
                    <span>{email || "Usuário"}</span>
                </div>

                <LogoutButton tipo="admin" />
            </div>
        </header>
    );
}

export default Navbar;
