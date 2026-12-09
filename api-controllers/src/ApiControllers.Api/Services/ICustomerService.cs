using ApiControllers.Api.Models.Contracts;

namespace ApiControllers.Api.Services;

public interface ICustomerService
{
    Task<IReadOnlyList<CustomerResponse>> GetAllAsync(
        string callerUserId,
        bool canManageAll,
        CancellationToken cancellationToken);

    Task<CustomerResponse> GetByIdAsync(
        int id,
        string callerUserId,
        bool canManageAll,
        CancellationToken cancellationToken);

    Task<CustomerResponse> CreateAsync(
        CreateCustomerRequest request,
        string callerUserId,
        bool isAdmin,
        CancellationToken cancellationToken);

    Task<CustomerResponse> UpdateAsync(
        int id,
        UpdateCustomerRequest request,
        string callerUserId,
        bool canManageAll,
        bool isAdmin,
        CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
