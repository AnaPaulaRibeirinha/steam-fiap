using System.ComponentModel.DataAnnotations;
using FCG.Domain;

namespace FCG.Application;

/// <summary>Dados para o administrador alterar o perfil de acesso de um usuário.</summary>
public sealed record ChangeUserRoleRequest
{
    /// <example>Administrator</example>
    [EnumDataType(typeof(UserRole), ErrorMessage = "Perfil inválido.")]
    public required UserRole Role { get; init; }
}
