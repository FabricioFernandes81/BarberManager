import React, { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import "../../assets/css/login.css";
import { legacy_connect } from "react-redux";
import { UpdateLoginField,SubmitLogin } from "../../action/action.Authentication";


const Login = (props) => {
    const {dataFormLogin ={},loading,error,UpdateLoginField,SubmitLogin} = props;
    const navigate = useNavigate();

    const [showPassword, setShowPassword] = useState(false);
  
   

    const handleChange = (event) => {
        const { name, value, type, checked } = event.target;
        UpdateLoginField(name, type === "checkbox" ? checked : value);
     
    };

    const handleSubmit = async (event) => {
        event.preventDefault();

       // setError("");

        if (!dataFormLogin.email || !dataFormLogin.senha) {
            // setError("Informe o e-mail e a senha.");
            return;
        }
        
        try {
           await SubmitLogin(dataFormLogin);
        
        } catch (err) {
            console.error("Login error:", err);
        }
        
        
      /*  try {
          //  setLoading(true);

            await login(formData);

            console.log("Form_Login:", formData);

            // Temporário até ligarmos à API
            //navigate("/dashboard");

        } catch (err) {
            setError(
                err?.response?.data?.message ||
                "Não foi possível realizar o login."
            );
        } finally {
          //  setLoading(false);
        }*/

    };

    return (
        <main className="login-page">

            <section className="login-container">

                {/* =====================================================
                    LOGO
                ====================================================== */}
                <div className="login-brand">

                    <div className="login-brand-icon">
                        <span className="material-symbols-rounded">
                            content_cut
                        </span>
                    </div>

                    <div className="login-brand-name">
                        <span className="brand-white">
                            Barber
                        </span>

                        <span className="brand-green">
                            Shop
                        </span>
                    </div>

                </div>


                {/* =====================================================
                    CARD
                ====================================================== */}
                <div className="login-card">

                    <div className="login-header">

                        <h1>
                            Bem-vindo de volta
                        </h1>

                        <p>
                            Entre na sua conta administrativa
                        </p>

                    </div>


                    {/* =================================================
                        FORM
                    ================================================== */}
                    <form
                        className="login-form"
                        onSubmit={handleSubmit}
                    >

                        {/* E-MAIL */}
                        <div className="form-group">

                            <label htmlFor="email">
                                E-mail
                            </label>

                            <input
                                id="email"
                                name="email"
                                type="email"
                                autoComplete="email"
                                placeholder="nome@exemplo.com"
                                value={dataFormLogin.email}
                                onChange={handleChange}
                                disabled={loading}

                            />

                        </div>


                        {/* SENHA */}
                        <div className="form-group">

                            <div className="password-label">

                                <label htmlFor="password">
                                    Senha
                                </label>

                            </div>

                            <div className="password-input">

                                <input
                                    id="senha"
                                    name="senha"
                                    type={
                                        showPassword
                                            ? "text"
                                            : "password"
                                    }
                                    autoComplete="current-password"
                                    placeholder="Digite sua senha"
                                    value={dataFormLogin.senha}
                                    onChange={handleChange}
                                    disabled={loading}
                                />

                                <button
                                    type="button"
                                    className="password-toggle"
                                    onClick={() =>
                                        setShowPassword(!showPassword)
                                    }
                                    aria-label={
                                        showPassword
                                            ? "Ocultar senha"
                                            : "Mostrar senha"
                                    }
                                >
                                    <span className="material-symbols-rounded">
                                        {showPassword
                                            ? "visibility_off"
                                            : "visibility"}
                                    </span>
                                </button>

                            </div>

                        </div>


                        {/* =================================================
                            OPÇÕES
                        ================================================== */}
                        <div className="login-options">

                            <label className="remember-me">

                                <input
                                    type="checkbox"
                                    name="rememberMe"
                                    checked={dataFormLogin.rememberMe}
                                    onChange={handleChange}
                                />

                                <span className="custom-checkbox">
                                    <span className="material-symbols-rounded">
                                        check
                                    </span>
                                </span>

                                <span>
                                    Lembrar de mim
                                </span>

                            </label>


                            <Link
                                to="/forgot-password"
                                className="forgot-password"
                            >
                                Esqueci minha senha
                            </Link>

                        </div>


                        {/* =================================================
                            ERRO
                        ================================================== */}
                        {error && (
                            <div className="login-error">
                                {error}
                            </div>
                        )}


                        {/* =================================================
                            BOTÃO LOGIN
                        ================================================== */}
                        <button
                            type="submit"
                            className="login-button"
                            disabled={loading}
                        >
                            {loading ? (
                                <>
                                    <span className="login-spinner" />
                                    Entrando...
                                </>
                            ) : (
                                "Entrar"
                            )}
                        </button>

                    </form>


                    {/* =================================================
                        DIVISOR
                    ================================================== */}
                    <div className="login-divider">

                        <span></span>

                        <p>
                            ou continue com
                        </p>

                        <span></span>

                    </div>


                    {/* =================================================
                        LOGIN SOCIAL
                    ================================================== */}
                    <div className="social-login">

                        <button
                            type="button"
                            className="social-button"
                        >
                            <span className="google-icon">
                                G
                            </span>

                            <span>
                                Google
                            </span>
                        </button>


                        <button
                            type="button"
                            className="social-button"
                        >
                            <span className="github-icon">
                                <svg
                                    viewBox="0 0 24 24"
                                    aria-hidden="true"
                                >
                                    <path
                                        fill="currentColor"
                                        d="M12 .5C5.65.5.5 5.65.5 12c0 5.08 3.29 9.39 7.86 10.91.58.11.79-.25.79-.56v-2.17c-3.2.69-3.88-1.54-3.88-1.54-.53-1.33-1.28-1.68-1.28-1.68-1.04-.71.08-.7.08-.7 1.15.08 1.75 1.18 1.75 1.18 1.02 1.75 2.68 1.25 3.33.95.1-.74.4-1.25.73-1.54-2.56-.29-5.25-1.28-5.25-5.69 0-1.26.45-2.29 1.18-3.1-.12-.29-.51-1.47.11-3.06 0 0 .96-.31 3.15 1.18a10.95 10.95 0 0 1 5.74 0c2.19-1.49 3.15-1.18 3.15-1.18.62 1.59.23 2.77.11 3.06.74.81 1.18 1.84 1.18 3.1 0 4.42-2.7 5.4-5.27 5.68.41.35.78 1.04.78 2.1v3.11c0 .31.21.67.8.56A11.51 11.51 0 0 0 23.5 12C23.5 5.65 18.35.5 12 .5Z"
                                    />
                                </svg>
                            </span>

                            <span>
                                GitHub
                            </span>
                        </button>

                    </div>


                    {/* =================================================
                        CADASTRO
                    ================================================== */}
                    <div className="login-register">

                        <span>
                            Não possui uma conta?
                        </span>

                        <Link to="/register">
                            Criar conta
                        </Link>

                    </div>

                </div>

            </section>

        </main>
    );
};

const mapStateToProps = (state) => {
  return{ 
    loading: state.Authentication.loading,
    error: state.Authentication.error,
    dataFormLogin: state.Authentication.dataFormLogin, 
  }
}
const mapDispatchToProps = (dispatch) => ({
SubmitLogin:(payload) => dispatch(SubmitLogin(payload)),
UpdateLoginField:(field, value) => dispatch(UpdateLoginField(field, value)),

})

const FormLogin = legacy_connect(mapStateToProps, mapDispatchToProps)(Login);

export default FormLogin;