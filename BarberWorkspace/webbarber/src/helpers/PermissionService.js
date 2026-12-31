
function normalizarLista(valores) {
    if (!valores) return [];

    const lista = Array.isArray(valores)
        ? valores
        : [valores];

    return [
        ...new Set(
            lista
                .filter(Boolean)
                .map(valor => String(valor).trim().toLowerCase())
                .filter(Boolean)
        )
    ];
}

export const PermissionService = {
    hasPermission(permissoes, permissaoRequerida) {
        if (!permissaoRequerida) return false;

        const concedidas = normalizarLista(permissoes);
        const requerida = String(permissaoRequerida)
            .trim()
            .toLowerCase();

        return concedidas.includes(requerida);
    },

    hasAnyPermission(permissoes, permissoesRequeridas) {
        const concedidas = normalizarLista(permissoes);
        const requeridas = normalizarLista(permissoesRequeridas);

        return requeridas.some(permissao =>
            concedidas.includes(permissao)
        );
    },

    hasAllPermissions(permissoes, permissoesRequeridas) {
        const concedidas = normalizarLista(permissoes);
        const requeridas = normalizarLista(permissoesRequeridas);

        return requeridas.length > 0 &&
            requeridas.every(permissao =>
                concedidas.includes(permissao)
            );
    },

    hasRole(roles, roleRequerida) {
        if (!roleRequerida) return false;

        const concedidas = normalizarLista(roles);
        const requerida = String(roleRequerida)
            .trim()
            .toLowerCase();

        return concedidas.includes(requerida);
    },

    hasAnyRole(roles, rolesRequeridas) {
        const concedidas = normalizarLista(roles);
        const requeridas = normalizarLista(rolesRequeridas);

        return requeridas.some(role =>
            concedidas.includes(role)
        );
    }
};
