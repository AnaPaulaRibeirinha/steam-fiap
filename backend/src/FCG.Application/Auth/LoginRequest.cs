using System.ComponentModel.DataAnnotations;

namespace FCG.Application;

/// <summary>Credenciais para autenticação.</summary>
public sealed record LoginRequest
{
    /// <example>player@fiap.com.br</example>
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    public required string Email { get; init; }

    /// <example>Senha@123</example>
    [Required(ErrorMessage = "A senha é obrigatória.")]
    public required string Password { get; init; }
}
