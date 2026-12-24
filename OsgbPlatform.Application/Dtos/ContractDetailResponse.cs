using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Application.Dtos
{
    public record ContractDetailResponse(
        int Id,
        int CustomerId,
        string CustomerName,
        DateOnly StartDate,
        DateOnly? EndDate,
        decimal MonthlyFee,
        ContractStatus Status,
        DateOnly? ApprovedOn,
        byte[] Version,
        List<AssignmentResponse> Assignments);
}
