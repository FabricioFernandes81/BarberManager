
import React, { useState } from "react";
import { NavLink, useLocation } from "react-router-dom";

export const MenuItem = ({
    icon,
    label,
    path,
    children,
    isCollapsed
}) => {
    const location = useLocation();

    const hasChildren = Boolean(children?.length);

    const [isOpen, setIsOpen] = useState(
        location.pathname.startsWith(path)
    );

    return (
        <li className="menu-item">

            {hasChildren ? (
                <button
                    type="button"
                    className={`menu-link ${
                        location.pathname.startsWith(path)
                            ? "active"
                            : ""
                    }`}
                    onClick={() => setIsOpen(prev => !prev)}
                    aria-expanded={isOpen}
                >
                    <span className="material-symbols-rounded">
                        {icon}
                    </span>

                    {!isCollapsed && (
                        <>
                            <span className="menu-label">
                                {label}
                            </span>

                            <span className="material-symbols-rounded arrow">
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
                    className={({ isActive }) =>
                        `menu-link ${isActive ? "active" : ""}`
                    }
                >
                    <span className="material-symbols-rounded">
                        {icon}
                    </span>

                    {!isCollapsed && (
                        <span className="menu-label">
                            {label}
                        </span>
                    )}
                </NavLink>
            )}

            {!isCollapsed && hasChildren && isOpen && (
                <ul className="sub-menu">

                    {children.map(item => (
                        <li key={item.id}>
                            <NavLink
                                to={item.path}
                                className={({ isActive }) =>
                                    `sub-menu-link ${
                                        isActive ? "active-sub" : ""
                                    }`
                                }
                            >
                                <span className="sub-menu-label">
                                    {item.label}
                                </span>
                            </NavLink>
                        </li>
                    ))}

                </ul>
            )}

        </li>
    );
};
