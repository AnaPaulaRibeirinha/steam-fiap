using System.ComponentModel.DataAnnotations;
using FCG.Domain;

namespace FCG.Application;

/// <summary>Payload used to create a game.</summary>
public sealed record CreateGameRequest
{
    [Required, MaxLength(160)] public required string Title { get; init; }
    [Required, MaxLength(2000)] public required string Description { get; init; }
    [Range(0.01, 999999.99)] public decimal Price { get; init; }
    public GameCategory Category { get; init; }
    public DateTimeOffset ReleaseDate { get; init; }
}

/// <summary>Game returned by the API.</summary>
public sealed record GameResponse(Guid Id, string Title, string Description, decimal Price, GameCategory Category, DateTimeOffset ReleaseDate);
/// <summary>Payload used to create a user.</summary>
public sealed record CreateUserRequest
{
    [Required, MaxLength(120)] public required string Name { get; init; }
    [Required, EmailAddress, MaxLength(200)] public required string Email { get; init; }
}
/// <summary>User returned by the API.</summary>
public sealed record UserResponse(Guid Id, string Name, string Email, DateTimeOffset CreatedAt);
/// <summary>Payload used to purchase a game.</summary>
public sealed record CreatePurchaseRequest
{
    [Required] public Guid UserId { get; init; }
    [Required] public Guid GameId { get; init; }
}
/// <summary>Purchase returned by the API.</summary>
public sealed record PurchaseResponse(Guid Id, Guid UserId, Guid GameId, decimal Amount, DateTimeOffset PurchasedAt);

public interface IGameService { Task<IReadOnlyList<GameResponse>> GetAllAsync(CancellationToken cancellationToken); Task<GameResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken); Task<GameResponse> CreateAsync(CreateGameRequest request, CancellationToken cancellationToken); }
public interface IUserService { Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken cancellationToken); Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken); }
public interface IPurchaseService { Task<PurchaseResponse> CreateAsync(CreatePurchaseRequest request, CancellationToken cancellationToken); Task<IReadOnlyList<PurchaseResponse>> GetByUserAsync(Guid userId, CancellationToken cancellationToken); }
