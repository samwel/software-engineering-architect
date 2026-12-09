using System.ComponentModel.DataAnnotations;

namespace ApiControllers.Api.Models.Contracts;

/// <summary>Credentials for creating a customer account.</summary>
public sealed record RegisterRequest
{
    /// <summary>Account email address.</summary>
    [Required, EmailAddress, StringLength(256)]
    public required string Email { get; init; }

    /// <summary>Password for the new account; identity policy requires at least 12 characters.</summary>
    [Required, StringLength(128, MinimumLength = 12)]
    public required string Password { get; init; }
}
