
import { useState } from "react";
import { Outlet } from "react-router-dom";

import Navbar from "../../components/navigation/Navbar";
import Sidebar from "../../components/navigation/Sidebar";

import "../../components/navigation/navigation.css";

function AdminLayout() {
    const [sidebarCollapsed, setSidebarCollapsed] = useState(false);
    const [mobileOpen, setMobileOpen] = useState(false);

    function handleToggleSidebar() {
        setSidebarCollapsed(prev => !prev);
        setMobileOpen(prev => !prev);
    }

    function handleCloseMobileSidebar() {
        setMobileOpen(false);
    }

    return (
        <div className="wb-admin-layout">
            <Navbar
                onToggleSidebar={handleToggleSidebar}
            />

            <div className="wb-admin-body">
                <Sidebar
                    isCollapsed={sidebarCollapsed}
                    isMobileOpen={mobileOpen}
                />

                {mobileOpen && (
                    <button
                        type="button"
                        className="wb-sidebar-overlay"
                        onClick={handleCloseMobileSidebar}
                        aria-label="Fechar menu"
                    />
                )}

                <main
                    className={[
                        "wb-admin-content",
                        sidebarCollapsed
                            ? "sidebar-collapsed"
                            : ""
                    ].join(" ")}
                    onClick={handleCloseMobileSidebar}
                >
                    <Outlet />
                </main>
            </div>
        </div>
    );
}

export default AdminLayout;
