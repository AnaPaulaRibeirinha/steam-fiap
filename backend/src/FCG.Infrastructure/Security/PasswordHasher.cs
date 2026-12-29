using FCG.Application;
using FCG.Domain;
using Microsoft.AspNetCore.Identity;

namespace FCG.Infrastructure;

/// <summary>
/// Hash de senha com PBKDF2 (HMAC-SHA512, salt aleatório e várias iterações),
/// usando o PasswordHasher do ASP.NET Core Identity.
/// </summary>
public sealed class PasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(null!, password);

    public bool Verify(string passwordHash, string password) =>
        _hasher.VerifyHashedPassword(null!, passwordHash, password) != PasswordVerificationResult.Failed;
}
