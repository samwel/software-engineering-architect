using ApiControllers.Api.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ApiControllers.Api.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(
        WebApplication app,
        bool applyMigrations,
        CancellationToken cancellationToken = default)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var dbContext = services.GetRequiredService<ApplicationDbContext>();

        if (applyMigrations)
        {
            await dbContext.Database.MigrateAsync(cancellationToken);
        }
        else if (!await dbContext.Database.CanConnectAsync(cancellationToken))
        {
            throw new InvalidOperationException(
                "The database is unavailable. Apply migrations before starting outside Development.");
        }

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var roleName in RoleNames.All)
        {
            if (await roleManager.RoleExistsAsync(roleName))
            {
                continue;
            }

            var result = await roleManager.CreateAsync(new IdentityRole(roleName));
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not create role '{roleName}': {string.Join(", ", result.Errors.Select(error => error.Description))}");
            }
        }

        await InitializeBootstrapAdminAsync(services, app.Configuration);
    }

    private static async Task InitializeBootstrapAdminAsync(
        IServiceProvider services,
        IConfiguration configuration)
    {
        var email = configuration["BootstrapAdmin:Email"];
        var password = configuration["BootstrapAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Set both BootstrapAdmin:Email and BootstrapAdmin:Password to bootstrap an administrator.");
        }

        var users = services.GetRequiredService<UserManager<IdentityUser>>();
        var admin = await users.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new IdentityUser
            {
                UserName = email.Trim(),
                Email = email.Trim(),
                EmailConfirmed = true
            };
            var createResult = await users.CreateAsync(admin, password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not create the bootstrap administrator: {string.Join(", ", createResult.Errors.Select(error => error.Description))}");
            }
        }

        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        if (!await roles.RoleExistsAsync(RoleNames.Admin))
        {
            throw new InvalidOperationException("The Admin role has not been initialized.");
        }

        if (!await users.IsInRoleAsync(admin, RoleNames.Admin))
        {
            var roleResult = await users.AddToRoleAsync(admin, RoleNames.Admin);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not assign the Admin role: {string.Join(", ", roleResult.Errors.Select(error => error.Description))}");
            }
        }
    }
}
