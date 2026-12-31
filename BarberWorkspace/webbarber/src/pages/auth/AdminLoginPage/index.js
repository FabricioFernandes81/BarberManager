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

    const [empresasDisponiveis, setEmpresasDisponiveis] = useState([]);
    const [empresaSelecionada, setEmpresaSelecionada] = useState("");

    const [aguardandoSelecao, setAguardandoSelecao] = useState(false);
    const [carregando, setCarregando] = useState(false);
    const [erro, setErro] = useState("");

    async function executarLogin(empresaId = null) {
        setErro("");
        setCarregando(true);

        try {
            const resultado = await AdminAuthService.login(
                email,
                senha,
                empresaId
            );

            if (resultado.requerSelecaoEmpresa) {
                setEmpresasDisponiveis(
                    resultado.empresasDisponiveis || []
                );

                setAguardandoSelecao(true);
                setEmpresaSelecionada("");

                return;
            }

            if (!resultado.sucesso || !resultado.accessToken) {
                setErro(
                    resultado.mensagem ||
                    "Não foi possível realizar o login."
                );

                return;
            }

            dispatch(
                    authLoginSuccess(
                        "admin",
                        resultado.expiraEm,
                        resultado.accessToken
                    )
                );

            // Limpa as credenciais temporárias.
            setEmail("");
            setSenha("");
            setEmpresaSelecionada("");
            setEmpresasDisponiveis([]);
            setAguardandoSelecao(false);

            navigate("/admin", { replace: true });

        } catch (error) {
            setErro(
                error.message || "Erro ao realizar login."
            );
        } finally {
            setCarregando(false);
        }
    }

    function handleSubmit(event) {
        event.preventDefault();
        executarLogin();
    }

    function handleConfirmarEmpresa(event) {
        event.preventDefault();

        if (!empresaSelecionada) {
            setErro("Selecione uma barbearia para continuar.");
            return;
        }

        executarLogin(empresaSelecionada);
    }

    function cancelarSelecao() {
        // Descarta as credenciais mantidas somente em memória.
        setEmail("");
        setSenha("");

        setEmpresaSelecionada("");
        setEmpresasDisponiveis([]);

        setAguardandoSelecao(false);
        setErro("");
    }

    return (
        <main className="login-page">
            <section className="login-card">

                <h1>BarberManager</h1>

                {!aguardandoSelecao ? (
                    <>
                        <h2>Acesso administrativo</h2>

                        <p>
                            Entre para gerenciar sua barbearia.
                        </p>

                        <form onSubmit={handleSubmit}>
                            <label htmlFor="admin-email">
                                E-mail
                            </label>

                            <input
                                id="admin-email"
                                type="email"
                                value={email}
                                onChange={(event) =>
                                    setEmail(event.target.value)
                                }
                                autoComplete="username"
                                required
                                disabled={carregando}
                            />

                            <label htmlFor="admin-senha">
                                Senha
                            </label>

                            <input
                                id="admin-senha"
                                type="password"
                                value={senha}
                                onChange={(event) =>
                                    setSenha(event.target.value)
                                }
                                autoComplete="current-password"
                                required
                                disabled={carregando}
                            />

                            {erro && (
                                <div className="login-message login-error">
                                    {erro}
                                </div>
                            )}

                            <button
                                type="submit"
                                disabled={carregando}
                            >
                                {carregando
                                    ? "Entrando..."
                                    : "Entrar"}
                            </button>
                        </form>
                    </>
                ) : (
                    <>
                        <h2>Selecione sua barbearia</h2>

                        <p>
                            Sua conta possui acesso a mais de uma
                            barbearia. Escolha onde deseja trabalhar.
                        </p>

                        <form onSubmit={handleConfirmarEmpresa}>
                            <div className="empresa-lista">
                                {empresasDisponiveis.map((empresa) => (
                                    <button
                                        key={empresa.empresaId}
                                        type="button"
                                        className={`empresa-opcao ${
                                            empresaSelecionada === empresa.empresaId
                                                ? "empresa-opcao-selecionada"
                                                : ""
                                        }`}
                                        onClick={() =>
                                            setEmpresaSelecionada(
                                                empresa.empresaId
                                            )
                                        }
                                        disabled={carregando}
                                        aria-pressed={
                                            empresaSelecionada === empresa.empresaId
                                        }
                                    >
                                        {empresa.logoUrl ? (
                                            <img
                                                src={empresa.logoUrl}
                                                alt=""
                                                className="empresa-logo"
                                            />
                                        ) : (
                                            <div className="empresa-logo empresa-logo-placeholder">
                                                {empresa.nomeFantasia
                                                    ?.charAt(0)
                                                    .toUpperCase()}
                                            </div>
                                        )}

                                        <span className="empresa-dados">
                                            <strong>
                                                {empresa.nomeFantasia}
                                            </strong>

                                            <small>
                                                {empresa.slug}
                                            </small>
                                        </span>

                                        <span className="empresa-radio">
                                            {empresaSelecionada === empresa.empresaId
                                                ? "✓"
                                                : ""}
                                        </span>
                                    </button>
                                ))}
                            </div>

                            {erro && (
                                <div className="login-message login-error">
                                    {erro}
                                </div>
                            )}

                            <button
                                type="submit"
                                disabled={
                                    carregando ||
                                    !empresaSelecionada
                                }
                            >
                                {carregando
                                    ? "Confirmando..."
                                    : "Continuar"}
                            </button>

                            <button
                                type="button"
                                className="login-button-secondary"
                                onClick={cancelarSelecao}
                                disabled={carregando}
                            >
                                Voltar ao login
                            </button>
                        </form>
                    </>
                )}

                {!aguardandoSelecao && (
                    <Link to="/">Voltar para o início</Link>
                )}

            </section>
        </main>
    );
}

export default AdminLoginPage;