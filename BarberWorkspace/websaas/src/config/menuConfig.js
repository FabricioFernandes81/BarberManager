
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
                enabled: true
            }
        ]
    },
    {
        id: "financeiro",
        label: "Financeiro",
        path: "/financeiro",
        icon: "payments",
        children: [
            {
                id: "assinaturas",
                label: "Assinaturas",
                path: "/assinaturas",
                enabled: true
            },
            {
    id: "faturas",
    label: "Faturas",
    path: "/faturas",
    enabled: true
        }
        ]
    },
   
{
    id: "operadores",
    label: "Operadores",
    path: "/operadores",
    icon: "group",
    children: [
        {
            id: "usuarios-saas",
            label: "Usuários SaaS",
            path: "/operadores",
            enabled: true,
            permission: "usuario.visualizar"
        },
        {
            id: "administradores-barbearias",
            label: "Administradores das Barbearias",
            path: "/administradores-barbearias",
            enabled: true,
            permission: "usuario.visualizar"
        }
    ]
}

];
