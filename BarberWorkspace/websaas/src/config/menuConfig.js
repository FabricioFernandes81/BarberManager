
export const menuConfig = [
    {
        id: "dashboard",
        label: "Dashboard",
        path: "/dashboard",
        icon: "grid_view",
        permission: "dashboard.visualizar"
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
                enabled: true,
                permission: "plano.visualizar"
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
                enabled: true,
                permission: "assinatura.visualizar"
            },
            {
                id: "faturas",
                label: "Faturas",
                path: "/faturas",
                enabled: true,
                permission: "fatura.visualizar"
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
    },
    {
        id: "seguranca",
        label: "Segurança",
        path: "/seguranca",
        icon: "admin_panel_settings",
        children: [
            {
                id: "roles-saas",
                label: "Perfis de Acesso",
                path: "/roles",
                enabled: true,
                permission: "usuario.visualizar"
            },
            {
                id: "matriz-permissoes",
                label: "Matriz de Permissões",
                path: "/roles/matriz",
                enabled: false,
                permission: "usuario.visualizar"
            }
        ]
    }
];
