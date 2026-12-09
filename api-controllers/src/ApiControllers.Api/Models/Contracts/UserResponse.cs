namespace ApiControllers.Api.Models.Contracts;

/// <summary>Public account information returned by authentication and administration APIs.</summary>
public sealed record UserResponse(
    string UserId,
    string Email,
    IReadOnlyList<string> Roles);
