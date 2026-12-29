namespace FCG.Infrastructure;

/// <summary>
/// dados do primeiro administrador, criado na inicialização se ainda não existir nenhum.
/// em prod, definir via .env ou user-secrets, nunca no código
/// </summary>
public sealed class AdminSeedSettings
{
    public const string SectionName = "AdminSeed";

    public string? Name { get; init; }
    public string? Email { get; init; }
    public string? Password { get; init; }
}
