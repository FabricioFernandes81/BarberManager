
import { Outlet } from "react-router-dom";

function PublicLayout() {
    return (
        <div className="layout layout-public">
            <header className="layout-header">
                <strong>BarberManager</strong>
                <span>Experiência pública</span>
            </header>

            <main className="layout-content">
                <Outlet />
            </main>

            <footer className="layout-footer">
                BarberManager
            </footer>
        </div>
    );
}

export default PublicLayout;
