using System.ComponentModel.DataAnnotations;

namespace FCG.Application;

/// <summary>Dados para o próprio usuário trocar a senha.</summary>
public sealed record ChangePasswordRequest
{
    [Required(ErrorMessage = "A senha atual é obrigatória.")]
    public required string CurrentPassword { get; init; }

    /// <summary>Mínimo de 8 caracteres, com letras, números e caracteres especiais.</summary>
    [Required(ErrorMessage = "A nova senha é obrigatória.")]
    public required string NewPassword { get; init; }
}
