
import { Route, Routes } from "react-router-dom";

import PublicLayout from "../layouts/PublicLayout/index";
import ClientLayout from "../layouts/ClientLayout";
import AdminLayout from "../layouts/AdminLayout";

import RoutePlaceholder from "../components/common/RoutePlaceholder";
import AdminLoginPage from "../pages/auth/AdminLoginPage";
import ClienteLoginPage from "../pages/auth/ClienteLoginPage";
import ProtectedRoute from "../components/common/ProtectedRoute";
import BarbeariaPage from "../pages/public/BarbeariaPublicaPage";
import AgendamentoCheckoutPage
    from "../pages/public/AgendamentoCheckoutPage";
import WhatsAppPage from "../pages/admin/WhatsAppPage";
import DashboardPage from "../pages/admin/Dashboard";
import AgendaPage from "../pages/admin/Agenda";
import DetalhesAgendamentoPage
    from "../pages/admin/Agenda/Detalhes";
import NovoAgendamentoPage
    from "../pages/admin/Agenda/NovoAgendamento";
import ProfissionaisPage from "../pages/admin/Profissionais";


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
                        element={<BarbeariaPage />}
                    />

                <Route
                        path="/b/:slug/agendar"
                        element={<AgendamentoCheckoutPage />}
                    />
            </Route>

            {/* Autenticação do cliente */}
            <Route
                    path="/cliente/login"
                    element={<ClienteLoginPage />}
                />

            {/* Área do cliente */}
            <Route element={
    <ProtectedRoute
        tipo="cliente"
        redirectTo="/cliente/login"
    />
}>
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
</Route>

            {/* Autenticação administrativa */}
            <Route
                        path="/admin/login"
                        element={<AdminLoginPage />}
                    />

            {/* Painel administrativo */}
          <Route element={
    <ProtectedRoute
        tipo="admin"
        redirectTo="/admin/login"
    />
}>
    <Route element={<AdminLayout />}>
        <Route
    path="/admin"
    element={<DashboardPage />}
/>

        <Route
    path="/admin/agenda"
    element={<AgendaPage />}
/>

<Route
    path="/admin/agenda/:id"
    element={<DetalhesAgendamentoPage />}
/>

<Route
    path="/admin/agenda/novo"
    element={<NovoAgendamentoPage />}
/>

<Route
    path="/admin/profissionais"
    element={<ProfissionaisPage />}
/>
 {/* Demais rotas administrativas */}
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
