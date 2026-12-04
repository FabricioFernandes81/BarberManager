import { useEffect } from "react";

import { useDispatch } from "react-redux";

import { RestoreSession } from "../action/action.Authentication";


export const AuthProvider = ({ children }) => {

    const dispatch = useDispatch();

    useEffect(() => {

        dispatch(RestoreSession());

    }, [dispatch]);

    return children;
};