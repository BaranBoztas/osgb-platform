using OsgbPlatform.Application.Dtos;

namespace OsgbPlatform.Application.Services
{
    public interface IAssignmentService
    {
        // null = no such contract; throws UnprocessableEntityException if the employee is missing or inactive.
        Task<AssignmentResponse?> CreateAsync(int contractId, CreateAssignmentRequest request, CancellationToken cancellationToken);

        Task<AssignmentResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);
    }
}
