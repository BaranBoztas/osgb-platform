using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Application.Dtos
{
    public record CustomerResponse(int Id, string Name, string TaxNumber, HazardClass HazardClass, int EmployeeCount);
}
