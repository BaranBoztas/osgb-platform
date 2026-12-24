using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Domain.Entities
{
    public class Customer
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string TaxNumber { get; set; } = "";

        public HazardClass HazardClass { get; set; }

        public int EmployeeCount { get; set; }

        public List<Contract> Contracts { get; set; } = [];
    }
}
