using FCG.Domain;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FCG.Infrastructure;

internal sealed class GameDocument
{
    [BsonId, BsonGuidRepresentation(GuidRepresentation.Standard)]
    public Guid Id { get; init; }
    [BsonElement("title")] public required string Title { get; init; }
    [BsonElement("slug")] public required string Slug { get; init; }
    [BsonElement("description")] public required string Description { get; init; }
    [BsonElement("price"), BsonRepresentation(BsonType.Decimal128)] public decimal Price { get; init; }
    [BsonElement("category"), BsonRepresentation(BsonType.String)] public GameCategory Category { get; init; }
    [BsonElement("releaseDate")] public DateTime ReleaseDate { get; init; }
    [BsonElement("isActive")] public bool IsActive { get; init; }

    public static GameDocument From(Game game) => new()
    {
        Id = game.Id, Title = game.Title, Slug = game.Slug, Description = game.Description,
        Price = game.Price, Category = game.Category, ReleaseDate = game.ReleaseDate.UtcDateTime,
        IsActive = game.IsActive
    };

    public Game ToDomain() => new()
    {
        Id = Id, Title = Title, Slug = Slug, Description = Description,
        Price = Price, Category = Category, ReleaseDate = new DateTimeOffset(ReleaseDate, TimeSpan.Zero),
        IsActive = IsActive
    };
}
