using OsgbPlatform.Api.Models;

namespace OsgbPlatform.Api.Dtos
{
    public record AssignmentResponse(
        int Id,
        int ContractId,
        int EmployeeId,
        string EmployeeFullName,
        AssignmentRole Role);
}
