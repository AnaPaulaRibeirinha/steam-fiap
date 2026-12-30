using System.Security.Claims;
using FCG.Application;

namespace FCG.Api;

public static class PurchaseEndpoints
{
    public sealed record PurchaseBody
    {
        public required Guid GameId { get; init; }
    }

    public static void MapPurchaseEndpoints(this RouteGroupBuilder api)
    {
        var purchases = api.MapGroup("/purchases").WithTags("Purchases").RequireAuthorization();

        purchases.MapGet("/me", (ClaimsPrincipal user, IPurchaseService service, CancellationToken ct) =>
            service.GetByUserAsync(user.GetUserId(), ct));

        purchases.MapGet("/user/{userId:guid}", (Guid userId, IPurchaseService service, CancellationToken ct) =>
            service.GetByUserAsync(userId, ct)).RequireAuthorization(Roles.AdminOnly);

        purchases.MapPost("", async (PurchaseBody body, ClaimsPrincipal user, IPurchaseService service, CancellationToken ct) =>
        {
            if (body.GameId == Guid.Empty)
                return Results.Problem("Informe o identificador do jogo.", statusCode: 400);

            var request = new CreatePurchaseRequest { UserId = user.GetUserId(), GameId = body.GameId };
            var purchase = await service.CreateAsync(request, ct);
            return Results.Created((string?)null, purchase);
        }).Produces<PurchaseResponse>(201).ProducesProblem(400).ProducesProblem(404).ProducesProblem(409);
    }
}
