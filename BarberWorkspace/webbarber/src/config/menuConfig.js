
export const menuConfig = [
    {
        id: "dashboard",
        label: "Dashboard",
        path: "/admin",
        icon: "dashboard"
    },
    {
        id: "cadastros",
        label: "Cadastros",
        path: "/admin",
        icon: "folder_open",
        children: [
            {
                id: "clientes",
                label: "Clientes",
                path: "/admin/clientes",
                icon: "groups",
                permission: "cliente.visualizar"
            }
        ]
    }
];