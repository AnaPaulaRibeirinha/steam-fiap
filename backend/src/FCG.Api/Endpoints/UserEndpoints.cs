using FCG.Application;

namespace FCG.Api;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/users").WithTags("Users");
        group.MapGet("/", async (IUserService service, CancellationToken ct) => TypedResults.Ok(await service.GetAllAsync(ct))).WithSummary("Lista os usuários");
        group.MapPost("/", async (CreateUserRequest request, IUserService service, CancellationToken ct) => { var user = await service.CreateAsync(request, ct); return TypedResults.Created($"/api/users/{user.Id}", user); }).WithSummary("Cadastra um usuário");
    }
}
