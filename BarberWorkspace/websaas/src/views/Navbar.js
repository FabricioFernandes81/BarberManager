import React, { useState } from "react";
import "../assets/css/navbar.css";
import avatar from "../assets/images/avatar-4.jpg";
import { useDispatch, useSelector } from "react-redux";
import { useNavigate } from "react-router-dom";
import { Logout } from "../action/action.Authentication";
export function Navbar({ onToggleSidebar }) {

    const [openMenu, setOpenMenu] = useState(null);


    /* ==================================================
       CONTROLE DOS DROPDOWNS
    ================================================== */

    const toggleMenu = (menu) => {

        setOpenMenu(
            openMenu === menu
                ? null
                : menu
        );

    };
const dispatch = useDispatch();
const navigate = useNavigate();

const user = useSelector(
    (state) => state.Authentication.user
);

const handleLogout = () => {

    dispatch(Logout());

    setOpenMenu(null);

    navigate("/login", {
        replace: true
    });
};

    return (

        <nav className="navbar">

            {/* ==================================================
                LADO ESQUERDO
            ================================================== */}

            <div className="navbar-left">

                {/* Botão Sidebar */}

                <button
                    type="button"
                    className="sidebar-toggle-btn"
                    onClick={onToggleSidebar}
                    aria-label="Abrir ou fechar menu"
                >

                    <span className="material-symbols-rounded">
                        menu
                    </span>

                </button>


                {/* Logo / Marca */}

                <div className="brand">

                    <span className="brand-white">
                        Barber
                    </span>

                    <span className="brand-red">
                        Shop
                    </span>

                </div>

            </div>


            {/* ==================================================
                LADO DIREITO
            ================================================== */}

            <div className="navbar-right">

                <ul className="nav-right">


                    {/* ==================================================
                        NOTIFICAÇÕES
                    ================================================== */}

                    <li className="header-notification">

                        <div className="dropdown-primary dropdown">

                            <button
                                type="button"
                                className="dropdown-toggle"
                                onClick={() =>
                                    toggleMenu("notifications")
                                }
                                aria-label="Notificações"
                            >

                                <span className="material-symbols-rounded">
                                    notifications
                                </span>


                                <span className="badge bg-c-pink">
                                    5
                                </span>

                            </button>


                            {/* Dropdown */}

                            {openMenu === "notifications" && (

                                <ul className="notification-view dropdown-menu">

                                    {/* Cabeçalho */}

                                    <li className="notification-header">

                                        <h6>
                                            Notificações
                                        </h6>

                                        <span className="badge bg-danger">
                                            Novas
                                        </span>

                                    </li>


                                    {/* Notificação 1 */}

                                    <li>

                                        <div className="notification-item">

                                            <div className="notification-avatar">

                                                <img
                                                    src={avatar}
                                                    alt="Usuário"
                                                />

                                            </div>


                                            <div className="notification-content">

                                                <h5 className="notification-user">
                                                    Novo agendamento
                                                </h5>

                                                <p className="notification-msg">
                                                    Novo agendamento aguardando confirmação.
                                                </p>

                                                <span className="notification-time">
                                                    30 minutos atrás
                                                </span>

                                            </div>

                                        </div>

                                    </li>


                                    {/* Notificação 2 */}

                                    <li>

                                        <div className="notification-item">

                                            <div className="notification-avatar">

                                                <img
                                                    src={avatar}
                                                    alt="Usuário"
                                                />

                                            </div>


                                            <div className="notification-content">

                                                <h5 className="notification-user">
                                                    Cancelamento
                                                </h5>

                                                <p className="notification-msg">
                                                    Um cliente cancelou um agendamento.
                                                </p>

                                                <span className="notification-time">
                                                    1 hora atrás
                                                </span>

                                            </div>

                                        </div>

                                    </li>

                                </ul>

                            )}

                        </div>

                    </li>


                    {/* ==================================================
                        MENSAGENS
                    ================================================== */}

                    <li className="header-notification">

                        <div className="dropdown-primary dropdown">

                            <button
                                type="button"
                                className="dropdown-toggle displayChatbox"
                                onClick={() =>
                                    toggleMenu("messages")
                                }
                                aria-label="Mensagens"
                            >

                                <span className="material-symbols-rounded">
                                    mail
                                </span>


                                <span className="badge bg-c-green">
                                    3
                                </span>

                            </button>

                        </div>

                    </li>


                    {/* ==================================================
                        USUÁRIO
                    ================================================== */}

                    <li className="user-profile header-notification">

                        <div className="dropdown-primary dropdown">


                            {/* Botão do perfil */}

                            <button
                                type="button"
                                className="dropdown-toggle user-profile-toggle"
                                onClick={() =>
                                    toggleMenu("profile")
                                }
                                aria-label="Menu do usuário"
                            >

                                {/* Avatar */}

                                <img
                                    src={avatar}
                                    className="img-radius"
                                    alt="Perfil do usuário"
                                />


                                {/* Nome */}

                                <span>
                                    {user?.nome || user?.email || "Administrador"}
                                </span>


                                {/* Seta */}

                                <span className="material-symbols-rounded profile-arrow">
                                    keyboard_arrow_down
                                </span>

                            </button>


                            {/* ==================================================
                                MENU DO PERFIL
                            ================================================== */}

                            {openMenu === "profile" && (

                                <ul className="profile-notification dropdown-menu">


                                    {/* Configurações */}

                                    <li>

                                        <a href="/configuracoes">

                                            <span className="material-symbols-rounded">
                                                settings
                                            </span>

                                            <span>
                                                Configurações
                                            </span>

                                        </a>

                                    </li>


                                    {/* Meu Perfil */}

                                    <li>

                                        <a href="/perfil">

                                            <span className="material-symbols-rounded">
                                                person
                                            </span>

                                            <span>
                                                Meu Perfil
                                            </span>

                                        </a>

                                    </li>


                                    {/* Mensagens */}

                                    <li>

                                        <a href="/mensagens">

                                            <span className="material-symbols-rounded">
                                                mail
                                            </span>

                                            <span>
                                                Mensagens
                                            </span>

                                        </a>

                                    </li>


                                    {/* Bloquear */}

                                    <li>

                                        <a href="/bloquear">

                                            <span className="material-symbols-rounded">
                                                lock
                                            </span>

                                            <span>
                                                Bloquear
                                            </span>

                                        </a>

                                    </li>


                                    {/* Sair */}

                                    <li>
                                    <button
                                        type="button"
                                        className="profile-menu-button"
                                        onClick={handleLogout}
                                    >
                                        <span className="material-symbols-rounded">
                                            logout
                                        </span>

                                        <span>
                                            Sair
                                        </span>
                                    </button>
                                </li>

                                </ul>

                            )}

                        </div>

                    </li>

                </ul>

            </div>

        </nav>
    );
}