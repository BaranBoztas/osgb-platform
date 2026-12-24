using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Application.Dtos
{
    public record CertificateResponse(
        int Id,
        int EmployeeId,
        CertificateType Type,
        CertificateClass? Class,
        string DocumentNumber,
        DateOnly ValidUntil);
}
