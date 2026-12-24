using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Domain.Entities
{
    public class Contract
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public Customer Customer { get; set; } = null!;

        public DateOnly StartDate { get; set; }

        // null = open-ended
        public DateOnly? EndDate { get; set; }

        // TRY
        public decimal MonthlyFee { get; set; }

        public ContractStatus Status { get; set; }

        // null until the contract is approved
        public DateOnly? ApprovedOn { get; set; }

        public List<Assignment> Assignments { get; set; } = [];

        // Set by SQL Server (rowversion); the application never writes it.
        public byte[] RowVersion { get; set; } = null!;
    }
}
