namespace FCG.Domain;

/// <summary>
/// Agregado Usuário. Protege as regras de cadastro, perfil de acesso e ativação.
/// </summary>
public sealed class User : Entity
{
    public Name Name { get; private set; } = null!;
    public Email Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    // Construtor usado pelo EF Core.
    private User() { }

    private User(Name name, Email email, string passwordHash, UserRole role)
    {
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
        IsActive = true;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>Cria um usuário. Todo novo cadastro nasce com o perfil <see cref="UserRole.User"/>.</summary>
    public static User Create(Name name, Email email, string passwordHash, UserRole role = UserRole.User)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(email);
        EnsurePasswordHash(passwordHash);
        EnsureValidRole(role);

        return new User(name, email, passwordHash, role);
    }

    public void UpdateProfile(Name name, Email email)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(email);

        Name = name;
        Email = email;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void ChangePassword(string newPasswordHash)
    {
        EnsurePasswordHash(newPasswordHash);

        PasswordHash = newPasswordHash;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void ChangeRole(UserRole role)
    {
        EnsureValidRole(role);

        Role = role;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("O usuário já está desativado.");

        IsActive = false;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Activate()
    {
        if (IsActive)
            throw new DomainException("O usuário já está ativo.");

        IsActive = true;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private static void EnsurePasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("O hash da senha é obrigatório.");
    }

    private static void EnsureValidRole(UserRole role)
    {
        if (!Enum.IsDefined(role))
            throw new DomainException("Perfil de acesso inválido.");
    }
}
