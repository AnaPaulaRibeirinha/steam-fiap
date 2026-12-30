using System.ComponentModel.DataAnnotations;

namespace FCG.Api;

public static class EndpointExtensions
{
    public static void MapApiEndpoints(this WebApplication app)
    {
        var api = app.MapGroup("/api/v1");
        api.MapAuthEndpoints();
        api.MapUserEndpoints();
        api.MapGameEndpoints();
        api.MapPurchaseEndpoints();
    }

    // Minimal API no .NET 8 não executa Data Annotations automaticamente.
    public static RouteHandlerBuilder ValidateBody<T>(this RouteHandlerBuilder endpoint) where T : class =>
        endpoint.ProducesValidationProblem().AddEndpointFilter(async (context, next) =>
        {
            var body = context.Arguments.OfType<T>().Single();
            var errors = new List<ValidationResult>();
            if (Validator.TryValidateObject(body, new ValidationContext(body), errors, true))
                return await next(context);

            return Results.ValidationProblem(errors
                .SelectMany(error => error.MemberNames.DefaultIfEmpty(""),
                    (error, field) => new { field, message = error.ErrorMessage ?? "Valor inválido." })
                .GroupBy(error => error.field)
                .ToDictionary(group => group.Key, group => group.Select(error => error.message).ToArray()));
        });
}
