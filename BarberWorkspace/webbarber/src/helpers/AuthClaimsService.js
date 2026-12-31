import { jwtDecode } from "jwt-decode";

const CLAIMS = {
    usuarioId: [
        "usuarioId",
        "sub",
        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
    ],

    email: [
        "email",
        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"
    ],

    tipoUsuario: [
        "tipoUsuario"
    ],

    empresaId: [
        "EmpresaId",
        "empresaId"
    ],

    profissionalId: [
        "ProfissionalId",
        "profissionalId"
    ],

    roles: [
        "role",
        "roles",
        "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
    ],

    permissoes: [
        "permissao",
        "permissoes"
    ]
};

function obterClaim(payload, nomes) {
    const entradas = Object.entries(payload);

    for (const nome of nomes) {
        const entrada = entradas.find(
            ([chave]) =>
                chave.toLowerCase() === nome.toLowerCase()
        );

        if (entrada) {
            return entrada[1];
        }
    }

    return null;
}

function normalizarLista(valor) {
    if (!valor) {
        return [];
    }

    const valores = Array.isArray(valor)
        ? valor
        : [valor];

    return [
        ...new Set(
            valores
                .filter(Boolean)
                .map(item => String(item).trim())
                .filter(Boolean)
        )
    ];
}

export function decodificarAccessToken(token) {
    if (!token) {
        return null;
    }

    try {
        const payload = jwtDecode(token);

        if (!payload?.exp) {
            return null;
        }

        return {
            usuarioId: obterClaim(
                payload,
                CLAIMS.usuarioId
            ),

            email: obterClaim(
                payload,
                CLAIMS.email
            ),

            tipoUsuario: obterClaim(
                payload,
                CLAIMS.tipoUsuario
            ),

            empresaId: obterClaim(
                payload,
                CLAIMS.empresaId
            ),

            profissionalId: obterClaim(
                payload,
                CLAIMS.profissionalId
            ),

            roles: normalizarLista(
                obterClaim(payload, CLAIMS.roles)
            ),

            permissoes: normalizarLista(
                obterClaim(payload, CLAIMS.permissoes)
            )
        };

    } catch {
        return null;
    }
}