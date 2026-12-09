using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using FullStack.Api.Data;
using FullStack.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FullStack.Api.Endpoints;

public static class CustomerEndpoints
{
    public static RouteGroupBuilder MapCustomerEndpoints(this RouteGroupBuilder routes)
    {
        routes.MapGet("/", async (
            ClaimsPrincipal principal,
            ApplicationDbContext db) =>
        {
            var query = db.Customers.AsNoTracking();
            if (!CanManageAllCustomers(principal))
            {
                var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId is null)
                {
                    return Results.Unauthorized();
                }

                query = query.Where(customer => customer.OwnerUserId == userId);
            }

            return Results.Ok(await query.OrderBy(customer => customer.Name).ToListAsync());
        }).RequireAuthorization("CustomerAccess");

        routes.MapGet("/{id:int}", async (
            int id,
            ClaimsPrincipal principal,
            ApplicationDbContext db) =>
        {
            var customer = await db.Customers.AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == id);
            if (customer is null || !CanAccessCustomer(principal, customer))
            {
                return Results.NotFound();
            }

            return Results.Ok(customer);
        }).RequireAuthorization("CustomerAccess");

        routes.MapPost("/", async (
            CustomerRequest request,
            ClaimsPrincipal principal,
            ApplicationDbContext db,
            UserManager<IdentityUser> users) =>
        {
            var validationErrors = ValidateCustomer(request);
            if (validationErrors.Count != 0)
            {
                return Results.ValidationProblem(validationErrors);
            }

            var callerId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (callerId is null)
            {
                return Results.Unauthorized();
            }

            var canManageAll = CanManageAllCustomers(principal);
            var ownerId = canManageAll ? request.OwnerUserId ?? callerId : callerId;
            if (!canManageAll && request.OwnerUserId is not null && request.OwnerUserId != callerId)
            {
                return Results.Forbid();
            }

            if (await users.FindByIdAsync(ownerId) is null)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["ownerUserId"] = ["The selected account does not exist."]
                });
            }

            if (await db.Customers.AnyAsync(customer => customer.OwnerUserId == ownerId))
            {
                return Results.Conflict(new { message = "That account already has a customer record." });
            }

            var customer = new Customer
            {
                Name = request.Name.Trim(),
                Email = request.Email.Trim(),
                OwnerUserId = ownerId,
                CreatedAtUtc = DateTime.UtcNow
            };
            db.Customers.Add(customer);
            await db.SaveChangesAsync();

            return Results.Created($"/api/customers/{customer.Id}", customer);
        }).RequireAuthorization("CustomerCreate");

        routes.MapPut("/{id:int}", async (
            int id,
            CustomerRequest request,
            ClaimsPrincipal principal,
            ApplicationDbContext db,
            UserManager<IdentityUser> users) =>
        {
            var validationErrors = ValidateCustomer(request);
            if (validationErrors.Count != 0)
            {
                return Results.ValidationProblem(validationErrors);
            }

            var customer = await db.Customers.FirstOrDefaultAsync(item => item.Id == id);
            if (customer is null || !CanAccessCustomer(principal, customer))
            {
                return Results.NotFound();
            }

            var isAdmin = principal.IsInRole("Admin");
            if (!isAdmin
                && request.OwnerUserId is not null
                && request.OwnerUserId != customer.OwnerUserId)
            {
                return Results.Forbid();
            }

            if (isAdmin && request.OwnerUserId is not null)
            {
                if (await users.FindByIdAsync(request.OwnerUserId) is null)
                {
                    return Results.ValidationProblem(new Dictionary<string, string[]>
                    {
                        ["ownerUserId"] = ["The selected account does not exist."]
                    });
                }

                if (await db.Customers.AnyAsync(item =>
                        item.OwnerUserId == request.OwnerUserId && item.Id != customer.Id))
                {
                    return Results.Conflict(new
                    {
                        message = "That account already has a customer record."
                    });
                }

                customer.OwnerUserId = request.OwnerUserId;
            }

            customer.Name = request.Name.Trim();
            customer.Email = request.Email.Trim();
            await db.SaveChangesAsync();

            return Results.Ok(customer);
        }).RequireAuthorization("CustomerAccess");

        routes.MapDelete("/{id:int}", async (
            int id,
            ApplicationDbContext db) =>
        {
            var customer = await db.Customers.FindAsync(id);
            if (customer is null)
            {
                return Results.NotFound();
            }

            db.Customers.Remove(customer);
            await db.SaveChangesAsync();
            return Results.NoContent();
        }).RequireAuthorization("AdminOnly");

        return routes;
    }

    private static Dictionary<string, string[]> ValidateCustomer(CustomerRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length > 120)
        {
            errors["name"] = ["Name is required and must be 120 characters or fewer."];
        }

        if (string.IsNullOrWhiteSpace(request.Email)
            || request.Email.Trim().Length > 254
            || !new EmailAddressAttribute().IsValid(request.Email))
        {
            errors["email"] = ["Enter a valid email address of 254 characters or fewer."];
        }

        return errors;
    }

    private static bool CanManageAllCustomers(ClaimsPrincipal principal) =>
        principal.IsInRole("Admin") || principal.IsInRole("Staff");

    private static bool CanAccessCustomer(
        ClaimsPrincipal principal,
        Customer customer)
    {
        if (CanManageAllCustomers(principal))
        {
            return true;
        }

        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        return userId is not null && customer.OwnerUserId == userId;
    }
}
