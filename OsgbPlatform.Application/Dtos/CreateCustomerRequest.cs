using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Application.Dtos
{
    public record CreateCustomerRequest(string Name, string TaxNumber, HazardClass HazardClass, int EmployeeCount);
}
