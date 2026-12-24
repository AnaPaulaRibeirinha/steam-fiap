using FCG.Application;

namespace FCG.Api;

public static class PurchaseEndpoints
{
    public static void MapPurchaseEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/purchases").WithTags("Purchases");
        group.MapGet("/user/{userId:guid}", async (Guid userId, IPurchaseService service, CancellationToken ct) => TypedResults.Ok(await service.GetByUserAsync(userId, ct))).WithSummary("Lista as compras de um usuário");
        group.MapPost("/", async (CreatePurchaseRequest request, IPurchaseService service, CancellationToken ct) => { var purchase = await service.CreateAsync(request, ct); return TypedResults.Created($"/api/purchases/{purchase.Id}", purchase); }).WithSummary("Compra um jogo");
    }
}
