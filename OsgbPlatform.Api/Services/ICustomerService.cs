using OsgbPlatform.Api.Dtos;
using OsgbPlatform.Api.Models;

namespace OsgbPlatform.Api.Services
{
    public interface ICustomerService
    {
        Task<PagedResponse<CustomerResponse>> GetAllAsync(HazardClass? hazardClass, int page, int pageSize, CancellationToken cancellationToken);

        Task<CustomerResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);

        // Throws ConflictException if the tax number already exists.
        Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken);
    }
}
