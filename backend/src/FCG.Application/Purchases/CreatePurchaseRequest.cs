using System.ComponentModel.DataAnnotations;

namespace FCG.Application;

/// <summary>Payload used to purchase a game.</summary>
public sealed record CreatePurchaseRequest
{
    [Required] public Guid UserId { get; init; }
    [Required] public Guid GameId { get; init; }
}
