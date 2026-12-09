using ApiControllers.Api.Models.Contracts;
using ApiControllers.Api.Security;
using ApiControllers.Api.Services.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace ApiControllers.Api.Services;

public sealed class AuthService(
    UserManager<IdentityUser> userManager,
    SignInManager<IdentityUser> signInManager,
    ITokenService tokenService) : IAuthService
{
    public async Task<UserResponse> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        if (await userManager.FindByEmailAsync(email) is not null)
        {
            throw new ResourceConflictException("An account with that email already exists.");
        }

        var user = new IdentityUser
        {
            UserName = email,
            Email = email
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            ThrowIdentityErrors(createResult.Errors);
        }

        var roleResult = await userManager.AddToRoleAsync(user, RoleNames.Customer);
        if (!roleResult.Succeeded)
        {
            var cleanupResult = await userManager.DeleteAsync(user);
            if (!cleanupResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "The account was created but could not be assigned its default role or removed.");
            }

            ThrowIdentityErrors(roleResult.Errors);
        }

        return new UserResponse(user.Id, user.Email!, [RoleNames.Customer]);
    }

    public async Task<TokenResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null)
        {
            throw new AuthenticationFailedException();
        }

        var signInResult = await signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: true);
        if (!signInResult.Succeeded)
        {
            throw new AuthenticationFailedException();
        }

        var roles = (await userManager.GetRolesAsync(user)).ToArray();
        return tokenService.CreateAccessToken(user, roles);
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

    private static void ThrowIdentityErrors(IEnumerable<IdentityError> identityErrors)
    {
        var errors = identityErrors
            .GroupBy(error => error.Code, StringComparer.Ordinal)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.Description).ToArray(),
                StringComparer.Ordinal);

        if (errors.Keys.Any(code => code is "DuplicateEmail" or "DuplicateUserName"))
        {
            throw new ResourceConflictException("An account with that email already exists.");
        }

        throw new IdentityValidationException(errors);
    }
}
