import './App.css';
import { Routes, Route, useLocation, Navigate } from 'react-router-dom';
import FormLogin from './views/Authentications/FormLogin';
import { Layout } from './views/Layout';
import { Home } from './views/Dashboard/Home';
import ForgotPassword from './views/Authentications/forgotpassword';
import { useSelector } from 'react-redux';
import { BarbeariasPage } from "./views/Barbearias/BarbeariasPage";
import { BarbeariaDetalhesPage } from "./views/Barbearias/BarbeariaDetalhesPage";
import ProtectedPermission from "./components/ProtectedPermission";
import AccessDenied from "./views/AccessDenied";
import { PlanosPage } from "./views/Planos/PlanosPage";
import { AssinaturasPage } from "./views/Assinaturas/AssinaturasPage";
import { FaturasPage } from "./views/Faturas/FaturasPage";
import { FaturaDetalhesPage } from "./views/Faturas/FaturaDetalhesPage";
import { FaturasGlobaisPage } from "./views/Faturas/FaturasGlobaisPage";
import { PlanoFormularioPage } from "./views/Planos/PlanoFormularioPage";
import { UsuariosSaasPage } from "./views/Usuarios/UsuariosSaasPage";
import { AdministradoresBarbeariasPage } from "./views/AdministradoresBarbearias/AdministradoresBarbeariasPage";
import { RolesSaasPage } from "./views/Roles/RolesSaasPage";
import { RoleSaasFormularioPage } from "./views/Roles/RoleSaasFormularioPage";
import { UsuarioSaasFormularioPage } from "./views/Usuarios/UsuarioSaasFormularioPage.js";

function ProtectedRoute({
    isAuthenticated,
    sessionInitialized,
    children
}) {

    const location = useLocation();

    // Aguarda a restauração da sessão.
    if (!sessionInitialized) {
        return (
            <div className="auth-loading">
                Verificando autenticação...
            </div>
        );
    }

    // Só redireciona depois da verificação.
    if (!isAuthenticated) {

        return (
            <Navigate
                to="/login"
                state={{ from: location }}
                replace
            />
        );
    }

    return children;
}

