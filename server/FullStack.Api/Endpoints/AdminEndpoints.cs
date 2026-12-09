using FullStack.Api.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FullStack.Api.Endpoints;

public static class AdminEndpoints
{
    public static RouteGroupBuilder MapAdminEndpoints(this RouteGroupBuilder routes)
    {
        routes.MapGet("/users", async (UserManager<IdentityUser> users) =>
        {
            var result = new List<object>();
            foreach (var user in await users.Users.OrderBy(user => user.Email).ToListAsync())
            {
                result.Add(new
                {
                    userId = user.Id,
                    email = user.Email,
                    roles = await users.GetRolesAsync(user)
                });
            }

            return Results.Ok(result);
        }).RequireAuthorization("AdminOnly");

        routes.MapPut("/users/{userId}/roles/{role}", async (
            string userId,
            string role,
            UserManager<IdentityUser> users,
            RoleManager<IdentityRole> roles) =>
        {
            if (role is not ("Admin" or "Staff" or "Customer"))
            {
                return Results.BadRequest(new
                {
                    message = "The requested role is not supported."
                });
            }

            var user = await users.FindByIdAsync(userId);
            if (user is null)
            {
                return Results.NotFound();
            }

            if (!await roles.RoleExistsAsync(role))
            {
                return Results.Problem(
                    "The role has not been initialized.",
                    statusCode: 500);
            }

            if (!await users.IsInRoleAsync(user, role))
            {
                var result = await users.AddToRoleAsync(user, role);
                if (!result.Succeeded)
                {
                    return IdentityValidation.ValidationProblem(result.Errors);
                }
            }

            return Results.NoContent();
        }).RequireAuthorization("AdminOnly");

        return routes;
    }
}
