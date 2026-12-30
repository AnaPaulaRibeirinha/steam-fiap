using System.Text;
using FCG.Application;
using FCG.Domain;
using FCG.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace FCG.Api;

public static class AuthenticationExtensions
{
    private const int MinimumKeyLength = 32;

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
            ?? throw new InvalidOperationException($"Seção '{JwtSettings.SectionName}' não configurada.");

        if (string.IsNullOrWhiteSpace(settings.Key) || settings.Key.Length < MinimumKeyLength)
            throw new InvalidOperationException($"A chave 'Jwt:Key' deve ter pelo menos {MinimumKeyLength} caracteres.");

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                // Mantém os nomes originais das claims (sub, name, role...).
                options.MapInboundClaims = false;
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var principal = context.Principal!;
                        if (!Guid.TryParse(principal.FindFirst(JwtClaimNames.UserId)?.Value, out var id))
                        {
                            context.Fail("Identidade inválida.");
                            return;
                        }

                        var repository = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
                        var user = await repository.GetByIdAsync(id, context.HttpContext.RequestAborted);
                        if (user is not { IsActive: true } || !principal.IsInRole(user.Role.ToString()))
                            context.Fail("Sessão inválida.");
                    }
                };
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = settings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = settings.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1),
                    NameClaimType = JwtClaimNames.Name,
                    RoleClaimType = JwtClaimNames.Role
                };
            });

        services.AddAuthorization(options => options.AddPolicy(Roles.AdminOnly,
            policy => policy.RequireRole(Roles.Administrator)));

        return services;
    }
}
