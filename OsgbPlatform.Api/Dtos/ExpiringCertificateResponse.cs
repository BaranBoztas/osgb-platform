using OsgbPlatform.Api.Models;

namespace OsgbPlatform.Api.Dtos
{
    // DaysRemaining: negative = expired, 0 = today is the last valid day.
    public record ExpiringCertificateResponse(
        int CertificateId,
        int EmployeeId,
        string EmployeeFullName,
        CertificateType Type,
        string DocumentNumber,
        DateOnly ValidUntil,
        int DaysRemaining);
}
