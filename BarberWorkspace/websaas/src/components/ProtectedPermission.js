import { Navigate } from "react-router-dom";
import { usePermissions } from "../hooks/usePermissions";

function ProtectedPermission({
    permission,
    anyPermissions = [],
    allPermissions = [],
    children
}) {
    const {
        hasPermission,
        hasAnyPermission,
        hasAllPermissions
    } = usePermissions();

    // Exige pelo menos uma regra de autorização.
    const hasRequirement =
        Boolean(permission) ||
        anyPermissions.length > 0 ||
        allPermissions.length > 0;

    if (!hasRequirement) {
        return <Navigate to="/acesso-negado" replace />;
    }

    const authorized =
        (!permission || hasPermission(permission)) &&
        (
            anyPermissions.length === 0 ||
            hasAnyPermission(anyPermissions)
        ) &&
        (
            allPermissions.length === 0 ||
            hasAllPermissions(allPermissions)
        );

    if (!authorized) {
        return <Navigate to="/acesso-negado" replace />;
    }

    return children;
}

export default ProtectedPermission;