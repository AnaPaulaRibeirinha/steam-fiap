namespace FCG.Application;

/// <summary>Nomes das claims emitidas no token. Usados também pela API ao ler o token.</summary>
public static class JwtClaimNames
{
    public const string UserId = "sub";
    public const string Name = "name";
    public const string Email = "email";
    public const string Role = "role";
}
