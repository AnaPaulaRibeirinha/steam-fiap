namespace FCG.Application;

/// <summary>Token emitido e a data em que ele expira.</summary>
public sealed record AccessToken(string Token, DateTimeOffset ExpiresAt);
