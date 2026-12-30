using System.ComponentModel.DataAnnotations;
using FCG.Domain;

namespace FCG.Application;

/// <summary>Payload used to create a game.</summary>
public sealed record CreateGameRequest
{
    [Required, MaxLength(160)] public required string Title { get; init; }
    [Required, MaxLength(2000)] public required string Description { get; init; }
    [Range(0, 999999.99)] public decimal Price { get; init; }
    [EnumDataType(typeof(GameCategory))] public GameCategory Category { get; init; }
    public DateTimeOffset ReleaseDate { get; init; }
}
