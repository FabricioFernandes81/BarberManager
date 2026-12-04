


const ForgotPassword = () => 
    {


        return (
             <main className="login-page">
                <section className="login-container">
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
            <div className="form-group">

                            <label htmlFor="email">
                             <h2>Esqueceu sua senha?</h2>
                              <p>Digite seu e-mail para receber instruções de redefinição de senha.</p>
                            </label>               
                <form>
                    <input type="email" placeholder="Digite seu e-mail" required />
                    <button   className="login-button" type="submit">Enviar</button>
                </form>
            </div>
            </section>
            </main>
        );

    }

export default ForgotPassword;