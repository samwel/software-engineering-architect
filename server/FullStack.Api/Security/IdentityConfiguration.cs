using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FullStack.Api.Security;

public static class IdentityConfiguration
{
    public static IServiceCollection AddApplicationIdentity(
        this IServiceCollection services,
        string? connectionString)
    {
        services.AddDbContext<Data.ApplicationDbContext>(options =>
            options.UseSqlite(connectionString));

        services
            .AddIdentityApiEndpoints<IdentityUser>(options =>
            {
                options.Password.RequiredLength = 12;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<Data.ApplicationDbContext>();

        services.AddAuthorization(options =>
        {
            options.AddPolicy("CustomerAccess", policy =>
                policy.RequireRole("Admin", "Staff", "Customer"));
            options.AddPolicy("CustomerCreate", policy =>
                policy.RequireRole("Admin", "Customer"));
            options.AddPolicy("AdminOnly", policy =>
                policy.RequireRole("Admin"));
        });

        services.AddCors(options =>
        {
            options.AddPolicy("ReactClient", policy =>
                policy.WithOrigins(
                        "http://localhost:5173",
                        "http://127.0.0.1:5173")
                    .AllowAnyHeader()
                    .AllowAnyMethod());
        });

        return services;
    }
}
