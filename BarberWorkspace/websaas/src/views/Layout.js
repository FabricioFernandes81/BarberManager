import React, { useState } from "react";

import { Navbar } from "./Navbar";
import { Sidebar } from "./Sidebar";
import "../assets/css/AdminLayout.css";
import { Outlet } from "react-router-dom";

export function Layout() {

    const [sidebarCollapsed, setSidebarCollapsed] = useState(false);


    const toggleSidebar = () => {

        setSidebarCollapsed(prev => !prev);

    };


    return (

        <div
            className={`admin-layout ${
                sidebarCollapsed
                    ? "sidebar-collapsed"
                    : ""
            }`}
        >

            {/* ==================================================
                NAVBAR
            ================================================== */}

            <Navbar
                onToggleSidebar={toggleSidebar}
            />


            {/* ==================================================
                CORPO
            ================================================== */}

            <div className="admin-body">

                {/* SIDEBAR */}

                <Sidebar
                    isCollapsed={sidebarCollapsed}
                />


                {/* ==================================================
                    CONTEÚDO DA ROTA
                ================================================== */}

                <main className="main-content">

                    <Outlet />

                </main>

            </div>

        </div>
    );
}


