namespace FCG.Infrastructure;

/// <summary>Configurações do token JWT (seção "Jwt" do appsettings).</summary>
public sealed class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;

    /// <summary>Chave de assinatura (HMAC-SHA256). Mínimo de 32 caracteres. Nunca versionar a chave de produção.</summary>
    public string Key { get; init; } = string.Empty;

    public int ExpirationMinutes { get; init; } = 60;
}
