using Application.Common;
using Application.Common.Outbox;
using Application.Interfaces;
using Application.Interfaces.Agendamentos;
using Application.Interfaces.Clientes;
using Application.Interfaces.Compras;
using Application.Interfaces.Dashboard;
using Application.Interfaces.Empresas;
using Application.Interfaces.Empresas.Pagamentos;
using Application.Interfaces.Estoque;
using Application.Interfaces.Financeiro;
using Application.Interfaces.Integracoes.WhatsApp;
using Application.Interfaces.Notificacoes;
using Application.Interfaces.Produtos;
using Application.Interfaces.Profissionais;
using Application.Interfaces.Servicos;
using Application.Interfaces.Vendas;
using Application.Operacional.Agendamentos.Services;
using Application.Operacional.Financeiro.Interfaces;
using Application.Operacional.Financeiro.Services;
using Application.Operacional.Notificacoes.Options;
using Application.Operacional.Notificacoes.Services;
using Application.Saas.Empresas;
using Application.Saas.Notificacoes.Options;
using Application.Saas.Notificacoes.Services;
using Application.Saas.Pagamentos.Services;
using Infrastructure.Context;
using Infrastructure.Notifications;
using Infrastructure.Payments;
using Infrastructure.Payments.Asaas;
using Infrastructure.Repositories;
using Infrastructure.Repositories.Clientes;
using Infrastructure.Repositories.Compras;
using Infrastructure.Repositories.Financeiro;
using Infrastructure.Repositories.Interfaces;
using Infrastructure.Repositories.Notificacoes;
using Infrastructure.Repositories.Produtos;
using Infrastructure.Repositories.Publico;
using Infrastructure.Repositories.Servicos;
using Infrastructure.Repositories.Vendas;
using Infrastructure.Seeds.Operacional;
using Infrastructure.Services;
using Infrastructure.Transactions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class Dependency
    {
        public static IServiceCollection AddInfrastructure(
     this IServiceCollection services,
     IConfiguration configuration)
        {
            var connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "ConnectionStrings:DefaultConnection não configurada.");

            // Contexto de autenticação e Identity
            services.AddDbContext<AuthDbContext>(options =>
                options.UseSqlServer(connectionString));

            // Contexto SaaS: empresas, planos e assinaturas
            services.AddDbContext<BarbeariaSaasDbContext>(options =>
                options.UseSqlServer(connectionString));


            services.AddDbContext<BarbeariaOperacionalDbContext>(options =>
                options.UseSqlServer(connectionString));




            services.AddScoped<IUnitOfWorkFactory, UnitOfWorkFactory>();




            // Repositórios e serviços de autenticação
            services.AddScoped<
                IValidadorEmpresaAutenticacao,
                ValidadorEmpresaAutenticacao>();

            services.AddScoped<
                IRepositorioUsuarioEmpresa,
                RepositorioUsuarioEmpresa>();

            services.AddScoped<IRepositorioEmpresa, RepositorioEmpresa>();

            services.AddScoped<IRepositorioProfissionalAutenticacao, RepositorioProfissionalAutenticacao>();
            services.AddScoped<IRepositórioPlano, RepositórioPlano>();
            services.AddScoped<IRepositorioAssinatura, RepositorioAssinatura>();
            services.AddScoped<IRepositorioPagamento, RepositorioPagamento>();
            services.AddScoped<
    IRepositorioDashboardSaas,
    RepositorioDashboardSaas>();
            services.AddScoped<
    IResolvedorPermissoes,
    ResolvedorPermissoes>();

            services.AddScoped<IRepositorioFatura, RepositorioFatura>();

            services.Configure<AsaasOptions>(
                    configuration.GetSection(AsaasOptions.SectionName)
                );

            services.AddHttpClient<IAsaasGateway, AsaasGateway>(
                client =>
                {
                    client.Timeout = TimeSpan.FromSeconds(70);
                });

  

            services.AddHttpClient<IEvolutionInstanceClient, EvolutionInstanceClient>(
                client =>
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                });

            services.AddHttpClient<
                        IAsaasOperacionalClient,
                        AsaasOperacionalClient>(
                        client =>
                        {
                            client.Timeout = TimeSpan.FromSeconds(20);
                        });

            services.AddHttpClient<
    IAsaasOperacionalGateway,
    AsaasOperacionalGateway>(client =>
    {
        client.Timeout = TimeSpan.FromSeconds(70);
    });

            services.AddScoped<
                            IAsaasWebhookService, AsaasWebhookService>();

            services.AddScoped<ITrialExpirationService, TrialExpirationService>();

            services.AddScoped<IOutboxWriter, OutboxWriter>();



            services.AddScoped<IRepositorioCliente, RepositorioCliente>();

            services.AddScoped<IRepositorioClienteAutenticacao, RepositorioClienteAutenticacao>();

            services.AddScoped<IRepositorioDisponibilidadeAgenda, RepositorioDisponibilidadeAgenda>();

            services.AddScoped<IRepositorioCriarAgendamento, RepositorioCriarAgendamento>();
            services.AddScoped<IRepositorioProfissionais, RepositorioProfissionais>();

            services.AddScoped<IRepositorioGerenciarAgendamento, RepositorioGerenciarAgendamento>();

            services.AddScoped<IRepositorioRecebimento, RepositorioRecebimento>();
            services.AddScoped<IRepositorioCaixa, RepositorioCaixa>();
            services.AddScoped<IRepositorioVenda, RepositorioVenda>();
            services.AddScoped<IRepositorioServico, RepositorioServico>();
            services.AddScoped<IRepositorioProdutos, RepositorioProdutos>();

            services.AddScoped<IRepositorioFornecedor, RepositorioFornecedor>();
            services.AddScoped<IRepositorioCompra, RepositorioCompra>();

            services.AddScoped< IRepositorioContaPagar, RepositorioContaPagar>();

            services.AddDataProtection();

            services.AddScoped< IProtecaoCredenciaisAsaas, ProtecaoCredenciaisAsaas>();

            services.AddScoped<IProtecaoCredenciaisWhatsApp,ProtecaoCredenciaisWhatsApp>();

            services.AddScoped<IRepositorioConfiguracaoAssasClient,RepositorioConfiguracaoAssasClient>();

            services.AddScoped<IValidadorCredencialAsaas, ValidadorCredencialAsaas>();

            services.AddScoped<IRepositorioEventoWebhookAsaas, RepositorioEventoWebhookAsaas>();

            services.AddScoped<IRepositorioCobrancaOperacional, RepositorioCobrancaOperacional>();

            services.AddScoped< IRepositorioClienteAsaasOperacional,RepositorioClienteAsaasOperacional>();
            services.AddScoped<IConsultaUsuarioIdentity,ConsultaUsuarioIdentity>();

            services.AddScoped<IClienteAsaasOperacionalService,ClienteAsaasOperacionalService>();
            services.AddScoped<ICobrancaPixOperacionalService,CobrancaPixOperacionalService>();

            services.AddScoped<IOutboxOperacionalWriter,OutboxOperacionalWriter>();
            services.AddScoped<IRepositorioEstoque, RepositorioEstoque>();
            services.AddScoped<
    IRepositorioDevolucaoCompra,
    RepositorioDevolucaoCompra>();
            services.AddScoped<
    IRepositorioConfiguracaoWhatsApp,
    RepositorioConfiguracaoWhatsApp>();

            services.AddScoped<
    IRepositorioNotificacaoWhatsAppEnvio,
    RepositorioNotificacaoWhatsAppEnvio>();
            services.AddHttpClient<
    IEvolutionApiClient,
    EvolutionApiClient>();
            services.AddScoped<IClienteWhatsAppResolver, ClienteWhatsAppResolver>();
        

            services.AddScoped<
    IRepositorioRespostaWhatsApp,
    RepositorioRespostaWhatsApp>();

            services.AddScoped<
    IRepositorioInteracaoWhatsApp,
    RepositorioInteracaoWhatsApp>();
            services.AddScoped<
    IDisponibilidadeAgendaService,
    DisponibilidadeAgendaService>();
            services.AddScoped<IRepositorioModulo, RepositorioModulo>();

            services.AddScoped<
    IRepositorioUsuarioSaas,
    RepositorioUsuarioSaas>();

            services.AddScoped<
    IRepositorioUsuarioOperacional,
    RepositorioUsuarioOperacional>();

            services.AddScoped<
    IRepositorioAdministradoresBarbearias,
    RepositorioAdministradoresBarbearias>();

            services.AddScoped<
    IRepositorioRoleSaas,
    RepositorioRoleSaas>();


            services.AddScoped<
    IRepositorioBarbeariaPublica,
    RepositorioBarbeariaPublica>();

            services.AddScoped<
    IRepositorioDesafioVerificacaoWhatsApp,
    RepositorioDesafioVerificacaoWhatsApp>();

            services.AddScoped<
                IRepositorioAutorizacaoCadastroClientePublico,
                RepositorioAutorizacaoCadastroClientePublico>();

            services.Configure<EvolutionOptions>(
    configuration.GetSection(EvolutionOptions.SectionName));

            services.Configure<VerificacaoWhatsAppOptions>(
    configuration.GetSection(
        VerificacaoWhatsAppOptions.SectionName));

            services.AddScoped<
                IProtecaoCodigoVerificacaoWhatsApp,
                ProtecaoCodigoVerificacaoWhatsApp>();

            services.AddScoped<
                IIniciarVerificacaoWhatsAppService,
                IniciarVerificacaoWhatsAppService>();

            services.AddScoped<
    IRepositorioOutboxOperacional,
    RepositorioOutboxOperacional>();

            services.AddScoped<
      IConfirmarVerificacaoWhatsAppService,
      ConfirmarVerificacaoWhatsAppService>();
            services.AddScoped<
    IEmitirAutorizacaoCadastroClientePublicoService,
    EmitirAutorizacaoCadastroClientePublicoService>();

            services.AddScoped<
                IRepositorioDesafioVerificacaoCliente,
                RepositorioDesafioVerificacaoCliente>();

            services.AddScoped<
    IRepositorioEnvioOtpInstitucional,
    RepositorioEnvioOtpInstitucional>();
            services.Configure<EnvioOtpInstitucionalOptions>(
    configuration.GetSection(
        EnvioOtpInstitucionalOptions.SectionName));

            services.AddScoped<
    IEnviarOtpInstitucionalService,
    EnviarOtpInstitucionalService>();

            services.AddScoped<
             IConfirmarVerificacaoClienteService,
             ConfirmarVerificacaoClienteService>();

            services.Configure<VerificacaoClienteOptions>(
    configuration.GetSection(
        VerificacaoClienteOptions.SectionName));

            services.AddScoped<
                IIniciarVerificacaoClienteService,
                IniciarVerificacaoClienteService>();

            services.AddScoped<
                IConfirmarVerificacaoClienteService,
                ConfirmarVerificacaoClienteService>();

            services.AddScoped<
      IRepositorioAutorizacaoAgendamentoPublico,
      RepositorioAutorizacaoAgendamentoPublico>();

            services.AddScoped<
    IRepositorioDashboardOperacional,
    RepositorioDashboardOperacional>();
            return services;
        }
    }
}
