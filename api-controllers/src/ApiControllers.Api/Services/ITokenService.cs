using ApiControllers.Api.Models.Contracts;
using Microsoft.AspNetCore.Identity;

namespace ApiControllers.Api.Services;

public interface ITokenService
{
    TokenResponse CreateAccessToken(
        IdentityUser user,
        IReadOnlyList<string> roles);
}
