using ApiControllers.Api.Data;
using ApiControllers.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiControllers.Api.Repositories;

public sealed class CustomerRepository(ApplicationDbContext dbContext) : ICustomerRepository
{
    public async Task<IReadOnlyList<Customer>> GetAllAsync(
        string? ownerUserId,
        CancellationToken cancellationToken)
    {
        IQueryable<Customer> query = dbContext.Customers.AsNoTracking();
        if (ownerUserId is not null)
        {
            query = query.Where(customer => customer.OwnerUserId == ownerUserId);
        }

        return await query
            .OrderBy(customer => customer.Name)
            .ThenBy(customer => customer.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        dbContext.Customers
            .AsNoTracking()
            .SingleOrDefaultAsync(customer => customer.Id == id, cancellationToken);

    public Task<Customer?> GetTrackedByIdAsync(int id, CancellationToken cancellationToken) =>
        dbContext.Customers
            .SingleOrDefaultAsync(customer => customer.Id == id, cancellationToken);

    public Task<bool> IsOwnerAssignedAsync(
        string ownerUserId,
        int? exceptCustomerId,
        CancellationToken cancellationToken) =>
        dbContext.Customers.AnyAsync(
            customer => customer.OwnerUserId == ownerUserId
                && (exceptCustomerId == null || customer.Id != exceptCustomerId),
            cancellationToken);

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken)
    {
        await dbContext.Customers.AddAsync(customer, cancellationToken);
    }

    public void Remove(Customer customer) => dbContext.Customers.Remove(customer);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
