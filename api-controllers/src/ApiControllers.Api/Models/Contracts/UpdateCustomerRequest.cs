using System.ComponentModel.DataAnnotations;

namespace ApiControllers.Api.Models.Contracts;

/// <summary>Payload for updating a customer's editable fields.</summary>
public sealed record UpdateCustomerRequest
{
    /// <summary>Customer's full name.</summary>
    [Required, StringLength(120, MinimumLength = 2)]
    public required string Name { get; init; }

    /// <summary>Customer's contact email address.</summary>
    [Required, EmailAddress, StringLength(254)]
    public required string Email { get; init; }

    /// <summary>
    /// Optional new owner. Only administrators may transfer a record to another account.
    /// </summary>
    [StringLength(450)]
    public string? OwnerUserId { get; init; }
}
