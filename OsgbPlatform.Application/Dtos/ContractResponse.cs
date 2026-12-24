using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Application.Dtos
{
    public record ContractResponse(
        int Id,
        int CustomerId,
        DateOnly StartDate,
        DateOnly? EndDate,
        decimal MonthlyFee,
        ContractStatus Status,
        DateOnly? ApprovedOn,
        // Base64 in JSON; the client sends it back unchanged in PATCH.
        byte[] Version);
}
