namespace OsgbPlatform.Application.Dtos
{
    // Version: the RowVersion the client read; nullable so a missing value reaches the validator.
    public record UpdateContractRequest(
        decimal MonthlyFee,
        DateOnly? EndDate,
        byte[]? Version);
}
