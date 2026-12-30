using System.Security.Claims;
using FCG.Application;

namespace FCG.Api;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this RouteGroupBuilder api)
    {
        var auth = api.MapGroup("/auth").WithTags("Auth");

        auth.MapPost("/register", async (CreateUserRequest body, IUserService users, CancellationToken ct) =>
        {
            var user = await users.CreateAsync(body, ct);
            return TypedResults.CreatedAtRoute(user, "GetUser", new { id = user.Id });
        }).ValidateBody<CreateUserRequest>().ProducesProblem(409).AllowAnonymous();

        auth.MapPost("/login", (LoginRequest body, IAuthService service, CancellationToken ct) =>
            service.LoginAsync(body, ct))
            .ValidateBody<LoginRequest>().ProducesProblem(401).AllowAnonymous();

        auth.MapGet("/me", (ClaimsPrincipal user, IUserService users, CancellationToken ct) =>
            users.GetByIdAsync(user.GetUserId(), ct))
            .RequireAuthorization().ProducesProblem(401);
    }
}
