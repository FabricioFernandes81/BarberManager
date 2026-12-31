
import { useMemo } from "react";

import MenuItem from "../MenuItem";
import { useAdminPermissions } from "../../../hooks/useAdminPermissions";

import { menuConfig } from "../../../config/menuConfig";
import { MenuPermissionService } from "../../../helpers/MenuPermissionService";

function Sidebar({
    isCollapsed,
    isMobileOpen
}) {
    const {
        permissoes,
        roles
    } = useAdminPermissions();

    const visibleMenus = useMemo(
        () => MenuPermissionService.filterMenuItems(
            menuConfig,
            permissoes,
            roles
        ),
        [permissoes, roles]
    );

    return (
        <aside
            className={[
                "wb-sidebar",
                isCollapsed ? "collapsed" : "",
                isMobileOpen ? "mobile-open" : ""
            ].join(" ")}
        >
            <div className="wb-sidebar-content">
                <div className="wb-sidebar-section">
                    {!isCollapsed && (
                        <span className="wb-sidebar-title">
                            MENU PRINCIPAL
                        </span>
                    )}

                    <ul className="wb-menu-list">
                        {visibleMenus.map(item => (
                            <MenuItem
                                key={item.id}
                                {...item}
                                isCollapsed={isCollapsed}
                            />
                        ))}
                    </ul>
                </div>
            </div>

            <footer className="wb-sidebar-footer">
                {!isCollapsed && (
                    <span>BarberManager</span>
                )}
            </footer>
        </aside>
    );
}

export default Sidebar;
