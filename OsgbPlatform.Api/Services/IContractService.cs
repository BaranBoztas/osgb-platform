using OsgbPlatform.Api.Dtos;

namespace OsgbPlatform.Api.Services
{
    public interface IContractService
    {
        Task<ContractResponse?> CreateAsync(int customerId, CreateContractRequest request, CancellationToken cancellationToken);

        // null = no such customer; empty list = no contracts.
        Task<List<ContractResponse>?> GetByCustomerAsync(int customerId, CancellationToken cancellationToken);

        Task<ContractDetailResponse?> GetDetailAsync(int id, CancellationToken cancellationToken);

        // Throws UnprocessableEntityException (end date) or ConflictException (stale version).
        Task<bool> UpdateAsync(int id, UpdateContractRequest request, CancellationToken cancellationToken);
    }
}
