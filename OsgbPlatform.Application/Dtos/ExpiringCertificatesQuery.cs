namespace OsgbPlatform.Application.Dtos
{
    public record ExpiringCertificatesQuery(int WithinDays)
    {
        public const int DefaultWithinDays = 30;

        // One year ahead is enough to plan renewals.
        public const int MaxWithinDays = 365;
    }
}
