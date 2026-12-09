namespace ApiControllers.Api.Models.Contracts;

/// <summary>Customer data returned by the API.</summary>
public sealed record CustomerResponse(
    int Id,
    string Name,
    string Email,
    string OwnerUserId,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc);
