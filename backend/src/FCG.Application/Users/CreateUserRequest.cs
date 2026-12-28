using System.ComponentModel.DataAnnotations;

namespace FCG.Application;

/// <summary>Payload used to create a user.</summary>
public sealed record CreateUserRequest
{
    [Required, MaxLength(120)] public required string Name { get; init; }
    [Required, EmailAddress, MaxLength(200)] public required string Email { get; init; }
}
