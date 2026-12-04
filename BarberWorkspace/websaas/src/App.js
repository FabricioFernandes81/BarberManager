import './App.css';
import { Routes, Route, useLocation, Navigate } from 'react-router-dom';
import FormLogin from './views/Authentications/FormLogin';
import {Layout} from './views/Layout';
import {Home} from './views/Dashboard/Home';
import ForgotPassword from './views/Authentications/forgotpassword';
import {useSelector} from 'react-redux';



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
      <Route path="/forgot-password" element={<ForgotPassword/>} />
      <Route element={<Layout />}>
      <Route
        path="/dashboard"
        element={
          <ProtectedRoute isAuthenticated={isAuthenticated}>
            <Home/>
          </ProtectedRoute>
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
 
const isAuthenticated = useSelector(
    (state) =>
        state.Authentication.isAuthenticated
);

  return (
    <div className="App">
      <AppRoutes isAuthenticated={isAuthenticated} />
    </div>
  );
}

export default App;