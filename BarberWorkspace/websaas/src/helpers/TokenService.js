import { jwtDecode } from "jwt-decode";


const ACCESS_TOKEN_KEY = "accessToken";
const REFRESH_TOKEN_KEY = "refreshToken";

const CLAIMS = {

    NameIdentifier:
        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier",

    Name:
        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name",

    Email:
        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress",

    Role:
        "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
};

export const TokenService = {

    save(token) {
        localStorage.setItem(
            ACCESS_TOKEN_KEY,
            token
        );
    },

    load() {
        return localStorage.getItem(
            ACCESS_TOKEN_KEY
        );
    },

    saveRefreshToken(token) {
        localStorage.setItem(
            REFRESH_TOKEN_KEY,
            token
        );
    },

    loadRefreshToken() {
        return localStorage.getItem(
            REFRESH_TOKEN_KEY
        );
    },

    remove() {

        localStorage.removeItem(
            ACCESS_TOKEN_KEY
        );

        localStorage.removeItem(
            REFRESH_TOKEN_KEY
        );
    },

    decode(token) {

        if (!token)
            return null;

        try {

            return jwtDecode(token);

        } catch (error) {

            console.error(
                "Erro ao decodificar JWT:",
                error
            );

            return null;
        }
    },

    isAuthenticated() {

        const token = this.load();

        return !!token && !this.isExpired(token);
    },

    isExpired(token = null) {

        token ??= this.load();

        if (!token)
            return true;

        const jwt = this.decode(token);

        if (!jwt?.exp)
            return true;

        return Date.now() >= jwt.exp * 1000;
    },

    getUser(token = null) {

        token ??= this.load();

        if (!token)
            return null;

        const jwt = this.decode(token);

        if (!jwt)
            return null;

        return {

            id:
                jwt[CLAIMS.NameIdentifier]
                ?? jwt.usuarioId,

            nome:
                jwt[CLAIMS.Name]
                ?? jwt.nome,

            email:
                jwt[CLAIMS.Email]
                ?? jwt.email,

            tipoUsuario:
                jwt.tipoUsuario
        };
    },

    getEmail(token = null) {

        token ??= this.load();

        if (!token)
            return null;

        const jwt = this.decode(token);

        if (!jwt)
            return null;

        return (
            jwt[CLAIMS.Email]
            ?? jwt.email
            ?? null
        );
    },

    getRoles(token = null) {

        token ??= this.load();

        if (!token)
            return [];

        const jwt = this.decode(token);

        if (!jwt)
            return [];

        const roles = jwt[CLAIMS.Role];

        return Array.isArray(roles)
            ? roles
            : roles
                ? [roles]
                : [];
    },

    getPermissions(token = null) {

        token ??= this.load();

        if (!token)
            return [];

        const jwt = this.decode(token);

        if (!jwt)
            return [];

        const permissions = jwt.permissao;

        return Array.isArray(permissions)
            ? permissions
            : permissions
                ? [permissions]
                : [];
    },

    getClaims(token = null) {

        token ??= this.load();

        if (!token)
            return null;

        return this.decode(token);
    },

    getExpiration(token = null) {

        token ??= this.load();

        if (!token)
            return null;

        const jwt = this.decode(token);

        if (!jwt?.exp)
            return null;

        return new Date(
            jwt.exp * 1000
        ).toISOString();
    }
};