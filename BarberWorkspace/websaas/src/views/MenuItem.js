import React, { useState, useEffect } from 'react';
import { NavLink, useLocation } from 'react-router-dom';

export const MenuItem = ({
    icon,
    label,
    path,
    subItems,
    isCollapsed
}) => {
  const location = useLocation();
  const [isOpen, setIsOpen] = useState(location.pathname.startsWith(path));

  return (
    <li className="menu-item">
      {subItems ? (
        // Link Pai com Sub-itens
        <div className={`menu-link ${location.pathname.startsWith(path) ? 'active' : ''}`} 
             onClick={() => !isCollapsed && setIsOpen(!isOpen)}>
          <span className="material-symbols-rounded">{icon}</span>
          {!isCollapsed && (
            <>
              <span className="menu-label">{label}</span>
              <span className="material-symbols-rounded arrow">
                {isOpen ? 'expand_less' : 'expand_more'}
              </span>
            </>
          )}
        </div>
      ) : (
        // Link Pai Simples
        <NavLink 
          to={path} 
          className={({ isActive }) => `menu-link ${isActive ? 'active' : ''}`}
        >
          <span className="material-symbols-rounded">{icon}</span>
          {!isCollapsed && <span className="menu-label">{label}</span>}
        </NavLink>
      )}
      
      {/* Sub-menu ajustado para espelhar o estilo do pai */}
      {!isCollapsed && subItems && isOpen && (
        <ul className="sub-menu">
          {subItems.map((item) => (
            <li key={item.label}>
              <NavLink 
                to={item.path} 
                className={({ isActive }) => `sub-menu-link ${isActive ? 'active-sub' : ''}`}
              >
                {/* Opcional: Adicionar um ponto ou ícone menor para igualar o alinhamento */}
                <span className="sub-menu-label">{item.label}</span>
              </NavLink>
            </li>
          ))}
        </ul>
      )}
    </li>
  );
};