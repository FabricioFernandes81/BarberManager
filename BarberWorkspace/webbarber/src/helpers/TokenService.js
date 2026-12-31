import { jwtDecode } from "jwt-decode";

const ACCESS_TOKEN_KEY = "accessToken";

export const TokenService = {
    save(token, rememberMe = false) {
        this.remove();

        const storage = rememberMe
            ? localStorage
            : sessionStorage;

        storage.setItem(ACCESS_TOKEN_KEY, token);
    },

    load() {
        return (
            localStorage.getItem(ACCESS_TOKEN_KEY) ||
            sessionStorage.getItem(ACCESS_TOKEN_KEY)
        );
    },

    remove() {
        localStorage.removeItem(ACCESS_TOKEN_KEY);
        sessionStorage.removeItem(ACCESS_TOKEN_KEY);
    },

    decode(token) {
        if (!token) return null;

        try {
            return jwtDecode(token);
        } catch {
            return null;
        }
    },

    isExpired(token = null) {
        token ??= this.load();

        const jwt = this.decode(token);

        if (!jwt?.exp) return true;

        return Date.now() >= jwt.exp * 1000;
    },

    isAuthenticated() {
        const token = this.load();

        return !!token && !this.isExpired(token);
    },

    getClaims(token = null) {
        token ??= this.load();

        return this.decode(token);
    },

    getExpiration(token = null) {
        token ??= this.load();

        const jwt = this.decode(token);

        if (!jwt?.exp) return null;

        return new Date(jwt.exp * 1000).toISOString();
    }
};