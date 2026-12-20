
import { useEffect } from "react";
import { useDispatch } from "react-redux";

import { obterSessao } from "../services/auth/SessionStorage";
import { restaurarSessoes } from "../store/auth/authActions";

function AuthSessionInitializer({ children }) {
    const dispatch = useDispatch();

    useEffect(() => {
        const adminSessao = obterSessao("admin");
        const clienteSessao = obterSessao("cliente");

        dispatch(
            restaurarSessoes(adminSessao, clienteSessao)
        );
    }, [dispatch]);

    return children;
}

export default AuthSessionInitializer;
