using FCG.Application;

namespace FCG.Api;

public static class GameEndpoints
{
    public static void MapGameEndpoints(this RouteGroupBuilder api)
    {
        var games = api.MapGroup("/games").WithTags("Games");
        games.MapGet("", (IGameService service, CancellationToken ct) => service.GetAllAsync(ct))
            .AllowAnonymous();

        games.MapGet("/{id:guid}", async (Guid id, IGameService service, CancellationToken ct) =>
        {
            var game = await service.GetByIdAsync(id, ct);
            return game is null ? Results.NotFound() : Results.Ok(game);
        }).WithName("GetGame").Produces<GameResponse>().ProducesProblem(404).AllowAnonymous();

        games.MapPost("", async (CreateGameRequest body, IGameService service, CancellationToken ct) =>
        {
            var game = await service.CreateAsync(body, ct);
            return TypedResults.CreatedAtRoute(game, "GetGame", new { id = game.Id });
        }).ValidateBody<CreateGameRequest>().RequireAuthorization(Roles.AdminOnly).ProducesProblem(403).ProducesProblem(409);

        games.MapDelete("/{id:guid}", async (Guid id, IGameService service, CancellationToken ct) =>
        {
            await service.DeactivateAsync(id, ct);
            return TypedResults.NoContent();
        }).RequireAuthorization(Roles.AdminOnly).ProducesProblem(404);
    }
}
