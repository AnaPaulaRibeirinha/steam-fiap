using System.Security.Claims;
using FCG.Application;
using Serilog;

namespace FCG.Api;

public static class RequestLoggingExtensions
{
    /// <summary>
    /// Registra um log estruturado por requisição (método, rota, status e tempo),
    /// incluindo o id do usuário quando a requisição está autenticada.
    /// </summary>
    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app) =>
        app.UseSerilogRequestLogging(options =>
        {
            options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
            {
                var userId = httpContext.User.FindFirstValue(JwtClaimNames.UserId);
                if (userId is not null)
                    diagnosticContext.Set("UserId", userId);
            };
        });
}
