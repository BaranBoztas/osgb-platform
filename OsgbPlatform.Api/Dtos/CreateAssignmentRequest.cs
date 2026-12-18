using OsgbPlatform.Api.Models;

namespace OsgbPlatform.Api.Dtos
{
    public record CreateAssignmentRequest(
        int EmployeeId,
        AssignmentRole Role);
}
