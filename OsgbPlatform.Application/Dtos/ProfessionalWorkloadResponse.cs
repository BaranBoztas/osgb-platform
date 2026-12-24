namespace OsgbPlatform.Application.Dtos
{
    // Rank is long: RANK() returns bigint.
    public record ProfessionalWorkloadResponse(
        int EmployeeId,
        string FullName,
        int ContractCount,
        int CustomerCount,
        long Rank);
}
