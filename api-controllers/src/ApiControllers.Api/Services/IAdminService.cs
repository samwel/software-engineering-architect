using ApiControllers.Api.Models.Contracts;

namespace ApiControllers.Api.Services;

public interface IAdminService
{
    Task<IReadOnlyList<UserResponse>> GetUsersAsync(CancellationToken cancellationToken);

    Task<UserResponse?> GetUserAsync(string userId, CancellationToken cancellationToken);

    Task AddRoleAsync(
        string userId,
        string role,
        CancellationToken cancellationToken);
}
