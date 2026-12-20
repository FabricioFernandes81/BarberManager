
const SESSION_KEYS = {
    admin: "bm.admin.session",
    cliente: "bm.client.session"
};

function getStorage() {
    if (typeof window === "undefined") {
        return null;
    }

    return window.sessionStorage;
}

export function salvarSessao(tipo, accessToken, expiraEm) {
    const storage = getStorage();

    if (!storage) {
        throw new Error("Armazenamento de sessão indisponível.");
    }

    if (!accessToken || !expiraEm) {
        throw new Error("Token ou data de expiração não informados.");
    }

    const timestampExpiracao = Date.parse(expiraEm);

    if (
        !Number.isFinite(timestampExpiracao) ||
        timestampExpiracao <= Date.now()
    ) {
        throw new Error("Token inválido ou expirado.");
    }

    const chave = SESSION_KEYS[tipo];

    if (!chave) {
        throw new Error("Tipo de sessão inválido.");
    }

    storage.setItem(
        chave,
        JSON.stringify({
            accessToken,
            expiraEm
        })
    );
}

export function obterSessao(tipo) {
    const storage = getStorage();
    const chave = SESSION_KEYS[tipo];

    if (!storage || !chave) {
        return null;
    }

    const dados = storage.getItem(chave);

    if (!dados) {
        return null;
    }

    try {
        const sessao = JSON.parse(dados);
        const expiracao = Date.parse(sessao.expiraEm);

        if (
            !sessao.accessToken ||
            !Number.isFinite(expiracao) ||
            expiracao <= Date.now()
        ) {
            limparSessao(tipo);
            return null;
        }

        return sessao;
    } catch {
        limparSessao(tipo);
        return null;
    }
}

export function obterAccessToken(tipo) {
    return obterSessao(tipo)?.accessToken || null;
}

export function limparSessao(tipo) {
    const storage = getStorage();
    const chave = SESSION_KEYS[tipo];

    if (storage && chave) {
        storage.removeItem(chave);
    }
}
