namespace FCG.Domain;

/// <summary>
/// Value Object que garante que o nome do usuário é obrigatório e respeita o tamanho máximo.
/// </summary>
public sealed record Name
{
    public const int MaxLength = 120;

    public string Value { get; }

    private Name(string value) => Value = value;

    public static Name Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("O nome é obrigatório.");

        var trimmed = value.Trim();

        if (trimmed.Length > MaxLength)
            throw new DomainException($"O nome deve ter no máximo {MaxLength} caracteres.");

        return new Name(trimmed);
    }

    public override string ToString() => Value;
}
