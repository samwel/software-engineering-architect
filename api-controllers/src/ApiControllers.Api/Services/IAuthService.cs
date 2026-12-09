using ApiControllers.Api.Models.Contracts;

namespace ApiControllers.Api.Services;

public interface IAuthService
{
    Task<UserResponse> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken);

    Task<TokenResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken);

    Task<UserResponse?> GetUserAsync(
        string userId,
        CancellationToken cancellationToken);
}
