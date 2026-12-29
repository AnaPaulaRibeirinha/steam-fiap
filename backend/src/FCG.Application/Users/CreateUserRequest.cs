using System.ComponentModel.DataAnnotations;

namespace FCG.Application;

/// <summary>Dados para cadastrar um usuário.</summary>
public sealed record CreateUserRequest
{
    /// <example>Player One</example>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(120, ErrorMessage = "O nome deve ter no máximo 120 caracteres.")]
    public required string Name { get; init; }

    /// <example>player@fiap.com.br</example>
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [MaxLength(200, ErrorMessage = "O e-mail deve ter no máximo 200 caracteres.")]
    public required string Email { get; init; }

    /// <summary>Mínimo de 8 caracteres, com letras, números e caracteres especiais.</summary>
    /// <example>Senha@123</example>
    [Required(ErrorMessage = "A senha é obrigatória.")]
    public required string Password { get; init; }
}
