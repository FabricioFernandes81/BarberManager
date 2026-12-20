using Api.Admin.BackgroundServices;
using Application;
using Application.Common.Exceptions;
using Application.Common.Security;
using Application.Common.Tenancy;
using Application.Dispatcher;
using Domain.Entities.AuthUsers;
using Infrastructure;
using Infrastructure.Context;
using Infrastructure.Notifications;
using Infrastructure.Security;
using Infrastructure.Seeds.AuthUsers;
using Infrastructure.Seeds.Clientes;
using Infrastructure.Seeds.Operacional;
using Infrastructure.Seeds.Operacional.Financeiro;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. Infrastructure e banco de dados
// ==========================================

builder.Services.AddInfrastructure(builder.Configuration);

//
builder.Services.Configure<N8nWebhookOptions>(
    builder.Configuration.GetSection(
        N8nWebhookOptions.SectionName));

builder.Services.AddHttpClient(
    "N8nWebhook",
    (serviceProvider, client) =>
    {
        var options = serviceProvider
            .GetRequiredService<IOptions<N8nWebhookOptions>>()
            .Value;

        client.Timeout = TimeSpan.FromSeconds(
            Math.Max(1, options.HttpTimeoutSeconds));
    });

builder.Configuration.AddUserSecrets<Program>(
    optional: true);

builder.Services.AddHostedService<OutboxOperacionalWorker>();


var evolutionKey = builder.Configuration[
    "Evolution:GlobalApiKey"];

Console.WriteLine(
    $"Evolution GlobalApiKey carregada: {!string.IsNullOrWhiteSpace(evolutionKey)}");
// ==========================================
// 2. Identity
// ==========================================

builder.Services
    .AddIdentityCore<Usuario>()
    .AddRoles<Roles>()
    .AddEntityFrameworkStores<AuthDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

// ==========================================
// 3. Autenticação JWT
// ==========================================

builder.Services.AddJwtAuthentication(
    builder.Configuration,
    "Operacional");


builder.Services.AddN8nServiceAuthentication(
    builder.Configuration);
// ==========================================
// 4. Autorização e aplicação
// ==========================================

builder.Services.AddPermissions();
builder.Services.AddApplication();

builder.Services.AddScoped<IDispatcher, Application.Dispatcher.Dispatcher>();

// ==========================================
// 5. Contexto do usuário e tenant
// ==========================================

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<IUsuarioLogado, UsuarioLogado>();
builder.Services.AddScoped<ITenantContext, TenantContext>();

// ==========================================
// 6. Controllers e Swagger
// ==========================================

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Barber Shop API Admin"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Informe o token JWT usando o esquema Bearer.",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder
               .WithOrigins("http://localhost:3000")
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

// ==========================================
// 7. Pipeline HTTP
// ==========================================

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    //  await SeederVinculos.InicializarAsync(app.Services);
    await SeederClientes.InicializarAsync(app.Services);
    await AgendamentoSeed.InicializarAsync(app.Services);

    await SeedersFinanceiro.InicializarAsync(app.Services);

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "Barber Shop API Admin v1");
    });
}
app.UseHttpsRedirection();
app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();