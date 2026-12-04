
import React, { useState } from "react";
import { MenuItem } from "./MenuItem";
import "../assets/css/Sidebar.css";

export function Sidebar({ isCollapsed }) {

    return (

        <aside
            className={`sidebar ${
                isCollapsed
                    ? "collapsed"
                    : ""
            }`}
        >

            <div className="sidebar-content">

                {/* ==================================================
                    PESQUISA
                ================================================== */}

                <form
                    className="search-form"
                    onClick={(event) => {
                        event.preventDefault();
                    }}
                >

                    <span className="material-symbols-rounded">
                        search
                    </span>

                    {!isCollapsed && (
                        <input
                            type="search"
                            placeholder="Pesquisar..."
                        />
                    )}

                </form>


                {/* ==================================================
                    MENU
                ================================================== */}

                <ul className="menu-list">

                    <MenuItem
                        icon="grid_view"
                        label="Dashboard"
                        path="/dashboard"
                        isCollapsed={isCollapsed}
                    />


                    <MenuItem
                        icon="add_ad"
                        label="Cadastros"
                        path="/cadastros"
                        isCollapsed={isCollapsed}
                        subItems={[
                            {
                                label: "Empresa",
                                path: "/empresa"
                            },
                            {
                                label: "Filial",
                                path: "/filial"
                            },
                            {
                                label: "Plano",
                                path: "/planos"
                            },
                            {
                                label: "Assinaturas",
                                path: "/assinaturas"
                            }
                        ]}
                    />


                    <MenuItem
                        icon="group"
                        label="Operadores"
                        path="/operadores"
                        isCollapsed={isCollapsed}
                    />

                </ul>

            </div>

        </aside>
    );
}