
import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useDispatch } from "react-redux";
import { authLoginSuccess } from "../../../store/auth/authActions";
import ClienteAuthService from "../../../services/auth/ClienteAuthService";
import "../../styles/LoginPages.css";

function ClienteLoginPage() {
    const navigate = useNavigate();
const dispatch = useDispatch();
    const [email, setEmail] = useState("");
    const [senha, setSenha] = useState("");
    const [carregando, setCarregando] = useState(false);
    const [erro, setErro] = useState("");

    async function handleSubmit(event) {
        event.preventDefault();

        setErro("");
        setCarregando(true);

        try {
            const resultado = await ClienteAuthService.login(email, senha);

            if (!resultado.sucesso || !resultado.accessToken) {
    setErro(resultado.mensagem || "Não foi possível realizar o login.");
    return;
}

            dispatch(
                authLoginSuccess(
                    "cliente",
                    resultado.expiraEm,
                    resultado.accessToken
                )
            );

navigate("/cliente", { replace: true });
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
                <h2>Área do cliente</h2>
                <p>Acesse seus agendamentos.</p>

                <form onSubmit={handleSubmit}>
                    <label htmlFor="cliente-email">E-mail</label>
                    <input
                        id="cliente-email"
                        type="email"
                        value={email}
                        onChange={(event) => setEmail(event.target.value)}
                        autoComplete="username"
                        required
                    />

                    <label htmlFor="cliente-senha">Senha</label>
                    <input
                        id="cliente-senha"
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

                    <button type="submit" disabled={carregando}>
                        {carregando ? "Entrando..." : "Entrar"}
                    </button>
                </form>

                <Link to="/">Voltar para o início</Link>
            </section>
        </main>
    );
}

export default ClienteLoginPage;
