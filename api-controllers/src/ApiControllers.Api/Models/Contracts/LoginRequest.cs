using System.ComponentModel.DataAnnotations;

namespace ApiControllers.Api.Models.Contracts;

/// <summary>Credentials for requesting an access token.</summary>
public sealed record LoginRequest
{
    /// <summary>Account email address.</summary>
    [Required, EmailAddress, StringLength(256)]
    public required string Email { get; init; }

    /// <summary>Account password.</summary>
    [Required, StringLength(128)]
    public required string Password { get; init; }
}
