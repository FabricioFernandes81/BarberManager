import { PermissionService } from "./PermissionService";

export const MenuPermissionService = {

    filterMenuItems(items, permissions) {

        return items
            .filter(item => item.enabled !== false)
            .filter(item => {
                if (item.permission) {
                    return PermissionService.hasPermission(
                        permissions,
                        item.permission
                    );
                }

                return true;
            })
            .map(item => {

                if (!item.children) {
                    return item;
                }

                return {
                    ...item,
                    children: this.filterMenuItems(
                        item.children,
                        permissions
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