using OsgbPlatform.Api.Models;

namespace OsgbPlatform.Api.Dtos
{
    public record CustomerResponse(int Id, string Name, string TaxNumber, HazardClass HazardClass, int EmployeeCount);
}
