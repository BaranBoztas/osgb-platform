using OsgbPlatform.Api.Models;

namespace OsgbPlatform.Api.Dtos
{
    public record CreateCustomerRequest(string Name, string TaxNumber, HazardClass HazardClass, int EmployeeCount);
}
