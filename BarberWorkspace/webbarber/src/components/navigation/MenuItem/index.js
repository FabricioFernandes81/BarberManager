
import { useState } from "react";
import { NavLink, useLocation } from "react-router-dom";

function MenuItem({
    icon,
    label,
    path,
    children,
    isCollapsed
}) {
    const location = useLocation();

    const hasChildren = Boolean(children?.length);

    const [isOpen, setIsOpen] = useState(
        children?.some(item =>
            location.pathname === item.path ||
            location.pathname.startsWith(`${item.path}/`)
        ) || false
    );

    const isParentActive = hasChildren &&
        children.some(item =>
            location.pathname === item.path ||
            location.pathname.startsWith(`${item.path}/`)
        );

    return (
        <li className="wb-menu-item">
            {hasChildren ? (
                <button
                    type="button"
                    className={`wb-menu-link ${
                        isParentActive ? "active" : ""
                    }`}
                    onClick={() => setIsOpen(prev => !prev)}
                    aria-expanded={isOpen}
                    title={isCollapsed ? label : undefined}
                >
                    <span className="material-symbols-rounded">
                        {icon || "circle"}
                    </span>

                    {!isCollapsed && (
                        <>
                            <span className="wb-menu-label">
                                {label}
                            </span>

                            <span className="material-symbols-rounded wb-menu-arrow">
                                {isOpen
                                    ? "expand_less"
                                    : "expand_more"}
                            </span>
                        </>
                    )}
                </button>
            ) : (
                <NavLink
                    to={path}
                    end
                    title={isCollapsed ? label : undefined}
                    className={({ isActive }) =>
                        `wb-menu-link ${
                            isActive ? "active" : ""
                        }`
                    }
                >
                    <span className="material-symbols-rounded">
                        {icon || "circle"}
                    </span>

                    {!isCollapsed && (
                        <span className="wb-menu-label">
                            {label}
                        </span>
                    )}
                </NavLink>
            )}

            {!isCollapsed && hasChildren && isOpen && (
                <ul className="wb-submenu">
                    {children.map(item => (
                        <li key={item.id}>
                            <NavLink
                                to={item.path}
                                className={({ isActive }) =>
                                    `wb-submenu-link ${
                                        isActive ? "active" : ""
                                    }`
                                }
                            >
                                {item.label}
                            </NavLink>
                        </li>
                    ))}
                </ul>
            )}
        </li>
    );
}

export default MenuItem;
