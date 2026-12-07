import { useSelector } from "react-redux";
import { PermissionService } from "../helpers/PermissionService";

export function usePermissions() {
    const {
        permissions = [],
        roles = []
    } = useSelector(state => state.Authentication || {});

    return {
        permissions,
        roles,

        hasPermission: (permission) =>
            PermissionService.hasPermission(
                permissions,
                permission
            ),

        hasAnyPermission: (requiredPermissions) =>
            PermissionService.hasAnyPermission(
                permissions,
                requiredPermissions
            ),

        hasAllPermissions: (requiredPermissions) =>
            PermissionService.hasAllPermissions(
                permissions,
                requiredPermissions
            ),

        hasRole: (role) =>
            PermissionService.hasRole(
                roles,
                role
            ),

        hasAnyRole: (requiredRoles) =>
            PermissionService.hasAnyRole(
                roles,
                requiredRoles
            )
    };
}