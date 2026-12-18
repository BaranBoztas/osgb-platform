using OsgbPlatform.Api.Models;

namespace OsgbPlatform.Api.Dtos
{
    // No EmployeeId: the employee comes from the URL.
    public record CreateCertificateRequest(
        CertificateType Type,
        CertificateClass? Class,
        string DocumentNumber,
        DateOnly ValidUntil);
}
