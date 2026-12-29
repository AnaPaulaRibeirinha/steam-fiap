namespace FCG.Domain;

/// <summary>
/// Exceção lançada quando uma regra de negócio (invariante) do domínio é violada.
/// </summary>
public sealed class DomainException(string message) : Exception(message);
