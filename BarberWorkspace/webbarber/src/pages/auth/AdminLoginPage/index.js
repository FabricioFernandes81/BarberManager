
import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useDispatch } from "react-redux";
import { authLoginSuccess } from "../../../store/auth/authActions";

import AdminAuthService from "../../../services/auth/AdminAuthService";
import "../../styles/LoginPages.css";




function AdminLoginPage() {
    const navigate = useNavigate();
    const dispatch = useDispatch();
    const [email, setEmail] = useState("");
    const [senha, setSenha] = useState("");
    const [carregando, setCarregando] = useState(false);
    const [erro, setErro] = useState("");
    const [informacao, setInformacao] = useState("");

    async function handleSubmit(event) {
        event.preventDefault();

        setErro("");
        setInformacao("");
        setCarregando(true);

        try {
            const resultado = await AdminAuthService.login(email, senha);

            if (resultado.requerSelecaoEmpresa) {
                setInformacao(
                    "Sua conta possui mais de uma empresa vinculada. " +
                    "A seleção de empresa ainda precisa ser implementada."
                );
                return;
            }

            if (!resultado.sucesso || !resultado.accessToken) {
                setErro(resultado.mensagem || "Não foi possível realizar o login.");
                return;
            }

            dispatch(
                    authLoginSuccess("admin", resultado.expiraEm)
                );

                navigate("/admin", { replace: true });
        } catch (error) {
            setErro(error.message || "Erro ao realizar login.");
        } finally {
            setCarregando(false);
        }
    }

    return (
        <main className="login-page">
            <section className="login-card">
                <h1>BarberManager</h1>
                <h2>Acesso administrativo</h2>
                <p>Entre para gerenciar sua barbearia.</p>

                <form onSubmit={handleSubmit}>
                    <label htmlFor="admin-email">E-mail</label>
                    <input
                        id="admin-email"
                        type="email"
                        value={email}
                        onChange={(event) => setEmail(event.target.value)}
                        autoComplete="username"
                        required
                    />

                    <label htmlFor="admin-senha">Senha</label>
                    <input
                        id="admin-senha"
                        type="password"
                        value={senha}
                        onChange={(event) => setSenha(event.target.value)}
                        autoComplete="current-password"
                        required
                    />

                    {erro && (
                        <div className="login-message login-error">
                            {erro}
                        </div>
                    )}

                    {informacao && (
                        <div className="login-message login-info">
                            {informacao}
                        </div>
                    )}

                    <button type="submit" disabled={carregando}>
                        {carregando ? "Entrando..." : "Entrar"}
                    </button>
                </form>

                <Link to="/">Voltar para o início</Link>
            </section>
        </main>
    );
}

export default AdminLoginPage;
