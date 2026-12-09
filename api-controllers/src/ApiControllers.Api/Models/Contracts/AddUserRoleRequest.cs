using System.ComponentModel.DataAnnotations;

namespace ApiControllers.Api.Models.Contracts;

/// <summary>Role to add to an existing account.</summary>
public sealed record AddUserRoleRequest
{
    /// <summary>One of Admin, Staff, or Customer.</summary>
    [Required, StringLength(32)]
    public required string Role { get; init; }
}
