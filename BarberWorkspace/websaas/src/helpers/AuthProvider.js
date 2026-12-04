import { useEffect } from "react";
import { useDispatch, useSelector } from "react-redux";

import {
    RestoreSession,
    Logout
} from "../action/action.Authentication";

import { TokenService } from "./TokenService";

export const AuthProvider = ({ children }) => {

    const dispatch = useDispatch();

    const { isAuthenticated, expires } = useSelector(
        (state) => state.Authentication
    );

    // Restaura a sessão ao iniciar a aplicação.
    useEffect(() => {

        dispatch(RestoreSession());

    }, [dispatch]);

    // Monitora a expiração do JWT.
    useEffect(() => {

        if (!isAuthenticated) {
            return;
        }

        const validateSession = () => {

            if (TokenService.isExpired()) {

                dispatch(Logout());

            }
        };

        validateSession();

        const intervalId = window.setInterval(
            validateSession,
            30000
        );

        window.addEventListener(
            "focus",
            validateSession
        );

        document.addEventListener(
            "visibilitychange",
            validateSession
        );

        return () => {

            window.clearInterval(intervalId);

            window.removeEventListener(
                "focus",
                validateSession
            );

            document.removeEventListener(
                "visibilitychange",
                validateSession
            );
        };

    }, [dispatch, isAuthenticated, expires]);

    // Recebe notificações de respostas HTTP 401.
    useEffect(() => {

        const handleUnauthorized = () => {

            dispatch(Logout());

        };

        window.addEventListener(
            "auth:unauthorized",
            handleUnauthorized
        );

        return () => {

            window.removeEventListener(
                "auth:unauthorized",
                handleUnauthorized
            );
        };

    }, [dispatch]);

    return children;
};