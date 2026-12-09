namespace FullStack.Api.Models;

public sealed record RegisterRequest(string Email, string Password);

public sealed record CustomerRequest(string Name, string Email, string? OwnerUserId = null);
