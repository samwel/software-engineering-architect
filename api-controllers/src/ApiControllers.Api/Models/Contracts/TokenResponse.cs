namespace ApiControllers.Api.Models.Contracts;

/// <summary>Short-lived bearer access token and its authenticated account.</summary>
public sealed record TokenResponse(
    string AccessToken,
    string TokenType,
    DateTimeOffset ExpiresAtUtc,
    UserResponse User);
