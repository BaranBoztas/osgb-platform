using OsgbPlatform.Api.Dtos;

namespace OsgbPlatform.Api.Services
{
    public interface IEmployeeService
    {
        Task<PagedResponse<EmployeeResponse>> GetAllAsync(bool? isActive, int page, int pageSize, CancellationToken cancellationToken);

        Task<EmployeeResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);
    }
}
