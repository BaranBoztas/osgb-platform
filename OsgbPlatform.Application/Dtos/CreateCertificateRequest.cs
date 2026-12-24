using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Application.Dtos
{
    // No EmployeeId: the employee comes from the URL.
    public record CreateCertificateRequest(
        CertificateType Type,
        CertificateClass? Class,
        string DocumentNumber,
        DateOnly ValidUntil);
}
