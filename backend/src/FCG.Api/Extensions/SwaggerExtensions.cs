using Microsoft.OpenApi.Models;

namespace FCG.Api;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "FIAP Cloud Games API",
                Version = "v1",
                Description = "API de usuários, autenticação e biblioteca de jogos da FIAP Cloud Games (Tech Challenge - Fase 1)."
            });

            // Botão "Authorize" no Swagger para enviar o token JWT.
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Cole aqui o token retornado em POST /api/auth/login."
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    },
                    Array.Empty<string>()
                }
            });

            // Comentários /// dos controllers e DTOs.
            foreach (var xmlFile in Directory.GetFiles(AppContext.BaseDirectory, "FCG.*.xml"))
                options.IncludeXmlComments(xmlFile);
        });

        return services;
    }
}
