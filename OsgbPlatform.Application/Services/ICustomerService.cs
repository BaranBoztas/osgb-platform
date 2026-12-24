using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Application.Services
{
    public interface ICustomerService
    {
        Task<PagedResponse<CustomerResponse>> GetAllAsync(HazardClass? hazardClass, int page, int pageSize, CancellationToken cancellationToken);

        Task<CustomerResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);

        // Throws ConflictException if the tax number already exists.
        Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken);
    }
}
