namespace FCG.Domain;

/// <summary>
/// Classe base das entidades do domínio. Uma entidade é identificada pelo seu Id,
/// e não pelos valores dos seus atributos.
/// </summary>
public abstract class Entity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();

    public override bool Equals(object? obj)
    {
        if (obj is not Entity other || other.GetType() != GetType())
            return false;

        return Id == other.Id;
    }

    public override int GetHashCode() => Id.GetHashCode();
}
