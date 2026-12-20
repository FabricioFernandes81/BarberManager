
import { useEffect } from "react";
import { useDispatch, useSelector } from "react-redux";

import {
    obterSessao,
    limparSessao
} from "../services/auth/SessionStorage";

import {
    restaurarSessoes,
    authLogout
} from "../store/auth/authActions";

function AuthSessionInitializer({ children }) {
    const dispatch = useDispatch();

    const auth = useSelector(state => state.auth);

    // Restaura as sessões persistidas ao iniciar a aplicação.
    useEffect(() => {
        const adminSessao = obterSessao("admin");
        const clienteSessao = obterSessao("cliente");

        dispatch(
            restaurarSessoes(adminSessao, clienteSessao)
        );
    }, [dispatch]);

    // Monitora a expiração das sessões autenticadas.
    useEffect(() => {
        if (!auth.initialized) {
            return;
        }

        const timers = [];

        function encerrarSessao(tipo) {
            limparSessao(tipo);
            dispatch(authLogout(tipo));
        }

        function verificarExpiracoes() {
            const sessoes = [
                { tipo: "admin", sessao: auth.admin },
                { tipo: "cliente", sessao: auth.cliente }
            ];

            sessoes.forEach(({ tipo, sessao }) => {
                if (!sessao.isAuthenticated) {
                    return;
                }

                const expiracao = Date.parse(sessao.expiraEm);

                if (
                    !Number.isFinite(expiracao) ||
                    expiracao <= Date.now()
                ) {
                    encerrarSessao(tipo);
                }
            });
        }

        const sessoes = [
            { tipo: "admin", sessao: auth.admin },
            { tipo: "cliente", sessao: auth.cliente }
        ];

        sessoes.forEach(({ tipo, sessao }) => {
            if (!sessao.isAuthenticated) {
                return;
            }

            const expiracao = Date.parse(sessao.expiraEm);

            if (
                !Number.isFinite(expiracao) ||
                expiracao <= Date.now()
            ) {
                encerrarSessao(tipo);
                return;
            }

            const tempoRestante = expiracao - Date.now();

            const timer = setTimeout(() => {
                encerrarSessao(tipo);
            }, tempoRestante);

            timers.push(timer);
        });

        // Revalida quando o usuário retorna à aplicação.
        window.addEventListener("focus", verificarExpiracoes);
        document.addEventListener(
            "visibilitychange",
            verificarExpiracoes
        );

        return () => {
            timers.forEach(timer => clearTimeout(timer));

            window.removeEventListener(
                "focus",
                verificarExpiracoes
            );

            document.removeEventListener(
                "visibilitychange",
                verificarExpiracoes
            );
        };
    }, [
        dispatch,
        auth.initialized,
        auth.admin.isAuthenticated,
        auth.admin.expiraEm,
        auth.cliente.isAuthenticated,
        auth.cliente.expiraEm
    ]);

    return children;
}

export default AuthSessionInitializer;
