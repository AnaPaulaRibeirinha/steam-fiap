namespace FCG.Application;

/// <summary>Token de acesso emitido no login.</summary>
public sealed record LoginResponse(string AccessToken, string TokenType, DateTimeOffset ExpiresAt, UserResponse User);
