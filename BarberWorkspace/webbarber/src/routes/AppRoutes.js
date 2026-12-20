
import { Route, Routes } from "react-router-dom";

import PublicLayout from "../layouts/PublicLayout/index";
import ClientLayout from "../layouts/ClientLayout";
import AdminLayout from "../layouts/AdminLayout";

import RoutePlaceholder from "../components/common/RoutePlaceholder";
import AdminLoginPage from "../pages/auth/AdminLoginPage";
import ClienteLoginPage from "../pages/auth/ClienteLoginPage";



function AppRoutes() {
    return (
        <Routes>

            {/* Experiência pública */}
            <Route element={<PublicLayout />}>
                <Route
                    path="/"
                    element={
                        <RoutePlaceholder
                            title="BarberManager"
                            description="Página inicial pública."
                        />
                    }
                />

                <Route
                    path="/b/:slug"
                    element={
                        <RoutePlaceholder
                            title="Página da barbearia"
                            description="Informações públicas da barbearia."
                        />
                    }
                />

                <Route
                    path="/b/:slug/agendar"
                    element={
                        <RoutePlaceholder
                            title="Agendamento online"
                            description="Fluxo público de agendamento."
                        />
                    }
                />
            </Route>

            {/* Autenticação do cliente */}
            <Route
                    path="/cliente/login"
                    element={<ClienteLoginPage />}
                />

            {/* Área do cliente */}
            <Route element={<ClientLayout />}>
                <Route
                    path="/cliente"
                    element={
                        <RoutePlaceholder
                            title="Área do cliente"
                            description="Página inicial do cliente."
                        />
                    }
                />

                <Route
                    path="/cliente/agendamentos"
                    element={
                        <RoutePlaceholder
                            title="Meus agendamentos"
                            description="Consulta dos agendamentos do cliente."
                        />
                    }
                />
            </Route>

            {/* Autenticação administrativa */}
            <Route
                        path="/admin/login"
                        element={<AdminLoginPage />}
                    />

            {/* Painel administrativo */}
            <Route element={<AdminLayout />}>
                <Route
                    path="/admin"
                    element={
                        <RoutePlaceholder
                            title="Dashboard"
                            description="Visão geral da barbearia."
                        />
                    }
                />

                <Route
                    path="/admin/agenda"
                    element={
                        <RoutePlaceholder
                            title="Agenda"
                            description="Gestão dos agendamentos."
                        />
                    }
                />

                <Route
                    path="/admin/clientes"
                    element={
                        <RoutePlaceholder
                            title="Clientes"
                            description="Gestão dos clientes da barbearia."
                        />
                    }
                />
            </Route>

            {/* Rota não encontrada */}
            <Route
                path="*"
                element={
                    <RoutePlaceholder
                        title="Página não encontrada"
                        description="A rota solicitada não existe."
                    />
                }
            />

        </Routes>
    );
}

export default AppRoutes;
