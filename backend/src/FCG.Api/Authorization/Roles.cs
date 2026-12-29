using FCG.Domain;

namespace FCG.Api;

/// <summary>Nomes dos perfis usados em [Authorize(Roles = ...)].</summary>
public static class Roles
{
    public const string Administrator = nameof(UserRole.Administrator);
}
