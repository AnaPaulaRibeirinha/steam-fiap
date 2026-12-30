using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace FCG.Domain;

public sealed class Game
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Title { get; init; }
    public required string Slug { get; init; }
    public required string Description { get; init; }
    public decimal Price { get; init; }
    public GameCategory Category { get; init; }
    public DateTimeOffset ReleaseDate { get; init; }
    public bool IsActive { get; init; } = true;

    public static Game Create(string title, string description, decimal price, GameCategory category, DateTimeOffset releaseDate)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Length > 160)
            throw new DomainException("Título inválido.");
        if (string.IsNullOrWhiteSpace(description) || description.Length > 2000)
            throw new DomainException("Descrição inválida.");
        if (price is < 0 or > 999999.99m || decimal.Round(price, 2) != price)
            throw new DomainException("O preço deve estar entre 0 e 999999,99 com até duas casas decimais.");
        if (!Enum.IsDefined(category))
            throw new DomainException("Categoria inválida.");

        var normalized = title.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var letters = normalized.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark);
        var slug = Regex.Replace(string.Concat(letters), @"[^\p{L}\p{Nd}]+", "-").Trim('-');
        if (slug.Length == 0)
            throw new DomainException("O título deve conter letras ou números.");

        return new Game
        {
            Title = title.Trim(), Slug = slug, Description = description.Trim(),
            Price = price, Category = category, ReleaseDate = releaseDate.ToUniversalTime()
        };
    }
}
