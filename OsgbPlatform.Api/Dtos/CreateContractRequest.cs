namespace OsgbPlatform.Api.Dtos
{
    // No CustomerId (it comes from the URL) and no Status (a new contract is always Draft).
    public record CreateContractRequest(
        DateOnly StartDate,
        DateOnly? EndDate,
        decimal MonthlyFee);
}
