using System.Text.RegularExpressions;

namespace FCG.Domain;

/// <summary>
/// Value Object que garante que o e-mail sempre está em um formato válido.
/// É imutável e comparado pelo valor.
/// </summary>
public sealed partial record Email
{
    public const int MaxLength = 200;

    public string Value { get; }

    private Email(string value) => Value = value;

    public static Email Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("O e-mail é obrigatório.");

        var normalized = value.Trim().ToLowerInvariant();

        if (normalized.Length > MaxLength)
            throw new DomainException($"O e-mail deve ter no máximo {MaxLength} caracteres.");

        if (!EmailRegex().IsMatch(normalized))
            throw new DomainException("O e-mail informado é inválido.");

        return new Email(normalized);
    }

    public override string ToString() => Value;

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();
}
