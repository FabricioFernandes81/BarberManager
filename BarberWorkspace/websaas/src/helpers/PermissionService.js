
const normalizeList = (values) => {
    if (!values) return [];

    const list = Array.isArray(values)
        ? values
        : [values];

    return list
        .filter(Boolean)
        .map(value => String(value).trim().toLowerCase());
};

export const PermissionService = {

    hasPermission(permissions, requiredPermission) {
        if (!requiredPermission) return false;

        const granted = normalizeList(permissions);
        const required = String(requiredPermission)
            .trim()
            .toLowerCase();

        return granted.includes(required);
    },

    hasAnyPermission(permissions, requiredPermissions) {
        const granted = normalizeList(permissions);
        const required = normalizeList(requiredPermissions);

        return required.some(permission =>
            granted.includes(permission)
        );
    },

    hasAllPermissions(permissions, requiredPermissions) {
        const granted = normalizeList(permissions);
        const required = normalizeList(requiredPermissions);

        return required.length > 0 &&
            required.every(permission =>
                granted.includes(permission)
            );
    },

    hasRole(roles, requiredRole) {
        if (!requiredRole) return false;

        const granted = normalizeList(roles);
        const required = String(requiredRole)
            .trim()
            .toLowerCase();

        return granted.includes(required);
    },

    hasAnyRole(roles, requiredRoles) {
        const granted = normalizeList(roles);
        const required = normalizeList(requiredRoles);

        return required.some(role =>
            granted.includes(role)
        );
    }
};
