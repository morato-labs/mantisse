using Mantisse.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OpenIddict.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;

namespace Mantisse.Identity.Infrastructure;

/// <summary>
/// Registra no contêiner de dependências os serviços da camada de infraestrutura.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra o contexto do EF Core e configura seu uso com PostgreSQL
    /// e com as entidades de persistência do OpenIddict.
    /// </summary>
    /// <param name="services">
    /// Coleção de serviços da aplicação, recebida durante a composição da aplicação.
    /// </param>
    /// <param name="configuration">
    /// Configuração da aplicação, usada para obter a connection string.
    /// </param>
    /// <returns>
    /// A mesma coleção de serviços, permitindo encadear outros registros.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Lançada quando a connection string "IdentityDatabase" não está configurada.
    /// </exception>
    public static IServiceCollection AddIdentityInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Obtém a connection string "IdentityDatabase" da configuração.
        // Interrompe a inicialização se ela não estiver definida.
        var connectionString =
            configuration.GetConnectionString("IdentityDatabase")
            ?? throw new InvalidOperationException(
                "A connection string 'IdentityDatabase' não foi configurada.");

        // Registra os serviços básicos de gerenciamento de usuários do ASP.NET Core Identity.
        services.AddIdentityCore<IdentityUser<Guid>>(options =>
        {
            // Faz o Identity exigir um e-mail único para cada conta.
            options.User.RequireUniqueEmail = true;
        })
            .AddSignInManager()
            .AddEntityFrameworkStores<IdentityDbContext>();

        // Registra IdentityDbContext e configura PostgreSQL e as entidades do OpenIddict.
        services.AddDbContext<IdentityDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
            options.UseOpenIddict();
        });

        // Registra os serviços principais do OpenIddict.
        services.AddOpenIddict()
            // Configura a camada Core do OpenIddict, que gerencia os registros do protocolo.
            .AddCore(options =>
            {
                // Seleciona os armazenadores que usam Entity Framework Core.
                options.UseEntityFrameworkCore()
                    // Informa que esses armazenadores devem usar este contexto.
                    .UseDbContext<IdentityDbContext>();
            });

        // Devolve a mesma coleção de serviços que foi recebida.
        return services;
    }
}
