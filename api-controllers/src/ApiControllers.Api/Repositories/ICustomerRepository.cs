using ApiControllers.Api.Models;

namespace ApiControllers.Api.Repositories;

public interface ICustomerRepository
{
    Task<IReadOnlyList<Customer>> GetAllAsync(
        string? ownerUserId,
        CancellationToken cancellationToken);

    Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<Customer?> GetTrackedByIdAsync(int id, CancellationToken cancellationToken);

    Task<bool> IsOwnerAssignedAsync(
        string ownerUserId,
        int? exceptCustomerId,
        CancellationToken cancellationToken);

    Task AddAsync(Customer customer, CancellationToken cancellationToken);

    void Remove(Customer customer);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
