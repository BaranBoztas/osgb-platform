using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Application.Dtos
{
    public record AssignmentResponse(
        int Id,
        int ContractId,
        int EmployeeId,
        string EmployeeFullName,
        AssignmentRole Role);
}
