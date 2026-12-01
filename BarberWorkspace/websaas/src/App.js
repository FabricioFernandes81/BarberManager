import './App.css';
import { Routes, Route, useLocation, Navigate } from 'react-router-dom';
import FormLogin from './views/Authentications/FormLogin';
import {Layout} from './views/Layout';
import {Home} from './views/Dashboard/Home';

function ProtectedRoute({ isAuthenticated, children }) {
  const location = useLocation();

  if (!isAuthenticated) {
    return <Navigate to="/login" state={{ from: location }} replace />;
  }

  return children;
}

function AppRoutes({ isAuthenticated }) {
  return (
    <Routes>
      <Route path="/login" element={<FormLogin />} />

      <Route element={<Layout />}>
      <Route
        path="/dashboard"
        element={
          <Home/>
          /*
          <ProtectedRoute isAuthenticated={isAuthenticated}>
            <div>Painel Principal</div>
          </ProtectedRoute>*/
        }
      />

        </Route>
      {/* Redireciona rota raiz e caminhos desconhecidos */}
      <Route path="/" element={<Navigate to="/dashboard" replace />} />
      <Route path="*" element={<Navigate to="/login" replace />} />
    </Routes>
    
  );
}

function App() {
  // Exemplo simples: verifica se existe token salvo no navegador
  const isAuthenticated = Boolean(localStorage.getItem('token'));

  return (
    <div className="App">
      <AppRoutes isAuthenticated={isAuthenticated} />
    </div>
  );
}

export default App;