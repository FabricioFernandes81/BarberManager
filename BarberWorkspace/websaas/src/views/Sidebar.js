
import React, { useMemo } from "react";
import { MenuItem } from "./MenuItem";
import "../assets/css/Sidebar.css";

import { usePermissions } from "../hooks/usePermissions";
import { menuConfig } from "../config/menuConfig";
import { MenuPermissionService } from "../helpers/MenuPermissionService";

export function Sidebar({ isCollapsed }) {

    const { permissions } = usePermissions();

    const visibleMenus = useMemo(
        () => MenuPermissionService.filterMenuItems(
            menuConfig,
            permissions
        ),
        [permissions]
    );

    return (
        <aside
            className={`sidebar ${
                isCollapsed ? "collapsed" : ""
            }`}
        >
            <div className="sidebar-content">

                {/* PESQUISA */}

                <form
                    className="search-form"
                    onSubmit={(event) => event.preventDefault()}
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

                {/* MENU */}

                <ul className="menu-list">

                    {visibleMenus.map(item => (
                        <MenuItem
                            key={item.id}
                            item={item}
                            isCollapsed={isCollapsed}
                        />
                    ))}

                </ul>

            </div>
        </aside>
    );
}
