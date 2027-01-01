using Application.Clientes.Commands.Handlers;
using Application.Clientes.Services;
using Application.Common.Middlewares;
using Application.Common.Middlewares.Handler;
using Application.Common.Pagination;
using Application.Common.Security;
using Application.Interfaces;
using Application.Interfaces.Agendamentos;
using Application.Interfaces.Clientes;
using Application.Interfaces.Empresas;
using Application.Interfaces.Empresas.Pagamentos;
using Application.Interfaces.Financeiro;
using Application.Interfaces.Notificacoes;
using Application.Operacional.Agendamentos.Services;
using Application.Operacional.Financeiro.Services;
using Application.Operacional.Notificacoes.Services;
using Application.Saas.Modulos.Services;
using Application.Saas.Notificacoes.Services;
using Application.Saas.Pagamentos.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class Dependency
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        var assembly = typeof(Dependency).Assembly;

        services.Scan(scan => scan
            .FromAssemblies(assembly)
            .AddClasses(c =>
                c.AssignableTo(typeof(IQueryHandler<,>)))
            .AsImplementedInterfaces()
            .WithScopedLifetime()
            .AddClasses(c =>
                c.AssignableTo(typeof(ICommandHandler<,>)))

            .AsImplementedInterfaces()
            .WithScopedLifetime()
            .AddClasses(c =>
                c.AssignableTo(typeof(IValidator<>)))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        services.AddScoped(
            typeof(IDispatcherCommandMiddleware<,>),
            typeof(CommandLoggingMiddleware<,>));

        services.AddScoped(
            typeof(IDispatcherQueryMiddleware<,>),
            typeof(QueryLoggingMiddleware<,>));

        services.AddScoped(
            typeof(IDispatcherCommandMiddleware<,>),
            typeof(TransactionMiddleware<,>));

        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IUrlService, UrlService>();
        services.AddScoped<IPagamentoService, PagamentoService>();

        services.AddScoped<
    IConfiguracaoAsaasService,
    ConfiguracaoAsaasService>();
        services.AddScoped<
    INotificacaoWhatsAppOrquestracaoService,
    NotificacaoWhatsAppOrquestracaoService>();

        services.AddScoped<
    IInteracaoWhatsAppService,
    InteracaoWhatsAppService>();

        services.AddScoped<
    ICriarAgendamentoService,
    CriarAgendamentoService>();

        services.AddScoped<  IEnvioWhatsAppService,  EnvioWhatsAppService>();


        services.AddScoped<ICadastrarClienteWhatsAppService,CadastrarClienteWhatsAppService>();
        services.AddScoped<
    IEnviarCodigoVerificacaoWhatsAppService,
    EnviarCodigoVerificacaoWhatsAppService>();

      services.AddScoped<
    ICadastrarClientePublicoService,
    CadastrarClientePublicoService>();


        services.AddScoped<
    IIniciarVerificacaoClienteService,
    IniciarVerificacaoClienteService>();
        services.AddScoped<
    IValidadorElegibilidadeModuloSaas,
    ValidadorElegibilidadeModuloSaas>();
        services.AddScoped<
IAutorizadorAgendamentoService,
AutorizadorAgendamentoService>();




        return services;
    }

    public static IServiceCollection AddPermissions(
        this IServiceCollection services)
    {
        services.AddSingleton<
            IAuthorizationPolicyProvider,
            PermissionPolicyProvider>();

        services.AddScoped<
            IAuthorizationHandler,
            PermissionHandler>();
 
        return services;
    }
}