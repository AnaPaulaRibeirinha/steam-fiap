using System.Security.Claims;
using FCG.Application;

namespace FCG.Api;

public static class ClaimsPrincipalExtensions
{
    /// <summary>Id do usuário autenticado, lido da claim "sub" do token.</summary>
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue(JwtClaimNames.UserId);
        return Guid.TryParse(value, out var id)
            ? id
            : throw new InvalidOperationException("O token não contém o identificador do usuário.");
    }

    /// <summary>O usuário autenticado é administrador ou é o dono do recurso.</summary>
    public static bool CanAccessUser(this ClaimsPrincipal principal, Guid userId) =>
        principal.IsInRole(Roles.Administrator) || principal.GetUserId() == userId;
}
