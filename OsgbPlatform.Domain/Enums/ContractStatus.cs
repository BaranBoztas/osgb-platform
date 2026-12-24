namespace OsgbPlatform.Domain.Enums
{
    // Draft -> PendingApproval -> Active -> Ended. 0 is not a member: a missing field must not mean a real status.
    public enum ContractStatus
    {
        Draft = 1,
        PendingApproval = 2,
        Active = 3,
        Ended = 4
    }
}
