using ApiControllers.Api.Models;
using ApiControllers.Api.Models.Contracts;
using ApiControllers.Api.Repositories;
using ApiControllers.Api.Services.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace ApiControllers.Api.Services;

public sealed class CustomerService(
    ICustomerRepository customerRepository,
    UserManager<IdentityUser> userManager) : ICustomerService
{
    public async Task<IReadOnlyList<CustomerResponse>> GetAllAsync(
        string callerUserId,
        bool canManageAll,
        CancellationToken cancellationToken)
    {
        var ownerUserId = canManageAll ? null : callerUserId;
        var customers = await customerRepository.GetAllAsync(ownerUserId, cancellationToken);
        return customers.Select(ToResponse).ToArray();
    }

    public async Task<CustomerResponse> GetByIdAsync(
        int id,
        string callerUserId,
        bool canManageAll,
        CancellationToken cancellationToken)
    {
        var customer = await customerRepository.GetByIdAsync(id, cancellationToken);
        if (customer is null || (!canManageAll && customer.OwnerUserId != callerUserId))
        {
            throw new ResourceNotFoundException("The customer was not found.");
        }

        return ToResponse(customer);
    }

    public async Task<CustomerResponse> CreateAsync(
        CreateCustomerRequest request,
        string callerUserId,
        bool isAdmin,
        CancellationToken cancellationToken)
    {
        var ownerUserId = isAdmin ? request.OwnerUserId ?? callerUserId : callerUserId;
        if (!isAdmin && request.OwnerUserId is not null && request.OwnerUserId != callerUserId)
        {
            throw new AccessDeniedException("Only administrators can create a customer for another account.");
        }

        if (await userManager.FindByIdAsync(ownerUserId) is null)
        {
            throw new IdentityValidationException(new Dictionary<string, string[]>
            {
                ["ownerUserId"] = ["The selected account does not exist."]
            });
        }

        if (await customerRepository.IsOwnerAssignedAsync(ownerUserId, null, cancellationToken))
        {
            throw new ResourceConflictException("That account already has a customer record.");
        }

        var now = DateTimeOffset.UtcNow;
        var customer = new Customer
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            OwnerUserId = ownerUserId,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        await customerRepository.AddAsync(customer, cancellationToken);
        await customerRepository.SaveChangesAsync(cancellationToken);
        return ToResponse(customer);
    }

    public async Task<CustomerResponse> UpdateAsync(
        int id,
        UpdateCustomerRequest request,
        string callerUserId,
        bool canManageAll,
        bool isAdmin,
        CancellationToken cancellationToken)
    {
        var customer = await customerRepository.GetTrackedByIdAsync(id, cancellationToken);
        if (customer is null || (!canManageAll && customer.OwnerUserId != callerUserId))
        {
            throw new ResourceNotFoundException("The customer was not found.");
        }

        if (!isAdmin
            && request.OwnerUserId is not null
            && request.OwnerUserId != customer.OwnerUserId)
        {
            throw new AccessDeniedException("Only administrators can transfer a customer record.");
        }

        if (isAdmin && request.OwnerUserId is not null)
        {
            if (await userManager.FindByIdAsync(request.OwnerUserId) is null)
            {
                throw new IdentityValidationException(new Dictionary<string, string[]>
                {
                    ["ownerUserId"] = ["The selected account does not exist."]
                });
            }

            if (await customerRepository.IsOwnerAssignedAsync(
                    request.OwnerUserId,
                    id,
                    cancellationToken))
            {
                throw new ResourceConflictException("That account already has a customer record.");
            }

            customer.OwnerUserId = request.OwnerUserId;
        }

        customer.Name = request.Name.Trim();
        customer.Email = request.Email.Trim();
        customer.UpdatedAtUtc = DateTimeOffset.UtcNow;
        await customerRepository.SaveChangesAsync(cancellationToken);
        return ToResponse(customer);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var customer = await customerRepository.GetTrackedByIdAsync(id, cancellationToken);
        if (customer is null)
        {
            throw new ResourceNotFoundException("The customer was not found.");
        }

        customerRepository.Remove(customer);
        await customerRepository.SaveChangesAsync(cancellationToken);
    }

    private static CustomerResponse ToResponse(Customer customer) =>
        new(
            customer.Id,
            customer.Name,
            customer.Email,
            customer.OwnerUserId,
            customer.CreatedAtUtc,
            customer.UpdatedAtUtc);
}
