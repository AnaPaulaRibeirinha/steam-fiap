namespace FCG.Application;

/// <summary>User returned by the API.</summary>
public sealed record UserResponse(Guid Id, string Name, string Email, DateTimeOffset CreatedAt);
