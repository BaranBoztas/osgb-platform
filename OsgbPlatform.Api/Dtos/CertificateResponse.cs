using OsgbPlatform.Api.Models;

namespace OsgbPlatform.Api.Dtos
{
    public record CertificateResponse(
        int Id,
        int EmployeeId,
        CertificateType Type,
        CertificateClass? Class,
        string DocumentNumber,
        DateOnly ValidUntil);
}
