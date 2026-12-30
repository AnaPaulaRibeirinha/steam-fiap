using System.Security.Claims;
using FCG.Application;

namespace FCG.Api;

public static class UserEndpoints
{
    public sealed record StatusRequest
    {
        public required bool IsActive { get; init; }
    }

    public static void MapUserEndpoints(this RouteGroupBuilder api)
    {
        var users = api.MapGroup("/users").WithTags("Users").RequireAuthorization();

        users.MapGet("/{id:guid}", async (Guid id, ClaimsPrincipal user, IUserService service, CancellationToken ct) =>
        {
            if (!user.CanAccessUser(id))
                return Results.Forbid();

            return Results.Ok(await service.GetByIdAsync(id, ct));
        }).WithName("GetUser").Produces<UserResponse>().ProducesProblem(403).ProducesProblem(404);

        users.MapPut("/me", (UpdateUserRequest body, ClaimsPrincipal user, IUserService service, CancellationToken ct) =>
            service.UpdateAsync(user.GetUserId(), body, ct))
            .ValidateBody<UpdateUserRequest>().ProducesProblem(409);

        users.MapPut("/me/password", async (ChangePasswordRequest body, ClaimsPrincipal user, IUserService service, CancellationToken ct) =>
        {
            await service.ChangePasswordAsync(user.GetUserId(), body, ct);
            return TypedResults.NoContent();
        }).ValidateBody<ChangePasswordRequest>();

        var admin = users.MapGroup("").RequireAuthorization(Roles.AdminOnly);
        admin.MapGet("", (IUserService service, CancellationToken ct) => service.GetAllAsync(ct));

        admin.MapPut("/{id:guid}", (Guid id, UpdateUserRequest body, IUserService service, CancellationToken ct) =>
            service.UpdateAsync(id, body, ct))
            .ValidateBody<UpdateUserRequest>().ProducesProblem(404).ProducesProblem(409);

        admin.MapPatch("/{id:guid}/role", (Guid id, ChangeUserRoleRequest body, IUserService service, CancellationToken ct) =>
            service.ChangeRoleAsync(id, body.Role, ct))
            .ValidateBody<ChangeUserRoleRequest>().ProducesProblem(404);

        admin.MapPatch("/{id:guid}/status", (Guid id, StatusRequest body, IUserService service, CancellationToken ct) =>
            body.IsActive ? service.ActivateAsync(id, ct) : service.DeactivateAsync(id, ct))
            .ProducesProblem(400).ProducesProblem(404);
    }
}
