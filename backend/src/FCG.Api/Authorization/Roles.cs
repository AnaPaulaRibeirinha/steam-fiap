using FCG.Domain;

namespace FCG.Api;

/// <summary>Nomes dos perfis e políticas.</summary>
public static class Roles
{
    public const string AdminOnly = "AdminOnly";
    public const string Administrator = nameof(UserRole.Administrator);
}
