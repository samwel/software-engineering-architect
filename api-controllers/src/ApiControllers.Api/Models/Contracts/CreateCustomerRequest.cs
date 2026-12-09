using System.ComponentModel.DataAnnotations;

namespace ApiControllers.Api.Models.Contracts;

/// <summary>Payload for creating a customer record.</summary>
public sealed record CreateCustomerRequest
{
    /// <summary>Customer's full name.</summary>
    [Required, StringLength(120, MinimumLength = 2)]
    public required string Name { get; init; }

    /// <summary>Customer's contact email address.</summary>
    [Required, EmailAddress, StringLength(254)]
    public required string Email { get; init; }

    /// <summary>
    /// Optional account owner. Only administrators may create a record for another account.
    /// </summary>
    [StringLength(450)]
    public string? OwnerUserId { get; init; }
}
