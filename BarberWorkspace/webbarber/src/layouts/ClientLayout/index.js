
import { Outlet } from "react-router-dom";
import LogoutButton from "../../components/common/LogoutButton";
function ClientLayout() {
    return (
        <div className="layout layout-client">
           <header className="layout-header">
    <strong>BarberManager</strong>
    <span>Área do cliente</span>
    <LogoutButton tipo="cliente" />
</header>

            <main className="layout-content">
                <Outlet />
            </main>

            <footer className="layout-footer">
                Área do cliente
            </footer>
        </div>
    );
}

export default ClientLayout;
