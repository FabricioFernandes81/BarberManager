
import { PermissionService } from "./PermissionService";

export const MenuPermissionService = {
    filterMenuItems(items, permissoes, roles) {
        if (!Array.isArray(items)) return [];

        return items
            .filter(item => item.enabled !== false)
            .filter(item => {
                if (item.permission &&
                    !PermissionService.hasPermission(
                        permissoes,
                        item.permission
                    )) {
                    return false;
                }

                if (item.permissions &&
                    !PermissionService.hasAnyPermission(
                        permissoes,
                        item.permissions
                    )) {
                    return false;
                }

                if (item.roles &&
                    !PermissionService.hasAnyRole(
                        roles,
                        item.roles
                    )) {
                    return false;
                }

                return true;
            })
            .map(item => {
                if (!item.children) return item;

                return {
                    ...item,
                    children: this.filterMenuItems(
                        item.children,
                        permissoes,
                        roles
                    )
                };
            })
            .filter(item => {
                if (item.children) {
                    return item.children.length > 0;
                }

                return true;
            });
    }
};
