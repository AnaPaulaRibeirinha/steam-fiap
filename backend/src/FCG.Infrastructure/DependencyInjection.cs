using MongoDB.Driver;
using FCG.Application;
using FCG.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FCG.Infrastructure;

/// <summary>Registra banco de dados, repositórios e serviços técnicos da camada de Infraestrutura.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não configurada.");

        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IUserRepository, UserRepository>();

        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.Configure<AdminSeedSettings>(configuration.GetSection(AdminSeedSettings.SectionName));
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        var catalog = new MongoUrl(configuration.GetConnectionString("MongoDb")
            ?? throw new InvalidOperationException("Configure ConnectionStrings__MongoDb."));
        if (string.IsNullOrWhiteSpace(catalog.DatabaseName))
            throw new InvalidOperationException("Informe o banco na URI do MongoDB.");

        services.AddSingleton<IMongoClient>(_ => new MongoClient(catalog));
        services.AddSingleton(provider => provider.GetRequiredService<IMongoClient>()
            .GetDatabase(catalog.DatabaseName).GetCollection<GameDocument>("games"));
        services.AddScoped<IGameRepository, MongoGameRepository>();
        services.AddScoped<IPurchaseRepository, PurchaseRepository>();

        return services;
    }
}
