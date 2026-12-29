using FCG.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FCG.Api;

/// <summary>Compras e biblioteca de jogos.</summary>
/// <remarks>Convertido do Minimal API sem mudar regras. A evolução fica para a task de Biblioteca.</remarks>
[ApiController]
[Route("api/purchases")]
[Authorize]
[Produces("application/json")]
public sealed class PurchasesController(IPurchaseService purchaseService) : ControllerBase
{
    /// <summary>Lista as compras de um usuário.</summary>
    [HttpGet("user/{userId:guid}")]
    [ProducesResponseType(typeof(IReadOnlyList<PurchaseResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<PurchaseResponse>>> GetByUser(Guid userId, CancellationToken cancellationToken)
    {
        if (!User.CanAccessUser(userId))
            return Forbid();

        return Ok(await purchaseService.GetByUserAsync(userId, cancellationToken));
    }

    /// <summary>Compra um jogo.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(PurchaseResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PurchaseResponse>> Create([FromBody] CreatePurchaseRequest request, CancellationToken cancellationToken)
    {
        if (!User.CanAccessUser(request.UserId))
            return Forbid();

        var purchase = await purchaseService.CreateAsync(request, cancellationToken);
        return Created($"/api/purchases/{purchase.Id}", purchase);
    }
}