function AppRoutes({
    isAuthenticated,
    sessionInitialized
}) {

    return (
        <Routes>

            <Route
                path="/login"
                element={<FormLogin />}
            />

            <Route
                path="/forgot-password"
                element={<ForgotPassword />}
            />
            <Route
                path="/acesso-negado"
                element={
                    <ProtectedRoute
                        isAuthenticated={isAuthenticated}
                        sessionInitialized={sessionInitialized}
                    >
                        <AccessDenied />
                    </ProtectedRoute>
                }
            />
            <Route element={<Layout />}>

                <Route
                    path="/dashboard"
                    element={
                        <ProtectedRoute
                            isAuthenticated={isAuthenticated}
                            sessionInitialized={sessionInitialized}
                        >
                            <Home />
                        </ProtectedRoute>
                    }
                />
                <Route
                    path="/barbearias"
                    element={
                        <ProtectedRoute
                            isAuthenticated={isAuthenticated}
                            sessionInitialized={sessionInitialized}
                        >
                            <BarbeariasPage />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/barbearias/:empresaId"
                    element={
                        <ProtectedRoute
                            isAuthenticated={isAuthenticated}
                            sessionInitialized={sessionInitialized}
                        >
                            <ProtectedPermission permission="empresa.detalhes">
                                <BarbeariaDetalhesPage />
                            </ProtectedPermission>
                        </ProtectedRoute>
                    }
                />
                <Route
                    path="/planos"
                    element={
                        <ProtectedRoute
                            isAuthenticated={isAuthenticated}
                            sessionInitialized={sessionInitialized}
                        >
                            <PlanosPage />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/planos/novo"
                    element={
                        <ProtectedRoute
                            isAuthenticated={isAuthenticated}
                            sessionInitialized={sessionInitialized}
                        >
                            <PlanoFormularioPage />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/planos/:planoId/editar"
                    element={
                        <ProtectedRoute
                            isAuthenticated={isAuthenticated}
                            sessionInitialized={sessionInitialized}
                        >
                            <PlanoFormularioPage />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/assinaturas"
                    element={
                        <ProtectedRoute
                            isAuthenticated={isAuthenticated}
                            sessionInitialized={sessionInitialized}
                        >
                            <AssinaturasPage />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/assinaturas/:assinaturaId/faturas"
                    element={
                        <ProtectedRoute
                            isAuthenticated={isAuthenticated}
                            sessionInitialized={sessionInitialized}
                        >
                            <FaturasPage />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/faturas/:faturaId"
                    element={
                        <ProtectedRoute
                            isAuthenticated={isAuthenticated}
                            sessionInitialized={sessionInitialized}
                        >
                            <FaturaDetalhesPage />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/faturas"
                    element={
                        <ProtectedRoute
                            isAuthenticated={isAuthenticated}
                            sessionInitialized={sessionInitialized}
                        >
                            <FaturasGlobaisPage />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/operadores"
                    element={
                        <ProtectedRoute
                            isAuthenticated={isAuthenticated}
                            sessionInitialized={sessionInitialized}
                        >
                            <ProtectedPermission permission="usuario.visualizar">
                                <UsuariosSaasPage />
                            </ProtectedPermission>
                        </ProtectedRoute>
                    }
                />

                <Route
    path="/operadores/novo"
    element={
        <ProtectedRoute
            isAuthenticated={isAuthenticated}
            sessionInitialized={sessionInitialized}
        >
            <ProtectedPermission permission="usuario.criar">
                <UsuarioSaasFormularioPage />
            </ProtectedPermission>
        </ProtectedRoute>
    }
/>

<Route
    path="/operadores/:usuarioId/editar"
    element={
        <ProtectedRoute
            isAuthenticated={isAuthenticated}
            sessionInitialized={sessionInitialized}
        >
            <ProtectedPermission permission="usuario.editar">
                <UsuarioSaasFormularioPage />
            </ProtectedPermission>
        </ProtectedRoute>
    }
/>

                <Route
                    path="/administradores-barbearias"
                    element={
                        <ProtectedRoute
                            isAuthenticated={isAuthenticated}
                            sessionInitialized={sessionInitialized}
                        >
                            <ProtectedPermission permission="usuario.visualizar">
                                <AdministradoresBarbeariasPage />
                            </ProtectedPermission>
                        </ProtectedRoute>
                    }
                />

                <Route
    path="/roles"
    element={
        <ProtectedRoute
            isAuthenticated={isAuthenticated}
            sessionInitialized={sessionInitialized}
        >
            <ProtectedPermission permission="usuario.visualizar">
                <RolesSaasPage />
            </ProtectedPermission>
        </ProtectedRoute>
    }
/>

<Route
    path="/roles/novo"
    element={
        <ProtectedRoute
            isAuthenticated={isAuthenticated}
            sessionInitialized={sessionInitialized}
        >
            <ProtectedPermission permission="usuario.visualizar">
                <RoleSaasFormularioPage />
            </ProtectedPermission>
        </ProtectedRoute>
    }
/>

<Route
    path="/roles/:roleId/editar"
    element={
        <ProtectedRoute
            isAuthenticated={isAuthenticated}
            sessionInitialized={sessionInitialized}
        >
            <ProtectedPermission permission="usuario.visualizar">
                <RoleSaasFormularioPage />
            </ProtectedPermission>
        </ProtectedRoute>
    }
/>
            </Route>

            <Route
                path="/"
                element={<Navigate to="/dashboard" replace />}
            />

            <Route
                path="*"
                element={<Navigate to="/login" replace />}
            />

        </Routes>
    );
}

function App() {

    const {
        isAuthenticated,
        sessionInitialized
    } = useSelector(
        (state) => state.Authentication
    );

    return (
        <div className="App">

            <AppRoutes
                isAuthenticated={isAuthenticated}
                sessionInitialized={sessionInitialized}
            />

        </div>
    );
}

export default App;