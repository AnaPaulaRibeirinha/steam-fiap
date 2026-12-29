using FCG.Application;
using FCG.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FCG.Infrastructure;

/// <summary>Aplica as migrations pendentes e cria o primeiro administrador.</summary>
public static class DatabaseInitializer
{
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DatabaseInitializer));

        var context = provider.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync(cancellationToken);
        logger.LogInformation("Migrations aplicadas");

        await SeedAdministratorAsync(provider, logger, cancellationToken);
    }

    private static async Task SeedAdministratorAsync(IServiceProvider provider, ILogger logger, CancellationToken cancellationToken)
    {
        var settings = provider.GetRequiredService<IOptions<AdminSeedSettings>>().Value;

        if (string.IsNullOrWhiteSpace(settings.Email) || string.IsNullOrWhiteSpace(settings.Password))
        {
            logger.LogWarning("Seção {Section} não configurada: nenhum administrador inicial foi criado", AdminSeedSettings.SectionName);
            return;
        }

        var repository = provider.GetRequiredService<IUserRepository>();
        if (await repository.AnyAdministratorAsync(cancellationToken))
            return;

        var hasher = provider.GetRequiredService<IPasswordHasher>();

        var name = Name.Create(settings.Name ?? "Administrador");
        var email = Email.Create(settings.Email);
        var password = Password.Create(settings.Password);
        var admin = User.Create(name, email, hasher.Hash(password.Value), UserRole.Administrator);

        await repository.AddAsync(admin, cancellationToken);
        await provider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(cancellationToken);

        logger.LogInformation("Administrador inicial {UserId} criado", admin.Id);
    }
}
