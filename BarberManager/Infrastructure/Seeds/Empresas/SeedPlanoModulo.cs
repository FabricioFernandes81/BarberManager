
using Domain.Entities.Saas;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Seeds.Empresas
{
    public static class SeedPlanoModulo
    {
        public static void InicializerSeed(ModelBuilder builder)
        {
            var modulosBasicos = new[]
            {
                SeedModulos.Clientes,
                SeedModulos.Profissionais,
                SeedModulos.Servicos,
                SeedModulos.Agenda,
                SeedModulos.Configuracoes
            };

            var modulosBasic = modulosBasicos
                .Concat(new[]
                {
                    SeedModulos.Financeiro,
                    SeedModulos.Vendas
                }).ToArray();

            var modulosProfessional = modulosBasic
                .Concat(new[]
                {
                    SeedModulos.Estoque,
                    SeedModulos.Compras,
                    SeedModulos.Comissoes,
                    SeedModulos.Relatorios
                }).ToArray();

            var modulosPremium = modulosProfessional
                .Concat(new[]
                {
                    SeedModulos.Fidelidade,
                    SeedModulos.Avaliacoes
                }).ToArray();

            var modulosEnterprise = modulosPremium;

            // Recurso adicional de notificações WhatsApp.
            var modulosComNotificacoes = new[]
            {
                SeedModulos.NotificacoesWhatsApp
            };

            var modulosTrial = modulosBasicos
                .Concat(modulosComNotificacoes)
                .ToArray();

            var modulosProfessionalComNotificacoes =
                modulosProfessional
                    .Concat(modulosComNotificacoes)
                    .ToArray();

            var modulosPremiumComNotificacoes =
                modulosPremium
                    .Concat(modulosComNotificacoes)
                    .ToArray();

            var modulosEnterpriseComNotificacoes =
                modulosEnterprise
                    .Concat(modulosComNotificacoes)
                    .ToArray();

            var dados = new List<PlanoModulo>();

            // Trial: notificações liberadas.
            Adicionar(
                dados,
                SeedsPlanoAssinatura.Trial,
                modulosTrial);

            // Starter: sem notificações.
            Adicionar(
                dados,
                SeedsPlanoAssinatura.Starter,
                modulosBasicos);

            // Basic: sem notificações.
            Adicionar(
                dados,
                SeedsPlanoAssinatura.Basic,
                modulosBasic);

            // Professional: notificações liberadas.
            Adicionar(
                dados,
                SeedsPlanoAssinatura.Professional,
                modulosProfessionalComNotificacoes);

            // Premium: notificações liberadas.
            Adicionar(
                dados,
                SeedsPlanoAssinatura.Premium,
                modulosPremiumComNotificacoes);

            // Enterprise: notificações liberadas.
            Adicionar(
                dados,
                SeedsPlanoAssinatura.Enterprise,
                modulosEnterpriseComNotificacoes);

            builder.Entity<PlanoModulo>().HasData(dados);
        }

        private static void Adicionar(
            ICollection<PlanoModulo> destino,
            Guid planoId,
            IEnumerable<Guid> moduloIds)
        {
            foreach (var moduloId in moduloIds)
            {
                destino.Add(new PlanoModulo
                {
                    PlanoId = planoId,
                    ModuloId = moduloId
                });
            }
        }
    }
}
