using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Mantisse.Identity.Infrastructure.Persistence;

/// <summary>
/// Contexto EF Core da infraestrutura compartilhada de identidade.
/// Inclui o modelo de contas do ASP.NET Core Identity, sem papéis globais.
/// As entidades OpenIddict são registradas por UseOpenIddict() na configuração do contexto.
/// </summary>
public sealed class IdentityDbContext
    : IdentityUserContext<IdentityUser<Guid>, Guid>
{
    public IdentityDbContext(
        DbContextOptions<IdentityDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Mantém o mapeamento padrão das entidades do ASP.NET Core Identity.
        base.OnModelCreating(builder);

        builder.Entity<IdentityUser<Guid>>(user =>
        {
            // A conta precisa ter e-mail e e-mail normalizado.
            user.Property(identity => identity.Email).IsRequired();
            user.Property(identity => identity.NormalizedEmail).IsRequired();

            // Impede e-mails normalizados duplicados diretamente no banco.
            user.HasIndex(identity => identity.NormalizedEmail).IsUnique();
        });
    }
}