using Application.Interfaces;
using Domain.Enums.AuthUsers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace Infrastructure;

public static class JwtAuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration,
        string tipoUsuario)
    {
        var issuer = configuration["JWT:ValidIssuer"]
            ?? throw new InvalidOperationException(
                "JWT:ValidIssuer não foi configurado.");

        var audience = configuration["JWT:ValidAudience"]
            ?? throw new InvalidOperationException(
                "JWT:ValidAudience não foi configurado.");

        var secret = configuration["JWT:Secret"]
            ?? throw new InvalidOperationException(
                "JWT:Secret não foi configurado.");

        if (Encoding.UTF8.GetByteCount(secret) < 32)
        {
            throw new InvalidOperationException(
                "JWT:Secret deve possuir pelo menos 32 bytes.");
        }

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secret));

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.SaveToken = false;
                options.RequireHttpsMetadata = true;

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = issuer,

                        ValidateAudience = true,
                        ValidAudience = audience,

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = signingKey,

                        ValidateLifetime = true,
                        RequireExpirationTime = true,
                        RequireSignedTokens = true,

                        ValidAlgorithms =
                        [
                            SecurityAlgorithms.HmacSha256
                        ],

                        ClockSkew = TimeSpan.FromMinutes(1),

                        NameClaimType = "email",
                        RoleClaimType = ClaimTypes.Role
                    };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var principal = context.Principal;

                        var tipoToken = principal?
                            .FindFirst("tipoUsuario")?.Value;

                        if (!string.Equals(
                            tipoToken,
                            tipoUsuario,
                            StringComparison.Ordinal))
                        {
                            context.Fail(
                                "Tipo de token não autorizado para esta API.");

                            return;
                        }

                        // A validação dinâmica adicional é exclusiva do SaaS.
                        if (!string.Equals(
                            tipoUsuario,
                            "Saas",
                            StringComparison.Ordinal))
                        {
                            return;
                        }

                        var usuarioIdClaim = principal?
                            .FindFirst("usuarioId")?.Value;

                        if (!Guid.TryParse(
                            usuarioIdClaim,
                            out var usuarioId) ||
                            usuarioId == Guid.Empty)
                        {
                            context.Fail(
                                "Identificação do usuário inválida.");

                            return;
                        }

                        var repositorio = context.HttpContext
                            .RequestServices
                            .GetRequiredService<IRepositorioUsuarioSaas>();

                        var podeAutenticar =
                            await repositorio.PodeAutenticarSaasAsync(
                                usuarioId,
                                context.HttpContext.RequestAborted);

                        if (!podeAutenticar)
                        {
                            context.Fail(
                                "Usuário ou perfil SaaS inativo ou inválido.");

                            return;
                        }

                        // Recupera o resolvedor de permissões.
                        var resolvedorPermissoes = context.HttpContext
                            .RequestServices
                            .GetRequiredService<IResolvedorPermissoes>();

                        // Consulta as permissões atuais no banco.
                        var permissoesAtuais =
                            await resolvedorPermissoes.ObterCodigosAsync(
                                usuarioId,
                                ContextoRole.Saas,
                                context.HttpContext.RequestAborted);

                        // Localiza a identidade autenticada.
                        var identidade = principal?.Identities
                            .FirstOrDefault(identity => identity.IsAuthenticated);

                        if (identidade is null)
                        {
                            context.Fail(
                                "Não foi possível identificar a identidade autenticada.");

                            return;
                        }

                        // Remove as permissões antigas presentes no JWT
                        // de todas as identidades do principal.
                        foreach (var identity in principal!.Identities)
                        {
                            var claimsAntigas = identity.Claims
                                .Where(claim => claim.Type == "permissao")
                                .ToList();

                            foreach (var claim in claimsAntigas)
                            {
                                identity.RemoveClaim(claim);
                            }
                        }

                        // Adiciona as permissões efetivas atuais.
                        foreach (var codigo in permissoesAtuais.Distinct(
                            StringComparer.Ordinal))
                        {
                            identidade.AddClaim(
                                new Claim("permissao", codigo));
                        }
                    }
                };
            });

        services.AddAuthorization(options =>
        {
            options.FallbackPolicy =
                new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
        });

        return services;
    }
}