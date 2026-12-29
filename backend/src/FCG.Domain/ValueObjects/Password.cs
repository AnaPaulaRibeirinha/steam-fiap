namespace FCG.Domain;

/// <summary>
/// Value Object que representa uma senha em texto puro e garante a política de senha segura:
/// mínimo de 8 caracteres, com letras, números e caracteres especiais.
/// A senha em texto puro nunca é persistida; apenas o seu hash é guardado no usuário.
/// </summary>
public sealed record Password
{
    public const int MinLength = 8;
    public const int MaxLength = 128;

    public string Value { get; }

    private Password(string value) => Value = value;

    public static Password Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("A senha é obrigatória.");

        if (value.Length < MinLength)
            throw new DomainException($"A senha deve ter no mínimo {MinLength} caracteres.");

        if (value.Length > MaxLength)
            throw new DomainException($"A senha deve ter no máximo {MaxLength} caracteres.");

        if (!value.Any(char.IsLetter))
            throw new DomainException("A senha deve conter pelo menos uma letra.");

        if (!value.Any(char.IsDigit))
            throw new DomainException("A senha deve conter pelo menos um número.");

        if (value.All(char.IsLetterOrDigit))
            throw new DomainException("A senha deve conter pelo menos um caractere especial.");

        return new Password(value);
    }

    // Evita que a senha apareça em logs por engano.
    public override string ToString() => "********";
}
