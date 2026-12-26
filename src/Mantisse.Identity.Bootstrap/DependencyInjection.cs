using Mantisse.Identity.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenIddict.Server.AspNetCore;

namespace Mantisse.Identity.Bootstrap;

/// <summary>
/// Reúne os registros necessários para inicializar o serviço de identidade.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra a infraestrutura e configura o servidor OpenID Connect.
    /// </summary>
    /// <param name="services">Coleção de serviços da aplicação.</param>
    /// <param name="configuration">Configuração da aplicação.</param>
    /// <param name="isDevelopment">
    /// Indica se a aplicação está em ambiente local de desenvolvimento.
    /// </param>
    /// <returns>A mesma coleção de serviços após os registros.</returns>
    public static IServiceCollection AddIdentityBootstrap(
        this IServiceCollection services,
        IConfiguration configuration,
        bool isDevelopment)
    {
        // A Infrastructure registra o DbContext e os stores de persistência.
        services.AddIdentityInfrastructure(configuration);

        // Usa o cookie do ASP.NET Core Identity como sessão central da pessoa autenticada.
        services.AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddIdentityCookies();

        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Lax;
        });




        // Registra a camada de servidor do OpenIddict.
        services.AddOpenIddict()
            .AddServer(options =>
            {
                // Define os endpoints do protocolo usados pelo BFF e pelos clientes.
                options.SetAuthorizationEndpointUris("/connect/authorize");
                options.SetTokenEndpointUris("/connect/token");

                // Permite login web com Authorization Code protegido por PKCE.
                options.AllowAuthorizationCodeFlow()
                    .RequireProofKeyForCodeExchange();

                // Restringe PKCE ao método seguro S256.
                options.Configure(serverOptions =>
                {
                    serverOptions.CodeChallengeMethods.Remove(
                        OpenIddict.Abstractions.OpenIddictConstants.CodeChallengeMethods.Plain);
                });

                // Permite tokens de serviço para chamadas sem usuário autenticado.
                options.AllowClientCredentialsFlow();

                // Usa certificados persistidos na máquina apenas para desenvolvimento local.
                if (isDevelopment)
                {
                    options.AddDevelopmentEncryptionCertificate()
                        .AddDevelopmentSigningCertificate();
                }
                else
                {
                    // Impede iniciar sem certificados próprios configurados para o ambiente.
                    throw new InvalidOperationException(
                        "Os certificados de assinatura e criptografia do OpenIddict " +
                        "não estão configurados para este ambiente.");
                }

                // Integra o processamento dos endpoints do OpenIddict ao ASP.NET Core.
                // Os handlers da aplicação serão implementados em uma etapa posterior.
                options.UseAspNetCore()
                    .EnableAuthorizationEndpointPassthrough()
                    .EnableTokenEndpointPassthrough();
            });

        return services;
    }
}