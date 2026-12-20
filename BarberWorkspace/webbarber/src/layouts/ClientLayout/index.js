
import { Outlet } from "react-router-dom";

function ClientLayout() {
    return (
        <div className="layout layout-client">
            <header className="layout-header">
                <strong>BarberManager</strong>
                <span>Área do cliente</span>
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
