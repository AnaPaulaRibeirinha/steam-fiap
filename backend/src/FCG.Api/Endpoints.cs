using FCG.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FCG.Api;

public static class Endpoints
{
    public static void MapGameEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/games").WithTags("Games");
        group.MapGet("/", async (IGameService service, CancellationToken ct) => TypedResults.Ok(await service.GetAllAsync(ct))).WithSummary("List games");
        group.MapGet("/{id:guid}", async Task<Results<Ok<GameResponse>, NotFound>> (Guid id, IGameService service, CancellationToken ct) => { var game = await service.GetByIdAsync(id, ct); return game is null ? TypedResults.NotFound() : TypedResults.Ok(game); }).WithSummary("Get a game by id");
        group.MapPost("/", async (CreateGameRequest request, IGameService service, CancellationToken ct) => { var game = await service.CreateAsync(request, ct); return TypedResults.Created($"/api/games/{game.Id}", game); }).WithSummary("Create a game");
    }

    public static void MapUserEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/users").WithTags("Users");
        group.MapGet("/", async (IUserService service, CancellationToken ct) => TypedResults.Ok(await service.GetAllAsync(ct))).WithSummary("List users");
        group.MapPost("/", async (CreateUserRequest request, IUserService service, CancellationToken ct) => { var user = await service.CreateAsync(request, ct); return TypedResults.Created($"/api/users/{user.Id}", user); }).WithSummary("Create a user");
    }

    public static void MapPurchaseEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/purchases").WithTags("Purchases");
        group.MapGet("/user/{userId:guid}", async (Guid userId, IPurchaseService service, CancellationToken ct) => TypedResults.Ok(await service.GetByUserAsync(userId, ct))).WithSummary("List purchases by user");
        group.MapPost("/", async (CreatePurchaseRequest request, IPurchaseService service, CancellationToken ct) => { var purchase = await service.CreateAsync(request, ct); return TypedResults.Created($"/api/purchases/{purchase.Id}", purchase); }).WithSummary("Purchase a game");
    }
}
