using Domain.Entities.AuthUsers;
using Domain.Enums.AuthUsers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Seeds.AuthUsers
{
    public static class SeedPermissao
    {
        #region EMPRESA

        public static readonly Guid EmpresaVisualizar =
            Guid.Parse("B0000000-0000-0000-0000-000000000013");

        public static readonly Guid EmpresaDetalhes =
            Guid.Parse("B0000000-0000-0000-0000-000000000014");

        public static readonly Guid EmpresaCriar =
            Guid.Parse("B0000000-0000-0000-0000-000000000015");

        public static readonly Guid EmpresaEditar =
            Guid.Parse("B0000000-0000-0000-0000-000000000016");

        public static readonly Guid EmpresaExcluir =
            Guid.Parse("B0000000-0000-0000-0000-000000000017");

        public static readonly Guid EmpresaAtivar =
            Guid.Parse("B0000000-0000-0000-0000-000000000018");

        public static readonly Guid EmpresaBloquear =
            Guid.Parse("B0000000-0000-0000-0000-000000000019");

        public static readonly Guid EmpresaDesbloquear =
            Guid.Parse("B0000000-0000-0000-0000-000000000020");

        public static readonly Guid EmpresaRenovar =
            Guid.Parse("B0000000-0000-0000-0000-000000000021");

        public static readonly Guid EmpresaEstatisticas =
            Guid.Parse("B0000000-0000-0000-0000-000000000022");

        public static readonly Guid EmpresaUsuarios =
            Guid.Parse("B0000000-0000-0000-0000-000000000023");

        #endregion

        #region Cliente

        public static readonly Guid ClienteVisualizar =
            Guid.Parse("80000000-0000-0000-0000-000000000002");

        public static readonly Guid ClienteCriar =
            Guid.Parse("80000000-0000-0000-0000-000000000003");

        public static readonly Guid ClienteEditar =
            Guid.Parse("80000000-0000-0000-0000-000000000004");

        public static readonly Guid ClienteExcluir =
            Guid.Parse("80000000-0000-0000-0000-000000000005");
        #endregion

        #region PLANOS

        public static readonly Guid PlanoVisualizar =
            Guid.Parse("B0000000-0000-0000-0000-000000000024");

        public static readonly Guid PlanoCriar =
            Guid.Parse("B0000000-0000-0000-0000-000000000025");

        public static readonly Guid PlanoEditar =
            Guid.Parse("B0000000-0000-0000-0000-000000000026");

        public static readonly Guid PlanoDesativar =
            Guid.Parse("B0000000-0000-0000-0000-000000000027");

        public static readonly Guid PlanoReativar =
            Guid.Parse("B0000000-0000-0000-0000-000000000028");

        #endregion

        #region MODULOS

        public static readonly Guid ModuloVisualizar =
            Guid.Parse("B0000000-0000-0000-0000-000000000029");

        #endregion

        #region FATURAS

        public static readonly Guid FaturaVisualizar =
            Guid.Parse("B0000000-0000-0000-0000-000000000030");

        #endregion

        #region ASSINATURAS

        public static readonly Guid AssinaturaVisualizar =
            Guid.Parse("B0000000-0000-0000-0000-000000000031");

        public static readonly Guid AssinaturaAlterarPlano =
            Guid.Parse("B0000000-0000-0000-0000-000000000032");

        #endregion

        #region PAGAMENTOS

        public static readonly Guid PagamentoVisualizar =
            Guid.Parse("B0000000-0000-0000-0000-000000000033");

        public static readonly Guid PagamentoRegistrar =
            Guid.Parse("B0000000-0000-0000-0000-000000000034");

        public static readonly Guid PagamentoIniciar =
            Guid.Parse("B0000000-0000-0000-0000-000000000035");

        #endregion

        #region DASHBOARD

        public static readonly Guid DashboardVisualizar =
            Guid.Parse("B0000000-0000-0000-0000-000000000036");

        #endregion

        public static readonly Guid UsuarioVisualizar =
    Guid.Parse("B0000000-0000-0000-0000-000000000037");

        public static readonly Guid UsuarioCriar =
    Guid.Parse("B0000000-0000-0000-0000-000000000038");
        public static readonly Guid UsuarioEditar =
    Guid.Parse("B0000000-0000-0000-0000-000000000039");

        public static readonly Guid UsuarioAlterarStatus =
    Guid.Parse("B0000000-0000-0000-0000-000000000040");

        public static readonly Guid RoleVisualizar =
    Guid.Parse("B0000000-0000-0000-0000-000000000041");

        public static readonly Guid RoleCriar =
            Guid.Parse("B0000000-0000-0000-0000-000000000042");

        public static readonly Guid RoleEditar =
            Guid.Parse("B0000000-0000-0000-0000-000000000043");

        public static readonly Guid RoleAlterarStatus =
            Guid.Parse("B0000000-0000-0000-0000-000000000044");

        public static void SeedInicializarPermissoes(ModelBuilder builder)
        {
            builder.Entity<Permissao>().HasData(SetPermissoes());
        }

        private static List<Permissao> SetPermissoes()
        {
            return new List<Permissao>
            {
                new Permissao
                {
                    Id =EmpresaVisualizar ,
                    Codigo = "empresa.visualizar",
                    Nome = "Visualizar Empresas",
                    Descricao = "Permite listar empresas.",
                    Contexto = ContextoPermissao.Saas
                },new Permissao
                {
                    Id = EmpresaDetalhes,
                   Codigo = "empresa.detalhes",
                   Nome = "Detalhes Empresa",
                   Descricao = "Permite visualizar detalhes.",
                    Contexto = ContextoPermissao.Saas

                },new Permissao
                {
                    Id= EmpresaCriar,
                    Codigo ="empresa.criar",
                    Nome = "Cadastrar Empresa",
                    Descricao ="Permite cadastrar empresas.",
                     Contexto = ContextoPermissao.Saas

                },new Permissao
                {
                    Id =EmpresaEditar,
                    Codigo = "empresa.editar",
                    Nome = "Editar Empresa",
                    Descricao = "Permite editar empresas.",
                     Contexto = ContextoPermissao.Saas

                },new Permissao
                {
                   Id = EmpresaExcluir,
                    Codigo = "empresa.excluir",
                    Nome = "Excluir Empresa",
                    Descricao ="Permite excluir empresas.",
                     Contexto = ContextoPermissao.Saas

                },new Permissao
                {
                    Id= EmpresaAtivar,
                    Codigo ="empresa.ativar",
                    Nome ="Ativar Empresa",
                    Descricao ="Permite ativar empresas.",
                     Contexto = ContextoPermissao.Saas

                },new Permissao
                {
                    Id= EmpresaBloquear,
                    Codigo ="empresa.bloquear",
                    Nome ="Bloquear Empresa",
                    Descricao ="Permite bloquear empresas.",
                     Contexto = ContextoPermissao.Saas

                },new Permissao
                {
                    Id= EmpresaDesbloquear,
                    Codigo = "empresa.desbloquear",
                    Nome= "Desbloquear Empresa",
                    Descricao ="Permite desbloquear empresas.",
                     Contexto = ContextoPermissao.Saas

                },new Permissao
                {
                    Id = EmpresaRenovar,
                    Codigo ="empresa.renovar",
                    Nome ="Renovar Assinatura",
                    Descricao ="Permite renovar assinatura.",
                     Contexto = ContextoPermissao.Saas

                },new Permissao
                {
                    Id = EmpresaEstatisticas,
                    Codigo = "empresa.estatisticas",
                    Nome ="Estatísticas",
                    Descricao = "Permite visualizar estatísticas.",
                     Contexto = ContextoPermissao.Saas

                },new Permissao
                {
                  Id= EmpresaUsuarios,
                  Codigo = "empresa.usuarios",
                  Nome="Usuários",
                  Descricao= "Permite visualizar usuários da empresa.",
                   Contexto = ContextoPermissao.Saas

                },
                #region Clientes
                new Permissao
                {
                Id= ClienteVisualizar,
                Codigo = "cliente.visualizar",
                Nome = "Visualizar Clientes",
                Descricao = "Permite visualizar os clientes cadastrados.",
                 Contexto = ContextoPermissao.Operacional
                },
                new Permissao
                {
                Id = ClienteCriar,
                Codigo = "cliente.criar",
                Nome = "Cadastrar Clientes",
                Descricao = "Permite cadastrar novos clientes.",
                 Contexto = ContextoPermissao.Operacional
                },new Permissao
                {
                 Id = ClienteEditar,
                Codigo = "cliente.editar",
                Nome = "Editar Clientes",
                Descricao = "Permite editar clientes cadastrados.",
                 Contexto = ContextoPermissao.Operacional
                },new Permissao
                {
                 Id = ClienteExcluir,
                Codigo = "cliente.excluir",
                Nome = "Excluir Clientes",
                Descricao = "Permite excluir clientes cadastrados.",
                 Contexto = ContextoPermissao.Operacional
                },
                #endregion

                                #region Planos

                new Permissao
                {
                    Id = PlanoVisualizar,
                    Codigo = "plano.visualizar",
                    Nome = "Visualizar Planos",
                    Descricao = "Permite consultar e listar planos.",
                    Contexto = ContextoPermissao.Saas
                },
                new Permissao
                {
                    Id = PlanoCriar,
                    Codigo = "plano.criar",
                    Nome = "Criar Planos",
                    Descricao = "Permite cadastrar novos planos.",
                    Contexto = ContextoPermissao.Saas
                },
                new Permissao
                {
                    Id = PlanoEditar,
                    Codigo = "plano.editar",
                    Nome = "Editar Planos",
                    Descricao = "Permite alterar planos cadastrados.",
                    Contexto = ContextoPermissao.Saas
                },
                new Permissao
                {
                    Id = PlanoDesativar,
                    Codigo = "plano.desativar",
                    Nome = "Desativar Planos",
                    Descricao = "Permite desativar planos.",
                    Contexto = ContextoPermissao.Saas
                },
                new Permissao
                {
                    Id = PlanoReativar,
                    Codigo = "plano.reativar",
                    Nome = "Reativar Planos",
                    Descricao = "Permite reativar planos.",
                    Contexto = ContextoPermissao.Saas
                },

                #endregion

                #region Modulos

                new Permissao
                {
                    Id = ModuloVisualizar,
                    Codigo = "modulo.visualizar",
                    Nome = "Visualizar Módulos",
                    Descricao = "Permite consultar módulos disponíveis.",
                    Contexto = ContextoPermissao.Saas
                },

                #endregion

                #region Faturas

                new Permissao
                {
                    Id = FaturaVisualizar,
                    Codigo = "fatura.visualizar",
                    Nome = "Visualizar Faturas",
                    Descricao = "Permite consultar faturas.",
                    Contexto = ContextoPermissao.Saas
                },

                #endregion

                #region Assinaturas

                new Permissao
                {
                    Id = AssinaturaVisualizar,
                    Codigo = "assinatura.visualizar",
                    Nome = "Visualizar Assinaturas",
                    Descricao = "Permite consultar assinaturas.",
                    Contexto = ContextoPermissao.Saas
                },
                new Permissao
                {
                    Id = AssinaturaAlterarPlano,
                    Codigo = "assinatura.alterar_plano",
                    Nome = "Alterar Plano da Assinatura",
                    Descricao = "Permite alterar o plano de uma assinatura.",
                    Contexto = ContextoPermissao.Saas
                },

                #endregion

                #region Pagamentos

                new Permissao
                {
                    Id = PagamentoVisualizar,
                    Codigo = "pagamento.visualizar",
                    Nome = "Visualizar Pagamentos",
                    Descricao = "Permite consultar pagamentos e tentativas.",
                    Contexto = ContextoPermissao.Saas
                },
                new Permissao
                {
                    Id = PagamentoRegistrar,
                    Codigo = "pagamento.registrar",
                    Nome = "Registrar Pagamentos",
                    Descricao = "Permite registrar tentativas de pagamento.",
                    Contexto = ContextoPermissao.Saas
                },
                new Permissao
                {
                    Id = PagamentoIniciar,
                    Codigo = "pagamento.iniciar",
                    Nome = "Iniciar Pagamentos",
                    Descricao = "Permite iniciar pagamentos de faturas.",
                    Contexto = ContextoPermissao.Saas
                },

                #endregion

                #region Dashboard

                new Permissao
                {
                    Id = DashboardVisualizar,
                    Codigo = "dashboard.visualizar",
                    Nome = "Visualizar Dashboard",
                    Descricao = "Permite consultar indicadores e histórico do SaaS.",
                    Contexto = ContextoPermissao.Saas
                },new Permissao
{
    Id = UsuarioVisualizar,
    Codigo = "usuario.visualizar",
    Nome = "Visualizar Usuários SaaS",
    Descricao = "Permite listar e consultar usuários da plataforma SaaS.",
    Contexto = ContextoPermissao.Saas
},new Permissao
{
    Id = UsuarioCriar,
    Codigo = "usuario.criar",
    Nome = "Criar Usuários SaaS",
    Descricao = "Permite cadastrar usuários internos da plataforma SaaS.",
    Contexto = ContextoPermissao.Saas
},new Permissao
{
    Id = UsuarioEditar,
    Codigo = "usuario.editar",
    Nome = "Editar Usuários SaaS",
    Descricao = "Permite editar os dados e a Role dos usuários internos da plataforma SaaS.",
    Contexto = ContextoPermissao.Saas
},new Permissao
{
    Id = UsuarioAlterarStatus,
    Codigo = "usuario.alterar_status",
    Nome = "Ativar e Desativar Usuários SaaS",
    Descricao = "Permite ativar ou desativar usuários internos da plataforma SaaS.",
    Contexto = ContextoPermissao.Saas
},
new Permissao
{
    Id = RoleVisualizar,
    Codigo = "role.visualizar",
    Nome = "Visualizar Perfis de Acesso",
    Descricao = "Permite listar, consultar detalhes e visualizar permissões dos perfis SaaS.",
    Contexto = ContextoPermissao.Saas
},
new Permissao
{
    Id = RoleCriar,
    Codigo = "role.criar",
    Nome = "Criar Perfis de Acesso",
    Descricao = "Permite cadastrar novos perfis de acesso SaaS.",
    Contexto = ContextoPermissao.Saas
},
new Permissao
{
    Id = RoleEditar,
    Codigo = "role.editar",
    Nome = "Editar Perfis de Acesso",
    Descricao = "Permite alterar dados e permissões dos perfis SaaS.",
    Contexto = ContextoPermissao.Saas
},
new Permissao
{
    Id = RoleAlterarStatus,
    Codigo = "role.alterar_status",
    Nome = "Ativar e Desativar Perfis de Acesso",
    Descricao = "Permite ativar ou desativar perfis de acesso SaaS.",
    Contexto = ContextoPermissao.Saas
}


                #endregion
              
            };
        }
    }
}