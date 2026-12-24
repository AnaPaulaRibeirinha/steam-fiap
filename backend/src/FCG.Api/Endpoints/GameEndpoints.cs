using FCG.Application;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FCG.Api;

public static class GameEndpoints
{
    public static void MapGameEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/games").WithTags("Games");
        group.MapGet("/", async (IGameService service, CancellationToken ct) => TypedResults.Ok(await service.GetAllAsync(ct))).WithSummary("Lista os jogos");
        group.MapGet("/{id:guid}", async Task<Results<Ok<GameResponse>, NotFound>> (Guid id, IGameService service, CancellationToken ct) => { var game = await service.GetByIdAsync(id, ct); return game is null ? TypedResults.NotFound() : TypedResults.Ok(game); }).WithSummary("Busca um jogo pelo id");
        group.MapPost("/", async (CreateGameRequest request, IGameService service, CancellationToken ct) => { var game = await service.CreateAsync(request, ct); return TypedResults.Created($"/api/games/{game.Id}", game); }).WithSummary("Cadastra um jogo");
    }
}
