using FCG.Domain;

namespace FCG.Application;

/// <summary>Usuário retornado pela API. Nunca expõe o hash da senha.</summary>
public sealed record UserResponse(Guid Id, string Name, string Email, UserRole Role, bool IsActive, DateTimeOffset CreatedAt, DateTimeOffset? UpdatedAt)
{
    public static UserResponse FromEntity(User user) =>
        new(user.Id, user.Name.Value, user.Email.Value, user.Role, user.IsActive, user.CreatedAt, user.UpdatedAt);
}
