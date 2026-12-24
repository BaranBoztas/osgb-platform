using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Application.Dtos
{
    public record CreateAssignmentRequest(
        int EmployeeId,
        AssignmentRole Role);
}
