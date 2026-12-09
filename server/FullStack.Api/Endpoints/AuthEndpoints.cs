using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using FullStack.Api.Models;
using FullStack.Api.Security;
using Microsoft.AspNetCore.Identity;

namespace FullStack.Api.Endpoints;

public static class AuthEndpoints
{
    public static RouteGroupBuilder MapAuthEndpoints(this RouteGroupBuilder routes)
    {
        routes.MapPost("/register", async (
            RegisterRequest request,
            UserManager<IdentityUser> users) =>
        {
            if (string.IsNullOrWhiteSpace(request.Email)
                || request.Email.Length > 256
                || !new EmailAddressAttribute().IsValid(request.Email))
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["email"] = ["Enter a valid email address of 256 characters or fewer."]
                });
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["password"] = ["Password is required."]
                });
            }

            var user = new IdentityUser
            {
                UserName = request.Email,
                Email = request.Email
            };

            var createResult = await users.CreateAsync(user, request.Password);
            if (!createResult.Succeeded)
            {
                return IdentityValidation.ValidationProblem(createResult.Errors);
            }

            var roleResult = await users.AddToRoleAsync(user, "Customer");
            if (!roleResult.Succeeded)
            {
                var cleanupResult = await users.DeleteAsync(user);
                if (!cleanupResult.Succeeded)
                {
                    return Results.Problem(
                        "The account was created, but its role could not be assigned or the incomplete account removed.",
                        statusCode: 500);
                }

                return IdentityValidation.ValidationProblem(roleResult.Errors);
            }

            return Results.Created("/api/auth/register", new
            {
                userId = user.Id,
                email = user.Email
            });
        });

        routes.MapGet("/me", async (
            ClaimsPrincipal principal,
            UserManager<IdentityUser> users) =>
        {
            var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null)
            {
                return Results.Unauthorized();
            }

            var user = await users.FindByIdAsync(userId);
            if (user is null)
            {
                return Results.Unauthorized();
            }

            return Results.Ok(new
            {
                userId = user.Id,
                email = user.Email,
                roles = await users.GetRolesAsync(user)
            });
        }).RequireAuthorization();

        return routes;
    }
}
