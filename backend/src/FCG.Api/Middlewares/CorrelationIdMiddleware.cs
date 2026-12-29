using System.Text.RegularExpressions;
using Serilog.Context;

namespace FCG.Api;

/// <summary>
/// Garante que toda requisição tenha um Correlation ID (recebido no header ou gerado),
/// devolve o valor no header da resposta e o inclui em todos os logs da requisição.
/// </summary>
public sealed partial class CorrelationIdMiddleware(RequestDelegate next)
{
    public const string HeaderName = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = GetOrCreateCorrelationId(context);

        context.Items[HeaderName] = correlationId;
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await next(context);
        }
    }

    // O valor vem do cliente: só é aceito se for curto e seguro (letras, números, '-' e '_'),
    // para não permitir textos enormes ou quebras de linha nos logs. Caso contrário, gera um novo.
    private static string GetOrCreateCorrelationId(HttpContext context)
    {
        var received = context.Request.Headers[HeaderName].ToString();

        return ValidCorrelationId().IsMatch(received)
            ? received
            : Guid.NewGuid().ToString();
    }

    [GeneratedRegex("^[a-zA-Z0-9_-]{1,64}$")]
    private static partial Regex ValidCorrelationId();
}
