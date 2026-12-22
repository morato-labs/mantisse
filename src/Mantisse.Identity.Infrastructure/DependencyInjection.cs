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

        // Registra o gerenciamento backend de contas e sua persistência com EF Core.
        // Não adiciona páginas nem endpoints de interface.
        services.AddIdentityCore<IdentityUser<Guid>>()
            .AddEntityFrameworkStores<IdentityDbContext>();

        // Registra IdentityDbContext no contêiner de dependências.
        // O EF Core criará o contexto quando algum serviço precisar dele.
        services.AddDbContext<IdentityDbContext>(options =>
        {
            // Configura o provider PostgreSQL e a connection string do contexto.
            options.UseNpgsql(connectionString);

            // Inclui no modelo do EF Core as entidades de persistência
            // padrão do OpenIddict. Isso não configura usuários ou senhas.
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
