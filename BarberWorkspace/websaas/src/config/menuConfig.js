export const menuConfig = [
    {
        id: "dashboard",
        label: "Dashboard",
        path: "/dashboard",
        icon: "grid_view"
    },
    {
        id: "cadastros",
        label: "Cadastros",
        path: "/cadastros",
        icon: "add_ad",
        children: [
            {
                id: "empresa",
                label: "Empresa",
                path: "/barbearias",
                icon: "business",
                permission: "empresa.detalhes"
            },
            {
                id: "filial",
                label: "Filial",
                path: "/filial",
                enabled: false
            },
            {
                id: "planos",
                label: "Plano",
                path: "/planos",
                enabled: false
            },
            {
                id: "assinaturas",
                label: "Assinaturas",
                path: "/assinaturas",
                enabled: false
            }
        ]
    },
    {
        id: "operadores",
        label: "Operadores",
        path: "/operadores",
        icon: "group",
        enabled: false
    }
];