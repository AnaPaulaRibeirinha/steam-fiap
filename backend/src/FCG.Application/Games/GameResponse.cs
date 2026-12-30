using FCG.Domain;

namespace FCG.Application;

/// <summary>Game returned by the API.</summary>
public sealed record GameResponse(Guid Id, string Title, string Description, decimal Price, GameCategory Category, DateTimeOffset ReleaseDate, string Slug);
