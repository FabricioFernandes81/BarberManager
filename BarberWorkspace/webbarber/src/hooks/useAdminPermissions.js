
import { useSelector } from "react-redux";
import { PermissionService } from "../helpers/PermissionService";

export function useAdminPermissions() {
    const {
        initialized,
        admin
    } = useSelector(state => state.auth);

    const permissoes = admin?.permissoes || [];
    const roles = admin?.roles || [];

    return {
        initialized,
        isAuthenticated: Boolean(admin?.isAuthenticated),

        permissoes,
        roles,

        usuarioId: admin?.usuarioId || null,
        empresaId: admin?.empresaId || null,
        profissionalId: admin?.profissionalId || null,
        tipoUsuario: admin?.tipoUsuario || null,

        hasPermission: permissao =>
            PermissionService.hasPermission(
                permissoes,
                permissao
            ),

        hasAnyPermission: permissoesRequeridas =>
            PermissionService.hasAnyPermission(
                permissoes,
                permissoesRequeridas
            ),

        hasAllPermissions: permissoesRequeridas =>
            PermissionService.hasAllPermissions(
                permissoes,
                permissoesRequeridas
            ),

        hasRole: role =>
            PermissionService.hasRole(roles, role),

        hasAnyRole: rolesRequeridas =>
            PermissionService.hasAnyRole(
                roles,
                rolesRequeridas
            )
    };
}
