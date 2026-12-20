
import { Outlet } from "react-router-dom";
import LogoutButton from "../../components/common/LogoutButton";

function AdminLayout() {
    return (
        <div className="layout layout-admin">
            <header className="layout-header">
    <strong>BarberManager</strong>
    <span>Painel administrativo</span>
    <LogoutButton tipo="admin" />
</header>

            <main className="layout-content">
                <Outlet />
            </main>

            <footer className="layout-footer">
                Gestão da barbearia
            </footer>
        </div>
    );
}

export default AdminLayout;
