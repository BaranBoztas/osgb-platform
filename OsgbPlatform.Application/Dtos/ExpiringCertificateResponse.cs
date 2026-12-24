using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Application.Dtos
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
