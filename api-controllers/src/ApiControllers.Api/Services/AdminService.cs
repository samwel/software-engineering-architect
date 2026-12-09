using ApiControllers.Api.Models.Contracts;
using ApiControllers.Api.Security;
using ApiControllers.Api.Services.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ApiControllers.Api.Services;

public sealed class AdminService(
    UserManager<IdentityUser> userManager,
    RoleManager<IdentityRole> roleManager) : IAdminService
{
    public async Task<IReadOnlyList<UserResponse>> GetUsersAsync(
        CancellationToken cancellationToken)
    {
        var users = await userManager.Users
            .OrderBy(user => user.Email)
            .ToListAsync(cancellationToken);

        var responses = new List<UserResponse>(users.Count);
        foreach (var user in users)
        {
            var roles = (await userManager.GetRolesAsync(user)).ToArray();
            responses.Add(new UserResponse(user.Id, user.Email!, roles));
        }

        return responses;
    }

    public async Task<UserResponse?> GetUserAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return null;
        }

        var roles = (await userManager.GetRolesAsync(user)).ToArray();
        return new UserResponse(user.Id, user.Email!, roles);
    }

    public async Task AddRoleAsync(
        string userId,
        string role,
        CancellationToken cancellationToken)
    {
        if (!RoleNames.All.Contains(role, StringComparer.Ordinal))
        {
            throw new IdentityValidationException(new Dictionary<string, string[]>
            {
                ["role"] = ["Role must be Admin, Staff, or Customer."]
            });
        }

        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            throw new ResourceNotFoundException("The account was not found.");
        }

        if (!await roleManager.RoleExistsAsync(role))
        {
            throw new InvalidOperationException($"The configured role '{role}' does not exist.");
        }

        if (await userManager.IsInRoleAsync(user, role))
        {
            return;
        }

        var result = await userManager.AddToRoleAsync(user, role);
        if (!result.Succeeded)
        {
            var errors = result.Errors
                .GroupBy(error => error.Code, StringComparer.Ordinal)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.Description).ToArray(),
                    StringComparer.Ordinal);
            throw new IdentityValidationException(errors);
        }
    }
}
