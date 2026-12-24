using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Domain.Entities
{
    public class Assignment
    {
        public int Id { get; set; }

        public int ContractId { get; set; }

        public Contract Contract { get; set; } = null!;

        public int EmployeeId { get; set; }

        public Employee Employee { get; set; } = null!;

        public AssignmentRole Role { get; set; }
    }
}
