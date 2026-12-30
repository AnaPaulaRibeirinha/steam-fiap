using Microsoft.Extensions.DependencyInjection;

namespace FCG.Application;

/// <summary>Registra os serviços (casos de uso) da camada de Aplicação.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IGameService, GameService>();
        services.AddScoped<IPurchaseService, PurchaseService>();

        return services;
    }
}
